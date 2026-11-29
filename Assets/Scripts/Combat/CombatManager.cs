using System;
using System.Collections.Generic;
using UnityEngine;
using Isthyl.Core;
using Isthyl.Data;

namespace Isthyl.Combat
{
    public enum CombatState
    {
        NotStarted,
        WaitingForPlayerInput,
        ExecutingEnemyTurn,
        Victory,
        CapturedBeast,
        Fled,
        Defeat
    }

    /// <summary>
    /// Turn-based combat controller for Isthyl: VEL turn queue with random tie-break,
    /// exact damage/crit/resistance formulas, 6 status effects, cooldowns, Time Control extra turns,
    /// Beast Dominion capture (<= 5% HP), backpack items, flee formula, and 3 Soul Charges.
    /// </summary>
    public class CombatManager
    {
        public const string TimeControlSkillId = "reinc_time_control";
        public const string BeastTameAssistId = "reinc_beast_assist";

        public CharacterStats Player { get; private set; }
        public CharacterStats Enemy { get; private set; }
        public CombatState State { get; private set; } = CombatState.NotStarted;

        public int TurnNumber { get; private set; }
        public int RoundNumber { get; private set; }
        public int ExtraPlayerTurnsRemaining { get; private set; }
        public float LastFleeChance { get; private set; }
        public TamedBeastEntry LastCapturedBeast { get; private set; }

        public List<string> TurnOrderPreview { get; private set; } = new List<string>();
        public List<string> CombatLog { get; private set; } = new List<string>();

        private readonly Queue<CharacterStats> _roundQueue = new Queue<CharacterStats>();
        private readonly Func<float> _randomProvider;

        public event Action<string> OnLogAdded;
        public event Action OnCombatUpdated;
        public event Action<CombatState> OnCombatFinished;

        public CombatManager(Func<float> randomProvider = null)
        {
            _randomProvider = randomProvider ?? (() => UnityEngine.Random.value);
        }

        private float NextRandom()
        {
            return Mathf.Clamp01(_randomProvider());
        }

        public void StartCombat(CharacterStats player, EnemyData enemyTemplate, int? enemyLevelOverride = null)
        {
            if (player == null || enemyTemplate == null)
            {
                throw new ArgumentNullException("Player and enemyTemplate must not be null.");
            }

            Player = player;
            Player.ResetCombatTransientState();

            int targetLevel = enemyLevelOverride ?? Player.Level;
            Enemy = CharacterStats.CreateEnemy(enemyTemplate, targetLevel);

            TurnNumber = 0;
            RoundNumber = 0;
            ExtraPlayerTurnsRemaining = 0;
            LastCapturedBeast = null;
            CombatLog.Clear();
            _roundQueue.Clear();

            State = CombatState.NotStarted;
            Log($"=== ¡Comienza el combate! {Player.Name} (Nv.{Player.Level} {Player.RankName}) vs {Enemy.Name} (Nv.{Enemy.Level}) ===");
            Log($"Orden base por VEL -> {Player.Name}: {Player.GetEffectiveSpeed()} | {Enemy.Name}: {Enemy.GetEffectiveSpeed()}");

            AdvanceTurn();
        }

        public static float CalculateFleeProbability(int playerSpeed, int enemySpeed)
        {
            return Mathf.Clamp(0.50f + (playerSpeed - enemySpeed) * 0.03f, 0.15f, 0.90f);
        }

        public float GetCurrentFleeProbability()
        {
            if (Player == null || Enemy == null) return 0.50f;
            return CalculateFleeProbability(Player.GetEffectiveSpeed(), Enemy.GetEffectiveSpeed());
        }

        public bool CanUseTimeControl(out string reason)
        {
            reason = string.Empty;
            if (Player == null || Player.ReincarnationAbility != ReincarnationAbilityType.TimeControl)
            {
                reason = "No posees Control del Tiempo.";
                return false;
            }
            if (ExtraPlayerTurnsRemaining > 0)
            {
                reason = "El tiempo ya está detenido.";
                return false;
            }
            int cd = Player.GetCooldownRemaining(TimeControlSkillId);
            if (cd > 0)
            {
                reason = $"En enfriamiento ({cd} turnos restantes).";
                return false;
            }
            return true;
        }

        public bool CanUseSkill(SkillData skill, out string reason)
        {
            reason = string.Empty;
            if (skill == null)
            {
                reason = "Habilidad inválida.";
                return false;
            }
            if (State != CombatState.WaitingForPlayerInput)
            {
                reason = "No es tu turno.";
                return false;
            }

            int cd = Player.GetCooldownRemaining(skill.Id);
            if (cd > 0)
            {
                reason = $"Enfriamiento: {cd} turno(s).";
                return false;
            }

            int cost = Player.GetAdjustedResourceCost(skill);
            if (Player.CurrentResource < cost)
            {
                reason = $"{Player.ResourceLabel} insuficiente ({Player.CurrentResource}/{cost}).";
                return false;
            }

            return true;
        }

        public bool ExecutePlayerBasicAttack()
        {
            var basic = Player.KnownSkills.Find(s => s.Category == SkillCategory.BasicAttack)
                        ?? IsthylCatalog.CreateBasicAttack();
            return ExecutePlayerSkillOrSpell(basic);
        }

        public bool ExecutePlayerSkillOrSpell(SkillData skill)
        {
            if (!CanUseSkill(skill, out string reason))
            {
                Log($"No puedes usar {skill?.Name}: {reason}");
                return false;
            }

            bool wasExtraTurn = ExtraPlayerTurnsRemaining > 0;
            ExecuteCombatantAction(Player, Enemy, skill);

            if (CheckCombatEndAfterAction())
            {
                return true;
            }

            if (!wasExtraTurn)
            {
                Player.TickTurnEndTimers();
            }

            AdvanceTurn();
            return true;
        }

        public bool ExecuteTimeControl()
        {
            if (State != CombatState.WaitingForPlayerInput) return false;
            if (!CanUseTimeControl(out string reason))
            {
                Log($"Control del Tiempo bloqueado: {reason}");
                return false;
            }

            int extraTurns = Player.Passives.TimeControlExtraTurns;
            float seconds = Player.Passives.TimeControlStoppedSeconds;
            ExtraPlayerTurnsRemaining = extraTurns;
            Player.PutOnCooldown(TimeControlSkillId, 6);

            Log($"¡CONTROL DEL TIEMPO! Detienes el tiempo {seconds:0.#}s y obtienes {extraTurns} turno(s) extra (CD: {Player.GetCooldownRemaining(TimeControlSkillId)} turnos).");
            NotifyUpdated();
            return true;
        }

        public bool ExecuteBeastSubjugation()
        {
            if (State != CombatState.WaitingForPlayerInput) return false;

            if (!Player.CanSubjugateBeast(Enemy, out string reason))
            {
                Log($"Subyugación fallida: {reason}");
                NotifyUpdated();
                return false;
            }

            var tamed = new TamedBeastEntry
            {
                Name = Enemy.Name,
                Level = Enemy.Level,
                IsBoss = Enemy.IsBossBeast
            };
            Player.TamedBeasts.Add(tamed);
            LastCapturedBeast = tamed;

            Log($"¡SUBYUGACIÓN EXITOSA! Has domado a {Enemy.Name} (Nv.{Enemy.Level}) con {Enemy.CurrentHP}/{Enemy.MaxHP} HP.");
            GrantVictoryRewards();
            FinishCombat(CombatState.CapturedBeast);
            return true;
        }

        public bool ExecuteTamedBeastAssist()
        {
            if (State != CombatState.WaitingForPlayerInput) return false;
            if (Player.TamedBeasts.Count == 0)
            {
                Log("No tienes bestias domadas para invocar.");
                return false;
            }
            int cd = Player.GetCooldownRemaining(BeastTameAssistId);
            if (cd > 0)
            {
                Log($"Orden de bestia en enfriamiento ({cd} turnos).");
                return false;
            }

            var beast = Player.TamedBeasts[Player.TamedBeasts.Count - 1];
            bool useMagic = Player.MagicAttack > Player.PhysicalAttack;
            var assistSkill = new SkillData
            {
                Id = BeastTameAssistId,
                Name = $"Embestida de {beast.Name}",
                Category = SkillCategory.ReincarnationActive,
                TargetType = SkillTargetType.Enemy,
                IsMagical = useMagic,
                DamageMultiplier = beast.IsBoss ? 0.90f : 0.65f,
                CooldownTurns = 2,
                ResourceCost = 0
            };

            bool wasExtraTurn = ExtraPlayerTurnsRemaining > 0;
            ExecuteCombatantAction(Player, Enemy, assistSkill);

            if (CheckCombatEndAfterAction())
            {
                return true;
            }

            if (!wasExtraTurn)
            {
                Player.TickTurnEndTimers();
            }

            AdvanceTurn();
            return true;
        }

        public bool ExecutePlayerItem(ItemData item)
        {
            if (State != CombatState.WaitingForPlayerInput) return false;
            if (item == null || item.Quantity <= 0)
            {
                Log("No quedan unidades de este objeto.");
                return false;
            }

            if (Player.HasStatus(StatusEffectType.Paralysis) && NextRandom() < 0.25f)
            {
                Log($"¡La parálisis impide a {Player.Name} usar {item.Name}!");
                if (ExtraPlayerTurnsRemaining == 0)
                {
                    Player.TickTurnEndTimers();
                }
                AdvanceTurn();
                return true;
            }

            item.Quantity--;
            bool wasExtraTurn = ExtraPlayerTurnsRemaining > 0;

            switch (item.EffectType)
            {
                case ItemEffectType.RestoreHealth:
                    int healTarget = Mathf.Max(item.MinFlatRestore, Mathf.RoundToInt(Player.MaxHP * item.RestorePercent));
                    int healed = Player.Heal(healTarget);
                    int bleedCured = item.CuresBleed ? Player.RemoveStatus(StatusEffectType.Bleed) : 0;
                    string bleedMsg = bleedCured > 0 ? " y cura Sangrado" : string.Empty;
                    Log($"{Player.Name} usa {item.Name}: recupera {healed} HP{bleedMsg}.");
                    break;

                case ItemEffectType.RestoreResource:
                    int resTarget = Mathf.Max(item.MinFlatRestore, Mathf.RoundToInt(Player.MaxResource * item.RestorePercent));
                    int restored = Player.RestoreResource(resTarget);
                    Log($"{Player.Name} usa {item.Name}: recupera {restored} {Player.ResourceLabel}.");
                    break;

                case ItemEffectType.CureStatus:
                    int cleansed = Player.CleansePurifiableStatuses();
                    Log(cleansed > 0
                        ? $"{Player.Name} usa {item.Name} y purifica {cleansed} estado(s) adverso(s)."
                        : $"{Player.Name} usa {item.Name}, pero no tenía estados purificables.");
                    break;

                case ItemEffectType.GuaranteedFlee:
                    Log($"{Player.Name} lanza {item.Name} y escapa del combate sin fallos.");
                    FinishCombat(CombatState.Fled);
                    return true;
            }

            if (!wasExtraTurn)
            {
                Player.TickTurnEndTimers();
            }

            AdvanceTurn();
            return true;
        }

        public bool ExecutePlayerFlee()
        {
            if (State != CombatState.WaitingForPlayerInput) return false;

            bool wasExtraTurn = ExtraPlayerTurnsRemaining > 0;
            LastFleeChance = GetCurrentFleeProbability();
            float roll = NextRandom();

            if (roll < LastFleeChance)
            {
                Log($"{Player.Name} logra huir del combate (Probabilidad: {LastFleeChance * 100f:0.#}%).");
                FinishCombat(CombatState.Fled);
                return true;
            }

            Log($"{Player.Name} intenta huir (Probabilidad: {LastFleeChance * 100f:0.#}%), ¡pero falla!");
            if (!wasExtraTurn)
            {
                Player.TickTurnEndTimers();
            }

            AdvanceTurn();
            return true;
        }

        private void AdvanceTurn()
        {
            while (true)
            {
                if (IsCombatEnded()) return;

                // Frozen extra turns from Control del Tiempo run consecutively before normal turn flow
                if (ExtraPlayerTurnsRemaining > 0)
                {
                    ExtraPlayerTurnsRemaining--;
                    TurnNumber++;
                    State = CombatState.WaitingForPlayerInput;
                    Log($"--- Turno Extra #{TurnNumber} (Tiempo Detenido — quedan {ExtraPlayerTurnsRemaining} después de este) ---");
                    NotifyUpdated();
                    return;
                }

                if (_roundQueue.Count == 0)
                {
                    BuildNewRoundQueue();
                }

                CharacterStats actor = _roundQueue.Dequeue();
                if (actor.IsDead) continue;

                TurnNumber++;
                bool canAct = ProcessTurnStart(actor);
                if (CheckCombatEndAfterAction())
                {
                    return;
                }

                if (!canAct)
                {
                    actor.TickTurnEndTimers();
                    continue;
                }

                if (actor.IsPlayer)
                {
                    State = CombatState.WaitingForPlayerInput;
                    Log($"--- Turno #{TurnNumber} de {Player.Name} (VEL {Player.GetEffectiveSpeed()}) ---");
                    NotifyUpdated();
                    return;
                }
                else
                {
                    State = CombatState.ExecutingEnemyTurn;
                    ExecuteEnemyTurn();
                    if (CheckCombatEndAfterAction())
                    {
                        return;
                    }
                    Enemy.TickTurnEndTimers();
                }
            }
        }

        private void BuildNewRoundQueue()
        {
            RoundNumber++;
            int playerSpeed = Player.GetEffectiveSpeed();
            int enemySpeed = Enemy.GetEffectiveSpeed();

            bool playerFirst;
            string tieNote = string.Empty;
            if (playerSpeed > enemySpeed)
            {
                playerFirst = true;
            }
            else if (enemySpeed > playerSpeed)
            {
                playerFirst = false;
            }
            else
            {
                // Tie-break is random per GDD
                playerFirst = NextRandom() < 0.5f;
                tieNote = " (empate de VEL resuelto al azar)";
            }

            _roundQueue.Clear();
            TurnOrderPreview.Clear();
            if (playerFirst)
            {
                _roundQueue.Enqueue(Player);
                _roundQueue.Enqueue(Enemy);
                TurnOrderPreview.Add($"{Player.Name} (VEL {playerSpeed})");
                TurnOrderPreview.Add($"{Enemy.Name} (VEL {enemySpeed})");
            }
            else
            {
                _roundQueue.Enqueue(Enemy);
                _roundQueue.Enqueue(Player);
                TurnOrderPreview.Add($"{Enemy.Name} (VEL {enemySpeed})");
                TurnOrderPreview.Add($"{Player.Name} (VEL {playerSpeed})");
            }

            Log($"[Ronda {RoundNumber}] Orden de turnos: {TurnOrderPreview[0]} -> {TurnOrderPreview[1]}{tieNote}");
        }

        private bool ProcessTurnStart(CharacterStats actor)
        {
            // Burn (6% MaxHP magic) & Bleed (5% MaxHP physical)
            if (actor.HasStatus(StatusEffectType.Burn))
            {
                int rawBurn = Mathf.Max(1, Mathf.RoundToInt(actor.MaxHP * 0.06f));
                int dmg = Mathf.Max(1, Mathf.RoundToInt(rawBurn * (1f - actor.Passives.StatusDamageReduction)));
                int actual = actor.TakeDamage(dmg, out int absorbed);
                Log($"[Quemadura] {actor.Name} sufre {actual} de daño mágico continuo" +
                    (absorbed > 0 ? $" ({absorbed} absorbido por escudo)." : "."));
                HandlePotentialDeathOrRevive(actor);
                if (actor.IsDead || IsCombatEnded()) return false;
            }

            if (actor.HasStatus(StatusEffectType.Bleed))
            {
                int rawBleed = Mathf.Max(1, Mathf.RoundToInt(actor.MaxHP * 0.05f));
                int dmg = Mathf.Max(1, Mathf.RoundToInt(rawBleed * (1f - actor.Passives.StatusDamageReduction)));
                int actual = actor.TakeDamage(dmg, out int absorbed);
                Log($"[Sangrado] {actor.Name} sufre {actual} de daño físico continuo" +
                    (absorbed > 0 ? $" ({absorbed} absorbido por escudo)." : "."));
                HandlePotentialDeathOrRevive(actor);
                if (actor.IsDead || IsCombatEnded()) return false;
            }

            // Passive turn-start regenerations
            if (actor.Passives.ManaRegenPerTurnPercent > 0f && actor.MaxResource > 0)
            {
                int regen = actor.RestoreResource(Mathf.Max(1, Mathf.RoundToInt(actor.MaxResource * actor.Passives.ManaRegenPerTurnPercent)));
                if (regen > 0) Log($"[Kitsune] {actor.Name} regenera {regen} {actor.ResourceLabel}.");
            }

            if (actor.Passives.HpRegenPerTurnPercent > 0f)
            {
                int regen = actor.Heal(Mathf.Max(1, Mathf.RoundToInt(actor.MaxHP * actor.Passives.HpRegenPerTurnPercent)));
                if (regen > 0) Log($"[Regeneración Mítica] {actor.Name} recupera {regen} HP.");
            }

            if (actor.Passives.DefenseHpRegenPerTurnPercent > 0f)
            {
                int cap = Mathf.RoundToInt(actor.MaxHP * 0.20f);
                int remainingCap = Mathf.Max(0, cap - actor.DefenseRegenAccumulatedInCombat);
                if (remainingCap > 0)
                {
                    int rawRegen = Mathf.Max(1, Mathf.RoundToInt((actor.PhysicalDefense + actor.MagicDefense) * actor.Passives.DefenseHpRegenPerTurnPercent));
                    int healed = actor.Heal(Mathf.Min(rawRegen, remainingCap));
                    actor.DefenseRegenAccumulatedInCombat += healed;
                    if (healed > 0) Log($"[Arsenal Defensivo] {actor.Name} regenera {healed} HP.");
                }
            }

            // Stun check (loses full turn)
            if (actor.HasStatus(StatusEffectType.Stun))
            {
                Log($"[Aturdimiento] ¡{actor.Name} está aturdido y pierde su turno por completo!");
                return false;
            }

            return true;
        }

        private void ExecuteEnemyTurn()
        {
            if (Enemy.KnownSkills == null || Enemy.KnownSkills.Count == 0)
            {
                ExecuteCombatantAction(Enemy, Player, IsthylCatalog.CreateBasicAttack());
                return;
            }

            int index = Mathf.Clamp(Mathf.FloorToInt(NextRandom() * Enemy.KnownSkills.Count), 0, Enemy.KnownSkills.Count - 1);
            SkillData chosen = Enemy.KnownSkills[index];
            ExecuteCombatantAction(Enemy, Player, chosen);
        }

        private void ExecuteCombatantAction(CharacterStats attacker, CharacterStats target, SkillData skill)
        {
            // Paralysis: 25% chance to fail action
            if (attacker.HasStatus(StatusEffectType.Paralysis) && NextRandom() < 0.25f)
            {
                Log($"[Parálisis] ¡{attacker.Name} intenta usar {skill.Name}, pero la parálisis hace fallar la acción!");
                return;
            }

            int cost = attacker.GetAdjustedResourceCost(skill);
            if (cost > 0)
            {
                attacker.CurrentResource = Mathf.Max(0, attacker.CurrentResource - cost);
            }

            // Blind: -25% accuracy on offensive attacks & spells
            if (skill.TargetType == SkillTargetType.Enemy && attacker.HasStatus(StatusEffectType.Blind))
            {
                if (NextRandom() >= 0.75f)
                {
                    Log($"[Ceguera] {attacker.Name} usa {skill.Name}, ¡pero falla el objetivo!");
                    attacker.PutOnCooldown(skill.Id, skill.CooldownTurns);
                    return;
                }
            }

            // Self-targeted skills / spells
            if (skill.TargetType == SkillTargetType.Self)
            {
                ExecuteSelfSkill(attacker, skill);
                ApplyPostSkillCooldownAndResonance(attacker, skill, dealtDamage: false);
                return;
            }

            // Wind spell dodge check (Paso de Céfiro dodges next basic attack)
            bool isBasicStyleHit = skill.Category == SkillCategory.BasicAttack ||
                                   (skill.Category == SkillCategory.EnemyAction && !skill.IsMagical && skill.DamageMultiplier <= 1.05f);
            if (target.DodgeNextBasicAttack && isBasicStyleHit)
            {
                target.DodgeNextBasicAttack = false;
                Log($"[Paso de Céfiro] ¡{target.Name} esquiva ágilmente {skill.Name} de {attacker.Name}!");
                attacker.PutOnCooldown(skill.Id, skill.CooldownTurns);
                return;
            }

            // Damage formula
            int finalDamage = ComputeDamage(attacker, target, skill, out bool isCrit, out int shockwaveDamage);

            // Aliento Primordial (Dragón Celestial): AoE spells reduce enemy elemental resistance by 20%
            if (attacker.Passives.HasPrimordialBreath && skill.IsAreaOfEffect)
            {
                target.ElementalResistanceDebuffPercent = Mathf.Max(target.ElementalResistanceDebuffPercent, 0.20f);
                Log($"[Aliento Primordial] Las resistencias elementales de {target.Name} bajan un 20%.");
            }

            int actualHpLoss = target.TakeDamage(finalDamage, out int absorbed);
            string critTag = isCrit ? " ¡CRÍTICO!" : string.Empty;
            string shieldTag = absorbed > 0 ? $" ({absorbed} absorbido por escudo)" : string.Empty;
            string elemTag = (skill.HasElement || skill.Category == SkillCategory.MageSpell)
                ? $" [{IsthylCatalog.GetElementName(skill.Element)}]"
                : string.Empty;

            Log($"{attacker.Name} usa {skill.Name}{elemTag} -> {finalDamage} daño{critTag}{shieldTag} a {target.Name}.");

            if (shockwaveDamage > 0 && !target.IsDead)
            {
                int waveLoss = target.TakeDamage(shockwaveDamage, out int waveAbsorbed);
                Log($"[Golpe Cataclísmico] Onda de energía inflige {waveLoss} daño adicional{(waveAbsorbed > 0 ? $" ({waveAbsorbed} absorbido)" : "")}.");
            }

            if (skill.LifestealPercent > 0f && actualHpLoss > 0)
            {
                int stolen = attacker.Heal(Mathf.Max(1, Mathf.RoundToInt(actualHpLoss * skill.LifestealPercent)));
                if (stolen > 0) Log($"[Sifón] {attacker.Name} absorbe {stolen} HP.");
            }

            // Apply status effects & debuffs if target survived
            if (!target.IsDead)
            {
                if (skill.StatusChance > 0f && NextRandom() < skill.StatusChance)
                {
                    if (target.TryAddStatus(skill.AppliesStatus, skill.StatusDurationTurns, skill.Name, out string failReason))
                    {
                        Log($"-> {target.Name} sufre {StatusEffectInstance.GetDisplayName(skill.AppliesStatus)} ({skill.StatusDurationTurns} turno(s)).");
                    }
                    else if (!string.IsNullOrEmpty(failReason))
                    {
                        Log($"-> {failReason}");
                    }
                }

                if (skill.TargetSpeedModifierPercent != 0f && skill.TargetSpeedModifierDuration > 0)
                {
                    if (skill.TargetSpeedModifierPercent < 0f && target.Passives.IsSlowImmune)
                    {
                        Log($"-> {target.Name} es inmune a ralentización por Muralla Viviente.");
                    }
                    else
                    {
                        target.TempSpeedModifierPercent = skill.TargetSpeedModifierPercent;
                        target.TempSpeedModifierTurns = skill.TargetSpeedModifierDuration;
                        Log($"-> VEL de {target.Name} modificada en {skill.TargetSpeedModifierPercent * 100f:+0;-0}% ({skill.TargetSpeedModifierDuration} turnos).");
                    }
                }
            }

            HandlePotentialDeathOrRevive(target);
            ApplyPostSkillCooldownAndResonance(attacker, skill, dealtDamage: true);
        }

        private void ExecuteSelfSkill(CharacterStats actor, SkillData skill)
        {
            var notes = new List<string>();

            if (skill.HealMaxHpPercent > 0f)
            {
                int healAmount = Mathf.Max(1, Mathf.RoundToInt(actor.MaxHP * skill.HealMaxHpPercent));
                int healed = actor.Heal(healAmount);
                notes.Add($"+{healed} HP");
            }

            if (skill.CuresNegativeStatusesCount > 0)
            {
                int cured = actor.CleansePurifiableStatuses(skill.CuresNegativeStatusesCount);
                if (cured > 0) notes.Add($"limpia {cured} estado(s)");
            }

            if (skill.CuresWeakness)
            {
                if (actor.RemoveStatus(StatusEffectType.Weakness) > 0)
                {
                    notes.Add("cura Debilidad");
                }
            }

            if (skill.ShieldMaxHpPercent > 0f && skill.ShieldDurationTurns > 0)
            {
                int shield = Mathf.Max(1, Mathf.RoundToInt(actor.MaxHP * skill.ShieldMaxHpPercent));
                actor.ShieldHP += shield;
                actor.ShieldDurationTurns = Mathf.Max(actor.ShieldDurationTurns, skill.ShieldDurationTurns);
                notes.Add($"Escudo +{shield} HP ({skill.ShieldDurationTurns}t)");
            }

            if (skill.SelfPhysicalDefenseBoostPercent > 0f && skill.SelfPhysicalDefenseBoostDuration > 0)
            {
                actor.TempPhysicalDefenseBoostPercent = skill.SelfPhysicalDefenseBoostPercent;
                actor.TempPhysicalDefenseBoostTurns = skill.SelfPhysicalDefenseBoostDuration;
                notes.Add($"+{skill.SelfPhysicalDefenseBoostPercent * 100f:0}% Def.Fís ({skill.SelfPhysicalDefenseBoostDuration}t)");
            }

            if (skill.SelfMagicResistanceBoostPercent > 0f && skill.SelfMagicResistanceBoostDuration > 0)
            {
                actor.TempMagicResistanceBoostPercent = skill.SelfMagicResistanceBoostPercent;
                actor.TempMagicResistanceBoostTurns = skill.SelfMagicResistanceBoostDuration;
                notes.Add($"+{skill.SelfMagicResistanceBoostPercent * 100f:0}% Res.Mág ({skill.SelfMagicResistanceBoostDuration}t)");
            }

            if (skill.SelfSpeedBoostPercent > 0f && skill.SelfSpeedBoostDuration > 0)
            {
                actor.TempSpeedModifierPercent = skill.SelfSpeedBoostPercent;
                actor.TempSpeedModifierTurns = skill.SelfSpeedBoostDuration;
                notes.Add($"+{skill.SelfSpeedBoostPercent * 100f:0}% VEL ({skill.SelfSpeedBoostDuration}t)");
            }

            if (skill.GrantsBasicAttackDodge)
            {
                actor.DodgeNextBasicAttack = true;
                notes.Add("esquivará el próximo ataque básico");
            }

            string summary = notes.Count > 0 ? string.Join(", ", notes) : "efecto aplicado";
            Log($"{actor.Name} usa {skill.Name}: {summary}.");
        }

        private void ApplyPostSkillCooldownAndResonance(CharacterStats attacker, SkillData skill, bool dealtDamage)
        {
            // Arsenal del Monarca Versátil: Resonancia Perfecta reduces global cooldowns by 1 turn when switching skills or dealing damage (once per turn)
            if (attacker.Passives.HasPerfectResonance && !attacker.PerfectResonanceUsedThisTurn &&
                (dealtDamage || (!string.IsNullOrEmpty(attacker.LastUsedSkillId) && attacker.LastUsedSkillId != skill.Id)))
            {
                attacker.PerfectResonanceUsedThisTurn = true;
                attacker.ReduceAllCooldownsByOne();
                Log($"[Resonancia Perfecta] Enfriamientos reducidos en 1 turno.");
            }

            attacker.LastUsedSkillId = skill.Id;
            attacker.PutOnCooldown(skill.Id, skill.CooldownTurns);
        }

        public int ComputeDamage(
            CharacterStats attacker,
            CharacterStats target,
            SkillData skill,
            out bool isCrit,
            out int cataclysmicShockwaveDamage)
        {
            bool isMagical = skill.IsMagical;
            int attackStat = attacker.GetEffectiveAttack(isMagical);
            int targetDefense = target.GetEffectiveDefense(isMagical);

            float ignoreDefense = skill.IgnoreDefensePercent;
            if (!isMagical)
            {
                ignoreDefense += attacker.Passives.ArmorPenetrationPercent;
            }
            ignoreDefense = Mathf.Clamp(ignoreDefense, 0f, 0.90f);

            int effectiveTargetDef = Mathf.RoundToInt(targetDefense * (1f - ignoreDefense));

            // Exact Base Damage Formula: max(5, (Attack * 2.5 * SkillMult) - TargetDefense)
            float baseDamage = Mathf.Max(5f, (attackStat * 2.5f * skill.DamageMultiplier) - effectiveTargetDef);

            // Conditional bonus damage (e.g. Lanza Relámpago +25% vs Paralysis)
            if (skill.BonusDamagePercentIfTargetStatus > 0f && target.HasStatus(skill.BonusDamageIfTargetStatus))
            {
                baseDamage *= (1f + skill.BonusDamagePercentIfTargetStatus);
            }

            // Critical hit roll
            float critChance = attacker.GetEffectiveCritChance(skill);
            isCrit = NextRandom() < critChance;
            float critMultiplier = 1f;

            if (isCrit)
            {
                critMultiplier = attacker.CritDamageMultiplier;
                if (target.Passives.CritDamageTakenReduction > 0f)
                {
                    critMultiplier = Mathf.Max(1.0f, critMultiplier * (1f - target.Passives.CritDamageTakenReduction));
                }

                if (attacker.Passives.CritGrantsSpeedBuff)
                {
                    attacker.TempSpeedModifierPercent = Mathf.Max(attacker.TempSpeedModifierPercent, 0.15f);
                    attacker.TempSpeedModifierTurns = Mathf.Max(attacker.TempSpeedModifierTurns, 1);
                }
            }
            else if (attacker.Passives.HasPhantasmGlow)
            {
                attacker.PhantasmGlowStacks = Mathf.Min(15, attacker.PhantasmGlowStacks + 1);
            }

            // Resistances
            float totalResistance;
            if (!isMagical)
            {
                totalResistance = Mathf.Clamp(target.PhysicalResistance - attacker.Passives.ArmorPenetrationPercent * 0.5f, 0f, 0.85f);
            }
            else
            {
                float magRes = Mathf.Max(0f, target.GetEffectiveMagicResistance() - attacker.Passives.MagicPenetrationPercent);
                float elemRes = target.GetEffectiveElementalResistance();
                totalResistance = Mathf.Clamp(magRes + elemRes, 0f, 0.85f);
            }

            // Exact Final Damage Formula: BaseDamage * CritMult * (1 - %TargetResistance)
            int finalDamage = Mathf.Max(1, Mathf.RoundToInt(baseDamage * critMultiplier * (1f - totalResistance)));

            cataclysmicShockwaveDamage = attacker.Passives.HasCataclysmicStrike
                ? Mathf.Max(1, Mathf.RoundToInt(finalDamage * 0.15f))
                : 0;

            return finalDamage;
        }

        private void HandlePotentialDeathOrRevive(CharacterStats combatant)
        {
            if (combatant.CurrentHP > 0) return;

            if (combatant.IsPlayer)
            {
                bool revived = combatant.TryReviveWithSoulCharge();
                if (revived)
                {
                    Log($"[CARGA DEL ALMA] ¡{combatant.Name} cayó a 0 HP! Pierde 1 Carga del Alma (quedan {combatant.SoulCharges}/{combatant.MaxSoulCharges}) y revive con 1/3 de HP ({combatant.CurrentHP}/{combatant.MaxHP}).");
                }
                else
                {
                    Log($"[MUERTE DEFINITIVA] {combatant.Name} perdió las 3 Cargas del Alma (0/3). ¡Derrota total!");
                }
            }
            else
            {
                Log($"¡{combatant.Name} ha sido derrotado!");
            }
        }

        private bool CheckCombatEndAfterAction()
        {
            if (IsCombatEnded()) return true;

            if (Player.IsDead && Player.SoulCharges <= 0)
            {
                FinishCombat(CombatState.Defeat);
                return true;
            }

            if (Enemy.IsDead)
            {
                GrantVictoryRewards();
                FinishCombat(CombatState.Victory);
                return true;
            }

            return false;
        }

        private void GrantVictoryRewards()
        {
            Player.Coins += Enemy.CoinReward;
            bool leveledUp = Player.GrantExperience(Enemy.ExpReward, out int levelsGained);
            Log($"Recompensas: +{Enemy.CoinReward} monedas (Total: {Player.Coins}) y +{Enemy.ExpReward} EXP.");
            if (leveledUp)
            {
                Log($"¡SUBISTE DE NIVEL! Ahora eres Nivel {Player.Level} ({Player.RankName}).");
            }
        }

        private void FinishCombat(CombatState finalState)
        {
            State = finalState;
            ExtraPlayerTurnsRemaining = 0;
            NotifyUpdated();
            OnCombatFinished?.Invoke(finalState);
        }

        private bool IsCombatEnded()
        {
            return State == CombatState.Victory ||
                   State == CombatState.CapturedBeast ||
                   State == CombatState.Fled ||
                   State == CombatState.Defeat;
        }

        private void Log(string message)
        {
            CombatLog.Add(message);
            OnLogAdded?.Invoke(message);
        }

        private void NotifyUpdated()
        {
            OnCombatUpdated?.Invoke();
        }
    }
}
