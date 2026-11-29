using System;
using System.Collections.Generic;
using UnityEngine;
using Isthyl.Data;

namespace Isthyl.Core
{
    [Serializable]
    public class TamedBeastEntry
    {
        public string Name;
        public int Level;
        public bool IsBoss;
    }

    [Serializable]
    public class ReincarnationPassiveState
    {
        public string ActiveFormName = "Ninguna";
        public string Summary = string.Empty;

        // Time Control
        public int TimeControlExtraTurns;
        public float TimeControlStoppedSeconds;

        // Beast Dominion
        public int MaxNormalBeasts;
        public int MaxBossBeasts;

        // Equipment multipliers & gear stats
        public float WeaponStatMultiplier = 1f;
        public float ArmorStatMultiplier = 1f;
        public float AccessoryStatMultiplier = 1f;
        public float GearLevelRequirementReduction;

        // Offensive & Crit
        public float GlobalAttackPercent;
        public float PhysicalDamageBonusPercent;
        public float MagicPenetrationPercent;
        public float ArmorPenetrationPercent;
        public float CritChanceBonus;
        public float FastSkillCritBonus;
        public float CritDamageBonus;
        public bool CritGrantsSpeedBuff;
        public bool HasPhantasmGlow;
        public bool HasCataclysmicStrike;
        public bool HasPrimordialBreath;

        // Defensive & Utility
        public float MaxHpBonusPercent;
        public float DefenseToHpRatio;
        public float CrossConvertDefAtkRatio;
        public float PhysicalResistanceBonus;
        public float MagicResistanceBonus;
        public float ElementalResistanceBonus;
        public float GeneralResistanceBonus;
        public float StatusDamageReduction;
        public float CritDamageTakenReduction;
        public float HealingReceivedBonus;
        public bool IsStunImmune;
        public bool IsSlowImmune;
        public float StunResistanceBonus;

        // Speed, Cost, Cooldowns, Regen
        public int FlatSpeedBonus;
        public float PercentSpeedBonus;
        public float LightEnergyManaCostReduction;
        public float CooldownReductionPercent;
        public bool HasPerfectResonance;
        public float ManaRegenPerTurnPercent;
        public float HpRegenPerTurnPercent;
        public float DefenseHpRegenPerTurnPercent;
        public bool HasDamageThresholdShield;
        public float ExpBonusPercent;
    }

    /// <summary>
    /// Full character/enemy statistics calculator for Isthyl (levels 1-50, ranks 1-5,
    /// origins, equipment, Soul Charges, and all 4 reincarnation abilities).
    /// </summary>
    [Serializable]
    public class CharacterStats
    {
        public string Name;
        public string Gender;
        public bool IsPlayer;
        public ClassType Class;
        public OriginType Origin;
        public ReincarnationAbilityType ReincarnationAbility;
        public BeastLineageType BeastLineage;
        public ArsenalPathType ArsenalPath;
        public List<ElementType> Affinities = new List<ElementType>();

        // Enemy metadata
        public EnemyCategory EnemyCategory = EnemyCategory.Humanoid;
        public int CoinReward;
        public int ExpReward;

        // Progression
        public int Level = 1;
        public int Experience;
        public int Coins;
        public RankType Rank => GetRankForLevel(Level);
        public string RankName => IsthylCatalog.GetRankName(Class, Rank);

        // 3 Lives / Soul Charges
        public int MaxSoulCharges = 3;
        public int SoulCharges = 3;

        // Core Computed Stats
        public int MaxHP { get; private set; }
        public int CurrentHP;
        public int MaxResource { get; private set; }
        public int CurrentResource;

        public int BasePhysicalAttack { get; private set; }
        public int BaseMagicAttack { get; private set; }
        public int BasePhysicalDefense { get; private set; }
        public int BaseMagicDefense { get; private set; }

        public int PhysicalAttack { get; private set; }
        public int MagicAttack { get; private set; }
        public int PhysicalDefense { get; private set; }
        public int MagicDefense { get; private set; }

        public int BaseSpeed { get; private set; }
        public float RankCastSpeedBonus { get; private set; }
        public float CritChance { get; private set; }
        public float CritDamageMultiplier { get; private set; }

        public float PhysicalResistance { get; private set; }
        public float MagicResistance { get; private set; }
        public float ElementalResistance { get; private set; }
        public float ShopDiscount { get; private set; }

        // Equipment
        public EquipmentData Weapon;
        public EquipmentData Armor;
        public EquipmentData Accessory;

        // Abilities, Spells, Backpack & Tamed Beasts
        public List<SkillData> KnownSkills = new List<SkillData>();
        public List<ItemData> Backpack = new List<ItemData>();
        public List<TamedBeastEntry> TamedBeasts = new List<TamedBeastEntry>();
        public ReincarnationPassiveState Passives { get; private set; } = new ReincarnationPassiveState();

        // Combat Runtime State
        public List<StatusEffectInstance> ActiveStatuses = new List<StatusEffectInstance>();
        [NonSerialized] public Dictionary<string, int> SkillCooldowns = new Dictionary<string, int>();

        public int ShieldHP;
        public int ShieldDurationTurns;
        public float TempPhysicalDefenseBoostPercent;
        public int TempPhysicalDefenseBoostTurns;
        public float TempMagicResistanceBoostPercent;
        public int TempMagicResistanceBoostTurns;
        public float TempSpeedModifierPercent;
        public int TempSpeedModifierTurns;
        public float ElementalResistanceDebuffPercent;
        public bool DodgeNextBasicAttack;

        public int PhantasmGlowStacks;
        public int AccumulatedDamageTakenInCombat;
        public bool BasiliskShieldTriggeredInCombat;
        public int DefenseRegenAccumulatedInCombat;
        public bool PerfectResonanceUsedThisTurn;
        public string LastUsedSkillId;

        private float _enemyHpScale = 1f;
        private float _enemyAtkScale = 1f;
        private float _enemyDefScale = 1f;
        private float _enemyBasePhysRes;
        private float _enemyBaseMagRes;
        private float _enemyBaseElemRes;

        public bool IsDead => CurrentHP <= 0;
        public bool IsBeast => !IsPlayer && (EnemyCategory == EnemyCategory.Beast || EnemyCategory == EnemyCategory.BossBeast);
        public bool IsBossBeast => !IsPlayer && EnemyCategory == EnemyCategory.BossBeast;
        public string ResourceLabel => Class == ClassType.Warrior ? "Aura" : "Maná";

        public static CharacterStats CreatePlayer(CharacterCreationConfig config)
        {
            var stats = new CharacterStats
            {
                IsPlayer = true,
                Name = string.IsNullOrWhiteSpace(config.CharacterName) ? "Reencarnado" : config.CharacterName.Trim(),
                Gender = string.IsNullOrWhiteSpace(config.Gender) ? "Hombre" : config.Gender,
                Class = config.Class,
                Origin = config.Origin,
                ReincarnationAbility = config.ReincarnationAbility,
                BeastLineage = config.BeastLineage,
                ArsenalPath = config.ArsenalPath,
                Affinities = config.Affinities != null && config.Affinities.Count > 0
                    ? new List<ElementType>(config.Affinities)
                    : new List<ElementType> { ElementType.Fire },
                MaxSoulCharges = 3,
                SoulCharges = 3
            };

            // Closed rule: Noble Warrior starts at Level 2 (instead of 5); others start at Level 1.
            int naturalStartLevel = (config.Origin == OriginType.Noble && config.Class == ClassType.Warrior) ? 2 : 1;
            stats.Level = config.LevelOverride >= 1 ? Mathf.Clamp(config.LevelOverride, 1, 50) : naturalStartLevel;

            // Closed rule: Base starting money = 30, +20 Noble (50), +50 Merchant (80).
            stats.Coins = IsthylCatalog.BaseStartingCoins;
            if (config.Origin == OriginType.Noble) stats.Coins += 20;
            else if (config.Origin == OriginType.Merchant) stats.Coins += 50;

            var (weapon, armor, accessory) = IsthylCatalog.CreateStartingEquipment(stats.Class, stats.Origin, stats.Level);
            stats.Weapon = weapon;
            stats.Armor = armor;
            stats.Accessory = accessory;

            stats.Backpack = IsthylCatalog.CreateDefaultBackpack();
            stats.RebuildKnownSkills();
            stats.RecalculateStats(restoreVitals: true);
            return stats;
        }

        public static CharacterStats CreateEnemy(EnemyData template, int targetLevel)
        {
            int clampedLevel = Mathf.Clamp(targetLevel + template.LevelOffset, 1, 50);
            var stats = new CharacterStats
            {
                IsPlayer = false,
                Name = template.Name,
                Class = template.CombatStyle,
                EnemyCategory = template.Category,
                Level = clampedLevel,
                MaxSoulCharges = 1,
                SoulCharges = 1,
                CoinReward = Mathf.RoundToInt(template.CoinRewardBase * (1f + (clampedLevel - 1) * 0.25f)),
                ExpReward = Mathf.RoundToInt(template.ExpRewardBase * (1f + (clampedLevel - 1) * 0.25f)),
                _enemyHpScale = template.HpScale,
                _enemyAtkScale = template.AttackScale,
                _enemyDefScale = template.DefenseScale,
                _enemyBasePhysRes = template.BasePhysicalResistance,
                _enemyBaseMagRes = template.BaseMagicResistance,
                _enemyBaseElemRes = template.BaseElementalResistance
            };

            stats.KnownSkills = new List<SkillData>();
            foreach (var action in template.Actions)
            {
                stats.KnownSkills.Add(action.Clone());
            }

            stats.RecalculateStats(restoreVitals: true);
            return stats;
        }

        public static RankType GetRankForLevel(int level)
        {
            int clamped = Mathf.Clamp(level, 1, 50);
            int rankIndex = (clamped - 1) / 10 + 1;
            return (RankType)Mathf.Clamp(rankIndex, 1, 5);
        }

        public static float GetTierProgress(int level)
        {
            int clamped = Mathf.Clamp(level, 1, 50);
            int levelInTier = ((clamped - 1) % 10) + 1; // 1..10
            return (levelInTier - 1) / 9f; // 0 at 1,11,21,31,41 -> 1 at 10,20,30,40,50
        }

        public static int GetExpRequiredForNextLevel(int level)
        {
            return 50 + level * 35;
        }

        public void RebuildKnownSkills()
        {
            KnownSkills.Clear();
            KnownSkills.Add(IsthylCatalog.CreateBasicAttack());

            if (Class == ClassType.Warrior)
            {
                KnownSkills.AddRange(IsthylCatalog.CreateWarriorSkills());
            }
            else
            {
                KnownSkills.AddRange(IsthylCatalog.BuildStartingMageSpells(Affinities, Origin, Level));
            }
        }

        public bool GrantExperience(int amount, out int levelsGained)
        {
            levelsGained = 0;
            if (!IsPlayer || Level >= 50 || amount <= 0)
            {
                return false;
            }

            int adjustedExp = Mathf.RoundToInt(amount * (1f + Passives.ExpBonusPercent));
            Experience += adjustedExp;

            int previousMaxHp = MaxHP;
            int previousMaxRes = MaxResource;

            while (Level < 50 && Experience >= GetExpRequiredForNextLevel(Level))
            {
                Experience -= GetExpRequiredForNextLevel(Level);
                Level++;
                levelsGained++;
            }

            if (levelsGained > 0)
            {
                RebuildKnownSkills();
                RecalculateStats(restoreVitals: false);
                CurrentHP = Mathf.Min(MaxHP, CurrentHP + Mathf.Max(0, MaxHP - previousMaxHp));
                CurrentResource = Mathf.Min(MaxResource, CurrentResource + Mathf.Max(0, MaxResource - previousMaxRes));
                return true;
            }

            return false;
        }

        public void RecalculateStats(bool restoreVitals)
        {
            RankType rank = Rank;
            float t = GetTierProgress(Level);

            GetRankBaseStats(Class, rank, t,
                out int rawHp, out int rawResource,
                out int rawPhysAtk, out int rawMagAtk,
                out int rawPhysDef, out int rawMagDef,
                out float castSpeedBonus);

            if (!IsPlayer)
            {
                rawHp = Mathf.Max(50, Mathf.RoundToInt(rawHp * _enemyHpScale));
                rawPhysAtk = Mathf.Max(10, Mathf.RoundToInt(rawPhysAtk * _enemyAtkScale));
                rawMagAtk = Mathf.Max(10, Mathf.RoundToInt(rawMagAtk * _enemyAtkScale));
                rawPhysDef = Mathf.Max(5, Mathf.RoundToInt(rawPhysDef * _enemyDefScale));
                rawMagDef = Mathf.Max(5, Mathf.RoundToInt(rawMagDef * _enemyDefScale));
            }

            BasePhysicalAttack = rawPhysAtk;
            BaseMagicAttack = rawMagAtk;
            BasePhysicalDefense = rawPhysDef;
            BaseMagicDefense = rawMagDef;
            BaseSpeed = (Class == ClassType.Warrior ? 15 : 18) + 2 * (Level - 1);
            RankCastSpeedBonus = castSpeedBonus;

            // Origin modifiers over rank base stats
            float originHpMult = 1f;
            float originResMult = 1f;
            ShopDiscount = 0f;

            if (IsPlayer)
            {
                switch (Origin)
                {
                    case OriginType.Noble:
                        originResMult = 1.08f;
                        break;
                    case OriginType.Merchant:
                        originHpMult = 1.10f;
                        ShopDiscount = 0.10f;
                        break;
                    case OriginType.Peasant:
                        originHpMult = 1.08f;
                        originResMult = 1.10f;
                        break;
                }
            }

            int flatPhysAtk = 0;
            int flatMagAtk = 0;
            int flatPhysDef = 0;
            int flatMagDef = 0;
            Passives = IsPlayer
                ? ComputeReincarnationPassives(out flatPhysAtk, out flatMagAtk, out flatPhysDef, out flatMagDef)
                : new ReincarnationPassiveState();

            // Equipment contribution (amplified by Absolute Arsenal Mastery when active)
            int equipPhysAtk = 0;
            int equipMagAtk = 0;
            int equipPhysDef = 0;
            int equipMagDef = 0;
            int equipSpeed = 0;
            float equipCrit = 0f;
            int defensiveWeightAndDef = 0;

            if (Weapon != null && CanUseEquipment(Weapon))
            {
                equipPhysAtk += Mathf.RoundToInt(Weapon.PhysicalAttack * Passives.WeaponStatMultiplier);
                equipMagAtk += Mathf.RoundToInt(Weapon.MagicAttack * Passives.WeaponStatMultiplier);
                equipSpeed += Weapon.SpeedBonus;
                equipCrit += Weapon.CritChanceBonus;
            }

            if (Armor != null && CanUseEquipment(Armor))
            {
                int scaledPhysDef = Mathf.RoundToInt(Armor.PhysicalDefense * Passives.ArmorStatMultiplier);
                int scaledMagDef = Mathf.RoundToInt(Armor.MagicDefense * Passives.ArmorStatMultiplier);
                equipPhysDef += scaledPhysDef;
                equipMagDef += scaledMagDef;
                defensiveWeightAndDef += scaledPhysDef + Armor.Weight;
                equipSpeed += Armor.SpeedBonus;
                equipCrit += Armor.CritChanceBonus;
            }

            if (Accessory != null && CanUseEquipment(Accessory))
            {
                equipPhysAtk += Mathf.RoundToInt(Accessory.PhysicalAttack * Passives.AccessoryStatMultiplier);
                equipMagAtk += Mathf.RoundToInt(Accessory.MagicAttack * Passives.AccessoryStatMultiplier);
                equipPhysDef += Mathf.RoundToInt(Accessory.PhysicalDefense * Passives.AccessoryStatMultiplier);
                equipMagDef += Mathf.RoundToInt(Accessory.MagicDefense * Passives.AccessoryStatMultiplier);
                equipSpeed += Accessory.SpeedBonus;
                equipCrit += Accessory.CritChanceBonus;
            }

            int totalPhysAtk = Mathf.RoundToInt((rawPhysAtk + flatPhysAtk + equipPhysAtk) * (1f + Passives.GlobalAttackPercent + Passives.PhysicalDamageBonusPercent));
            int totalMagAtk = Mathf.RoundToInt((rawMagAtk + flatMagAtk + equipMagAtk) * (1f + Passives.GlobalAttackPercent));
            int totalPhysDef = rawPhysDef + flatPhysDef + equipPhysDef;
            int totalMagDef = rawMagDef + flatMagDef + equipMagDef;

            // Versatile Arsenal Lv 11+: 10% of total defense converts into attack and vice versa
            if (Passives.CrossConvertDefAtkRatio > 0f)
            {
                int bonusAtkFromDef = Mathf.RoundToInt((totalPhysDef + totalMagDef) * 0.5f * Passives.CrossConvertDefAtkRatio);
                int bonusDefFromAtk = Mathf.RoundToInt((totalPhysAtk + totalMagAtk) * 0.5f * Passives.CrossConvertDefAtkRatio);
                totalPhysAtk += bonusAtkFromDef;
                totalMagAtk += bonusAtkFromDef;
                totalPhysDef += bonusDefFromAtk;
                totalMagDef += bonusDefFromAtk;
            }

            PhysicalAttack = Mathf.Max(1, totalPhysAtk);
            MagicAttack = Mathf.Max(0, totalMagAtk);
            PhysicalDefense = Mathf.Max(0, totalPhysDef);
            MagicDefense = Mathf.Max(0, totalMagDef);

            int defenseHpBonus = Mathf.RoundToInt(defensiveWeightAndDef * Passives.DefenseToHpRatio);
            float totalHpMultiplier = originHpMult * (1f + Passives.MaxHpBonusPercent);
            MaxHP = Mathf.Max(10, Mathf.RoundToInt(rawHp * totalHpMultiplier) + defenseHpBonus);
            MaxResource = Mathf.Max(0, Mathf.RoundToInt(rawResource * originResMult));

            BaseSpeed += equipSpeed;
            CritChance = Mathf.Clamp01(0.05f + equipCrit + Passives.CritChanceBonus);
            CritDamageMultiplier = 1.50f + Passives.CritDamageBonus;

            if (IsPlayer)
            {
                PhysicalResistance = Mathf.Clamp(Passives.PhysicalResistanceBonus + Passives.GeneralResistanceBonus, 0f, 0.85f);
                MagicResistance = Mathf.Clamp(Passives.MagicResistanceBonus + Passives.GeneralResistanceBonus, 0f, 0.85f);
                ElementalResistance = Mathf.Clamp(Passives.ElementalResistanceBonus + Passives.GeneralResistanceBonus, 0f, 0.85f);
            }
            else
            {
                PhysicalResistance = Mathf.Clamp(_enemyBasePhysRes, 0f, 0.85f);
                MagicResistance = Mathf.Clamp(_enemyBaseMagRes, 0f, 0.85f);
                ElementalResistance = Mathf.Clamp(_enemyBaseElemRes, 0f, 0.85f);
            }

            if (restoreVitals)
            {
                CurrentHP = MaxHP;
                CurrentResource = MaxResource;
            }
            else
            {
                CurrentHP = Mathf.Clamp(CurrentHP, 0, MaxHP);
                CurrentResource = Mathf.Clamp(CurrentResource, 0, MaxResource);
            }
        }

        private bool CanUseEquipment(EquipmentData item)
        {
            if (item == null || !item.IsIntact) return false;
            int requiredLevel = Mathf.Max(1, Mathf.FloorToInt(item.RequiredLevel * (1f - Passives.GearLevelRequirementReduction)));
            return Level >= requiredLevel;
        }

        private static void GetRankBaseStats(
            ClassType classType, RankType rank, float t,
            out int hp, out int resource,
            out int physAtk, out int magAtk,
            out int physDef, out int magDef,
            out float castSpeedBonus)
        {
            if (classType == ClassType.Warrior)
            {
                castSpeedBonus = 0f;
                switch (rank)
                {
                    case RankType.Rank1:
                        physAtk = LerpInt(20, 40, t);
                        physDef = LerpInt(15, 30, t);
                        hp = LerpInt(500, 800, t);
                        resource = 100;
                        break;
                    case RankType.Rank2:
                        physAtk = LerpInt(60, 100, t);
                        physDef = LerpInt(50, 80, t);
                        hp = LerpInt(1500, 2500, t);
                        resource = 300;
                        break;
                    case RankType.Rank3:
                        physAtk = LerpInt(150, 250, t);
                        physDef = LerpInt(120, 200, t);
                        hp = LerpInt(4000, 6000, t);
                        resource = 700;
                        break;
                    case RankType.Rank4:
                        physAtk = LerpInt(350, 500, t);
                        physDef = LerpInt(300, 450, t);
                        hp = LerpInt(10000, 15000, t);
                        resource = 1500;
                        break;
                    default:
                        physAtk = LerpInt(800, 1200, t);
                        physDef = LerpInt(700, 1000, t);
                        hp = LerpInt(25000, 40000, t);
                        resource = 3000;
                        break;
                }

                magAtk = 0;
                magDef = Mathf.RoundToInt(physDef * 0.40f);
            }
            else
            {
                // Mage HP is closed rule: 60% of Warrior HP per rank (300-500, 900-1500, 2400-3600, 6000-9000, 15000-24000).
                switch (rank)
                {
                    case RankType.Rank1:
                        magAtk = LerpInt(30, 50, t);
                        magDef = LerpInt(20, 40, t);
                        hp = LerpInt(300, 500, t);
                        resource = LerpInt(400, 700, t);
                        castSpeedBonus = 0.00f;
                        break;
                    case RankType.Rank2:
                        magAtk = LerpInt(90, 150, t);
                        magDef = LerpInt(70, 110, t);
                        hp = LerpInt(900, 1500, t);
                        resource = LerpInt(1200, 2000, t);
                        castSpeedBonus = 0.10f;
                        break;
                    case RankType.Rank3:
                        magAtk = LerpInt(250, 400, t);
                        magDef = LerpInt(200, 320, t);
                        hp = LerpInt(2400, 3600, t);
                        resource = LerpInt(3500, 5500, t);
                        castSpeedBonus = 0.25f;
                        break;
                    case RankType.Rank4:
                        magAtk = LerpInt(600, 900, t);
                        magDef = LerpInt(500, 750, t);
                        hp = LerpInt(6000, 9000, t);
                        resource = LerpInt(8000, 12000, t);
                        castSpeedBonus = 0.40f;
                        break;
                    default:
                        magAtk = LerpInt(1500, 2500, t);
                        magDef = LerpInt(1200, 2000, t);
                        hp = LerpInt(15000, 24000, t);
                        resource = LerpInt(20000, 30000, t);
                        castSpeedBonus = 0.60f;
                        break;
                }

                physAtk = Mathf.RoundToInt(magAtk * 0.35f);
                physDef = Mathf.RoundToInt(magDef * 0.40f);
            }
        }

        private static int LerpInt(int min, int max, float t)
        {
            return Mathf.RoundToInt(Mathf.Lerp(min, max, Mathf.Clamp01(t)));
        }

        private ReincarnationPassiveState ComputeReincarnationPassives(
            out int flatPhysAtk, out int flatMagAtk, out int flatPhysDef, out int flatMagDef)
        {
            flatPhysAtk = 0;
            flatMagAtk = 0;
            flatPhysDef = 0;
            flatMagDef = 0;

            var p = new ReincarnationPassiveState();

            switch (ReincarnationAbility)
            {
                case ReincarnationAbilityType.TimeControl:
                    p.ActiveFormName = "Control del Tiempo";
                    if (Level <= 10) { p.TimeControlStoppedSeconds = 0.5f; p.TimeControlExtraTurns = 1; }
                    else if (Level <= 20) { p.TimeControlStoppedSeconds = 1.0f; p.TimeControlExtraTurns = 2; }
                    else if (Level <= 30) { p.TimeControlStoppedSeconds = 1.5f; p.TimeControlExtraTurns = 3; }
                    else if (Level <= 47) { p.TimeControlStoppedSeconds = 2.0f; p.TimeControlExtraTurns = 4; }
                    else { p.TimeControlStoppedSeconds = 3.0f; p.TimeControlExtraTurns = 5; }
                    p.Summary = $"Detiene el tiempo {p.TimeControlStoppedSeconds:0.#}s: +{p.TimeControlExtraTurns} turno(s) extra (CD 6).";
                    break;

                case ReincarnationAbilityType.BeastDominion:
                    p.ActiveFormName = "Dominio y Control de Bestias";
                    if (Level <= 19) { p.MaxNormalBeasts = 1; p.MaxBossBeasts = 1; }
                    else if (Level <= 34) { p.MaxNormalBeasts = 2; p.MaxBossBeasts = 1; }
                    else if (Level <= 44) { p.MaxNormalBeasts = 2; p.MaxBossBeasts = 2; }
                    else { p.MaxNormalBeasts = 3; p.MaxBossBeasts = 3; }
                    p.Summary = $"Subyuga bestias <=5% HP (Nivel <= {Level}). Máx: {p.MaxNormalBeasts} normales o {p.MaxBossBeasts} jefe.";
                    break;

                case ReincarnationAbilityType.BestialDivineBody:
                    ApplyBestialBodyPassives(p, ref flatPhysAtk, ref flatMagAtk, ref flatPhysDef, ref flatMagDef);
                    break;

                case ReincarnationAbilityType.AbsoluteArsenalMastery:
                    ApplyArsenalMasteryPassives(p, ref flatPhysAtk, ref flatMagAtk, ref flatPhysDef, ref flatMagDef);
                    break;
            }

            return p;
        }

        private void ApplyBestialBodyPassives(
            ReincarnationPassiveState p,
            ref int flatPhysAtk, ref int flatMagAtk, ref int flatPhysDef, ref int flatMagDef)
        {
            switch (BeastLineage)
            {
                case BeastLineageType.Kitsune:
                    p.ActiveFormName = "Kitsune (Zorro Astral)";
                    // 1-10
                    flatMagAtk += 10;
                    p.FlatSpeedBonus += 5;
                    p.LightEnergyManaCostReduction = 0.05f;
                    // 11-20
                    if (Level >= 11)
                    {
                        flatMagDef += 40;
                        flatMagAtk += 35;
                        p.ManaRegenPerTurnPercent = 0.03f;
                    }
                    // 21-30
                    if (Level >= 21)
                    {
                        flatMagAtk += 60;
                        flatMagDef += 55;
                        p.MagicPenetrationPercent = 0.05f;
                    }
                    // 31-47
                    if (Level >= 31)
                    {
                        p.ActiveFormName = "Espíritu Místico";
                        flatMagAtk += 90;
                        p.GlobalAttackPercent = 0.20f;
                        p.MagicPenetrationPercent = 0.10f;
                        p.MagicResistanceBonus = 0.25f;
                        p.ElementalResistanceBonus = 0.20f;
                    }
                    // 48-50
                    if (Level >= 48)
                    {
                        p.ActiveFormName = "Dragón Celestial";
                        flatMagAtk += 120;
                        flatMagDef += 80;
                        p.GlobalAttackPercent = 0.35f;
                        p.MagicPenetrationPercent = 0.20f;
                        p.MagicResistanceBonus = 0.30f;
                        p.StatusDamageReduction = 0.20f;
                        p.HasPrimordialBreath = true;
                    }
                    p.Summary = $"{p.ActiveFormName}: +{flatMagAtk} F.Mag, +{flatMagDef} Def.Mag, Pen {p.MagicPenetrationPercent * 100:0}%, ResMag {p.MagicResistanceBonus * 100:0}%.";
                    break;

                case BeastLineageType.Basilisk:
                    p.ActiveFormName = "Basilisco Menor";
                    // 1-10
                    flatPhysAtk += 10;
                    flatPhysDef += 20;
                    p.IsStunImmune = true; // Inmune a derribo menor / Aturdimiento per combat doc
                    // 11-20
                    if (Level >= 11)
                    {
                        flatPhysDef += 40;
                        flatPhysAtk += 35;
                        p.HasDamageThresholdShield = true;
                    }
                    // 21-30
                    if (Level >= 21)
                    {
                        flatPhysAtk += 60;
                        flatPhysDef += 55;
                        p.MaxHpBonusPercent = 0.10f;
                        p.MagicResistanceBonus = 0.15f;
                        p.ElementalResistanceBonus = 0.10f;
                    }
                    // 31-47
                    if (Level >= 31)
                    {
                        p.ActiveFormName = "Behemoth Blindado";
                        flatPhysAtk += 90;
                        p.MaxHpBonusPercent = 0.30f;
                        p.PhysicalResistanceBonus = 0.25f;
                        p.MagicResistanceBonus = 0.20f;
                    }
                    // 48-50
                    if (Level >= 48)
                    {
                        p.ActiveFormName = "Hidra Abisal";
                        flatPhysAtk += 120;
                        flatPhysDef += 80;
                        p.MaxHpBonusPercent = 0.45f;
                        p.PhysicalDamageBonusPercent = 0.35f;
                        p.PhysicalResistanceBonus = 0.35f;
                        p.StunResistanceBonus = 0.20f;
                        p.MagicResistanceBonus = 0.20f;
                        p.HpRegenPerTurnPercent = 0.055f;
                    }
                    p.Summary = $"{p.ActiveFormName}: +{flatPhysDef} Def.Fís, +{p.MaxHpBonusPercent * 100:0}% HP, Inmune Aturdimiento.";
                    break;

                case BeastLineageType.Worg:
                    p.ActiveFormName = "Huargo (Lobo Sombrío)";
                    // 1-10
                    p.FlatSpeedBonus += 10;
                    flatPhysAtk += 5;
                    flatMagAtk += 5;
                    p.FastSkillCritBonus = 0.10f;
                    // 11-20
                    if (Level >= 11)
                    {
                        p.FlatSpeedBonus += 45;
                        flatPhysAtk += 20;
                        flatMagAtk += 20;
                        p.CooldownReductionPercent = 0.05f;
                    }
                    // 21-30
                    if (Level >= 21)
                    {
                        flatPhysAtk += 40;
                        flatMagAtk += 40;
                        p.FlatSpeedBonus += 35;
                        p.CritDamageBonus = 0.25f;
                    }
                    // 31-47
                    if (Level >= 31)
                    {
                        p.ActiveFormName = "Alfa de las Sombras";
                        flatPhysAtk += 65;
                        flatMagAtk += 65;
                        p.PercentSpeedBonus = 0.35f;
                        p.PhysicalResistanceBonus = 0.15f;
                        p.MagicResistanceBonus = 0.15f;
                    }
                    // 48-50
                    if (Level >= 48)
                    {
                        p.ActiveFormName = "Eidolon Astral";
                        flatPhysAtk += 80;
                        flatMagAtk += 80;
                        p.FlatSpeedBonus += 60;
                        p.CritChanceBonus = 0.30f;
                        p.CritDamageBonus = 0.25f;
                        p.PhysicalResistanceBonus = 0.20f;
                        p.MagicResistanceBonus = 0.20f;
                        p.HasPhantasmGlow = true;
                    }
                    p.Summary = $"{p.ActiveFormName}: +{p.FlatSpeedBonus} VEL, +{p.PercentSpeedBonus * 100:0}% VEL, Crit+{(p.CritChanceBonus + p.FastSkillCritBonus) * 100:0}%.";
                    break;
            }
        }

        private void ApplyArsenalMasteryPassives(
            ReincarnationPassiveState p,
            ref int flatPhysAtk, ref int flatMagAtk, ref int flatPhysDef, ref int flatMagDef)
        {
            switch (ArsenalPath)
            {
                case ArsenalPathType.Offensive:
                    p.ActiveFormName = "Arsenal Ofensivo";
                    p.WeaponStatMultiplier = 1.10f;
                    p.ExpBonusPercent = 0.10f;

                    if (Level >= 11)
                    {
                        p.WeaponStatMultiplier = 1.20f;
                        p.ExpBonusPercent = 0f; // Replaces experience bonus per GDD
                        if (Class == ClassType.Warrior) flatPhysAtk += 10;
                        else flatMagAtk += 10;
                        p.CritGrantsSpeedBuff = true;
                    }
                    if (Level >= 21)
                    {
                        p.WeaponStatMultiplier = 2.00f;
                        p.ArmorPenetrationPercent = 0.10f;
                        p.MagicPenetrationPercent = 0.10f;
                    }
                    if (Level >= 31)
                    {
                        p.ActiveFormName = "Hoja Primordial";
                        p.WeaponStatMultiplier = 2.50f;
                        p.GlobalAttackPercent = 0.15f;
                        p.GeneralResistanceBonus = 0.15f;
                        p.ArmorPenetrationPercent = 0.20f;
                    }
                    if (Level >= 48)
                    {
                        p.ActiveFormName = "Arsenal del Dios de la Guerra";
                        p.WeaponStatMultiplier = 3.00f;
                        p.GlobalAttackPercent = 0.30f;
                        p.GeneralResistanceBonus = 0.25f;
                        p.CritDamageTakenReduction = 0.20f;
                        p.HasCataclysmicStrike = true;
                    }
                    p.Summary = $"{p.ActiveFormName}: Arma x{p.WeaponStatMultiplier:0.0#}, +{p.GlobalAttackPercent * 100:0}% Fuerza, Pen {p.ArmorPenetrationPercent * 100:0}%.";
                    break;

                case ArsenalPathType.Defensive:
                    p.ActiveFormName = "Arsenal Defensivo";
                    p.ArmorStatMultiplier = 1.15f;
                    p.DefenseToHpRatio = 0.10f;

                    if (Level >= 11)
                    {
                        p.ArmorStatMultiplier = 1.30f;
                        if (Class == ClassType.Warrior) flatPhysDef += 15;
                        else flatMagDef += 15;
                        p.CritDamageTakenReduction = 0.10f;
                    }
                    if (Level >= 21)
                    {
                        p.ArmorStatMultiplier = 2.00f;
                        if (Class == ClassType.Warrior) flatPhysDef += 35;
                        else flatMagDef += 35;
                        p.DefenseHpRegenPerTurnPercent = 0.01f;
                    }
                    if (Level >= 31)
                    {
                        p.ActiveFormName = "Fortaleza Inquebrantable";
                        p.ArmorStatMultiplier = 2.50f;
                        p.MaxHpBonusPercent = 0.20f;
                        if (Class == ClassType.Warrior) flatPhysDef += 45;
                        else flatMagDef += 45;
                        p.PhysicalResistanceBonus = 0.25f;
                        p.MagicResistanceBonus = 0.20f;
                    }
                    if (Level >= 48)
                    {
                        p.ActiveFormName = "Bastión del Titán Imparable";
                        p.ArmorStatMultiplier = 3.00f;
                        p.MaxHpBonusPercent = 0.35f;
                        p.HealingReceivedBonus = 0.20f;
                        p.PhysicalResistanceBonus = 0.40f;
                        p.MagicResistanceBonus = 0.30f;
                        if (Armor != null && Armor.IsIntact)
                        {
                            p.IsStunImmune = true;
                            p.IsSlowImmune = true;
                        }
                    }
                    p.Summary = $"{p.ActiveFormName}: Armadura x{p.ArmorStatMultiplier:0.0#}, +{p.MaxHpBonusPercent * 100:0}% HP, ResFís {p.PhysicalResistanceBonus * 100:0}%.";
                    break;

                case ArsenalPathType.Versatile:
                    p.ActiveFormName = "Arsenal Versátil";
                    p.WeaponStatMultiplier = 1.05f;
                    p.ArmorStatMultiplier = 1.05f;
                    p.AccessoryStatMultiplier = 1.05f;
                    p.GearLevelRequirementReduction = 0.10f;

                    if (Level >= 11)
                    {
                        p.WeaponStatMultiplier = 1.12f;
                        p.ArmorStatMultiplier = 1.12f;
                        p.AccessoryStatMultiplier = 1.12f;
                        p.CrossConvertDefAtkRatio = 0.10f;
                    }
                    if (Level >= 21)
                    {
                        p.AccessoryStatMultiplier = 2.00f;
                        p.WeaponStatMultiplier = 1.25f;
                        p.ArmorStatMultiplier = 1.25f;
                        p.CooldownReductionPercent = 0.08f;
                    }
                    if (Level >= 31)
                    {
                        p.ActiveFormName = "Arsenal Arcano-Marcial";
                        p.WeaponStatMultiplier = 2.00f;
                        p.ArmorStatMultiplier = 2.00f;
                        p.PercentSpeedBonus = 0.12f;
                        p.GeneralResistanceBonus = 0.15f;
                    }
                    if (Level >= 48)
                    {
                        p.ActiveFormName = "Arsenal del Monarca Versátil";
                        p.WeaponStatMultiplier = 2.00f;
                        p.ArmorStatMultiplier = 2.00f;
                        p.AccessoryStatMultiplier = 2.00f;
                        flatPhysAtk += 80;
                        flatMagAtk += 80;
                        flatPhysDef += 80;
                        flatMagDef += 80;
                        p.CritChanceBonus = 0.20f;
                        p.PercentSpeedBonus = 0.20f;
                        p.GeneralResistanceBonus = 0.30f;
                        p.HasPerfectResonance = true;
                    }
                    p.Summary = $"{p.ActiveFormName}: Equipo x{p.WeaponStatMultiplier:0.0#}, Acc x{p.AccessoryStatMultiplier:0.0#}, Res +{p.GeneralResistanceBonus * 100:0}%.";
                    break;
            }
        }

        public int GetEffectiveAttack(bool magical)
        {
            int atk = magical ? MagicAttack : PhysicalAttack;
            if (HasStatus(StatusEffectType.Weakness))
            {
                atk = Mathf.RoundToInt(atk * 0.80f);
            }
            return Mathf.Max(1, atk);
        }

        public int GetEffectiveDefense(bool magical)
        {
            if (magical)
            {
                return Mathf.Max(0, MagicDefense);
            }

            float mult = TempPhysicalDefenseBoostTurns > 0 ? 1f + TempPhysicalDefenseBoostPercent : 1f;
            return Mathf.Max(0, Mathf.RoundToInt(PhysicalDefense * mult));
        }

        public float GetEffectiveMagicResistance()
        {
            float boost = TempMagicResistanceBoostTurns > 0 ? TempMagicResistanceBoostPercent : 0f;
            return Mathf.Clamp(MagicResistance + boost, 0f, 0.85f);
        }

        public float GetEffectiveElementalResistance()
        {
            return Mathf.Clamp(ElementalResistance - ElementalResistanceDebuffPercent, 0f, 0.85f);
        }

        public int GetEffectiveSpeed()
        {
            float totalSpeed = BaseSpeed + Passives.FlatSpeedBonus;
            float percentBonus = RankCastSpeedBonus + Passives.PercentSpeedBonus;

            if (TempSpeedModifierTurns > 0)
            {
                if (TempSpeedModifierPercent > 0f || !Passives.IsSlowImmune)
                {
                    percentBonus += TempSpeedModifierPercent;
                }
            }

            if (HasStatus(StatusEffectType.Paralysis) && !Passives.IsSlowImmune)
            {
                percentBonus -= 0.30f;
            }

            float finalSpeed = totalSpeed * Mathf.Max(0.10f, 1f + percentBonus);
            return Mathf.Max(1, Mathf.RoundToInt(finalSpeed));
        }

        public float GetEffectiveCritChance(SkillData skill = null)
        {
            float bonus = 0f;
            if (skill != null)
            {
                bonus += skill.CritChanceBonus;
                if (skill.IsFastSkill)
                {
                    bonus += Passives.FastSkillCritBonus;
                }
            }

            if (Passives.HasPhantasmGlow)
            {
                bonus += Mathf.Min(15, PhantasmGlowStacks) * 0.025f;
            }

            return Mathf.Clamp01(CritChance + bonus);
        }

        public int GetAdjustedResourceCost(SkillData skill)
        {
            if (skill == null || skill.ResourceCost <= 0) return 0;

            float cost = skill.ResourceCost;
            if (skill.Category == SkillCategory.MageSpell &&
                Passives.LightEnergyManaCostReduction > 0f &&
                (skill.Element == ElementType.Light || skill.Element == ElementType.Lightning))
            {
                cost *= (1f - Passives.LightEnergyManaCostReduction);
            }

            return Mathf.Max(1, Mathf.RoundToInt(cost));
        }

        public int GetAdjustedCooldown(int baseCooldown)
        {
            if (baseCooldown <= 0) return 0;
            if (Passives.CooldownReductionPercent <= 0f) return baseCooldown;

            float reduced = baseCooldown * (1f - Passives.CooldownReductionPercent);
            return Mathf.Max(1, Mathf.RoundToInt(reduced));
        }

        public bool HasStatus(StatusEffectType type)
        {
            for (int i = 0; i < ActiveStatuses.Count; i++)
            {
                if (ActiveStatuses[i].Type == type && ActiveStatuses[i].RemainingTurns > 0)
                    return true;
            }
            return false;
        }

        public bool TryAddStatus(StatusEffectType type, int durationTurns, string sourceName, out string failReason)
        {
            failReason = string.Empty;

            if (type == StatusEffectType.Stun)
            {
                if (Passives.IsStunImmune)
                {
                    failReason = $"{Name} es inmune a Aturdimiento.";
                    return false;
                }

                if (Passives.StunResistanceBonus > 0f && UnityEngine.Random.value < Passives.StunResistanceBonus)
                {
                    failReason = $"{Name} resistió Aturdimiento.";
                    return false;
                }
            }

            if (type == StatusEffectType.Paralysis && Passives.IsSlowImmune)
            {
                failReason = $"{Name} es inmune a ralentización/parálisis por Muralla Viviente.";
                return false;
            }

            int dur = durationTurns > 0 ? durationTurns : StatusEffectInstance.GetDefaultDuration(type);
            for (int i = 0; i < ActiveStatuses.Count; i++)
            {
                if (ActiveStatuses[i].Type == type)
                {
                    ActiveStatuses[i].RemainingTurns = Mathf.Max(ActiveStatuses[i].RemainingTurns, dur);
                    return true;
                }
            }

            ActiveStatuses.Add(new StatusEffectInstance(type, dur, sourceName));
            return true;
        }

        public int RemoveStatus(StatusEffectType type)
        {
            int removed = 0;
            for (int i = ActiveStatuses.Count - 1; i >= 0; i--)
            {
                if (ActiveStatuses[i].Type == type)
                {
                    ActiveStatuses.RemoveAt(i);
                    removed++;
                }
            }
            return removed;
        }

        public int CleansePurifiableStatuses(int maxToCleanse = int.MaxValue)
        {
            int cleansed = 0;
            // Prioritize Burn first if cleansing 1 (synergy with Water spell Manto de Marea)
            for (int i = ActiveStatuses.Count - 1; i >= 0 && cleansed < maxToCleanse; i--)
            {
                if (ActiveStatuses[i].Type == StatusEffectType.Burn)
                {
                    ActiveStatuses.RemoveAt(i);
                    cleansed++;
                }
            }

            for (int i = ActiveStatuses.Count - 1; i >= 0 && cleansed < maxToCleanse; i--)
            {
                if (StatusEffectInstance.IsPurifiableByPurifyPotion(ActiveStatuses[i].Type))
                {
                    ActiveStatuses.RemoveAt(i);
                    cleansed++;
                }
            }

            return cleansed;
        }

        public int Heal(int rawAmount)
        {
            if (rawAmount <= 0 || CurrentHP <= 0) return 0;
            int boosted = Mathf.RoundToInt(rawAmount * (1f + Passives.HealingReceivedBonus));
            int before = CurrentHP;
            CurrentHP = Mathf.Min(MaxHP, CurrentHP + boosted);
            return CurrentHP - before;
        }

        public int RestoreResource(int amount)
        {
            if (amount <= 0) return 0;
            int before = CurrentResource;
            CurrentResource = Mathf.Min(MaxResource, CurrentResource + amount);
            return CurrentResource - before;
        }

        public int TakeDamage(int damage, out int absorbedByShield)
        {
            absorbedByShield = 0;
            if (damage <= 0) return 0;

            int remaining = damage;
            if (ShieldHP > 0 && ShieldDurationTurns > 0)
            {
                absorbedByShield = Mathf.Min(ShieldHP, remaining);
                ShieldHP -= absorbedByShield;
                remaining -= absorbedByShield;
                if (ShieldHP <= 0)
                {
                    ShieldDurationTurns = 0;
                }
            }

            int actualHpLoss = Mathf.Min(CurrentHP, remaining);
            CurrentHP = Mathf.Max(0, CurrentHP - remaining);
            AccumulatedDamageTakenInCombat += actualHpLoss;

            // Basilisco Lv 11-20: Upon receiving accumulated damage (>=20% MaxHP), grant 5% MaxHP shield once per threshold
            if (Passives.HasDamageThresholdShield && !BasiliskShieldTriggeredInCombat &&
                CurrentHP > 0 && AccumulatedDamageTakenInCombat >= Mathf.RoundToInt(MaxHP * 0.20f))
            {
                BasiliskShieldTriggeredInCombat = true;
                int bonusShield = Mathf.Max(1, Mathf.RoundToInt(MaxHP * 0.05f));
                ShieldHP += bonusShield;
                ShieldDurationTurns = Mathf.Max(ShieldDurationTurns, 2);
            }

            return actualHpLoss;
        }

        /// <summary>
        /// Closed rule: Player starts with 3 Soul Charges. At 0 HP loses 1 charge and revives with 1/3 MaxHP.
        /// Losing all 3 charges (SoulCharges == 0) results in permanent death.
        /// </summary>
        public bool TryReviveWithSoulCharge()
        {
            if (!IsPlayer) return false;
            if (CurrentHP > 0) return true;

            SoulCharges = Mathf.Max(0, SoulCharges - 1);
            if (SoulCharges > 0)
            {
                CurrentHP = Mathf.Max(1, Mathf.RoundToInt(MaxHP / 3f));
                return true;
            }

            CurrentHP = 0;
            return false;
        }

        public bool CanSubjugateBeast(CharacterStats enemy, out string reason)
        {
            reason = string.Empty;
            if (ReincarnationAbility != ReincarnationAbilityType.BeastDominion)
            {
                reason = "No posees Dominio y Control de Bestias.";
                return false;
            }

            if (enemy == null || !enemy.IsBeast)
            {
                reason = "El objetivo no es una bestia.";
                return false;
            }

            if (enemy.CurrentHP <= 0)
            {
                reason = "La bestia ha muerto; la habilidad falla.";
                return false;
            }

            float hpRatio = (float)enemy.CurrentHP / Mathf.Max(1, enemy.MaxHP);
            if (hpRatio > 0.05f)
            {
                reason = $"La bestia debe tener <= 5% de HP (actual: {hpRatio * 100f:0.0}%).";
                return false;
            }

            if (enemy.Level > Level)
            {
                reason = $"Nivel de la bestia ({enemy.Level}) supera tu nivel ({Level}).";
                return false;
            }

            // Cannot hold normal beasts and boss beasts simultaneously per GDD Anexo C
            bool hasNormal = false;
            bool hasBoss = false;
            int currentCount = 0;
            foreach (var b in TamedBeasts)
            {
                if (b.IsBoss) hasBoss = true;
                else hasNormal = true;
                currentCount++;
            }

            if (enemy.IsBossBeast && hasNormal)
            {
                reason = "No puedes controlar bestias normales y bestias jefe a la vez.";
                return false;
            }
            if (!enemy.IsBossBeast && hasBoss)
            {
                reason = "No puedes controlar bestias normales y bestias jefe a la vez.";
                return false;
            }

            int maxAllowed = enemy.IsBossBeast ? Passives.MaxBossBeasts : Passives.MaxNormalBeasts;
            if (currentCount >= maxAllowed)
            {
                reason = $"Límite de bestias alcanzado ({currentCount}/{maxAllowed}).";
                return false;
            }

            return true;
        }

        public void ResetCombatTransientState()
        {
            ActiveStatuses.Clear();
            SkillCooldowns.Clear();
            ShieldHP = 0;
            ShieldDurationTurns = 0;
            TempPhysicalDefenseBoostPercent = 0f;
            TempPhysicalDefenseBoostTurns = 0;
            TempMagicResistanceBoostPercent = 0f;
            TempMagicResistanceBoostTurns = 0;
            TempSpeedModifierPercent = 0f;
            TempSpeedModifierTurns = 0;
            ElementalResistanceDebuffPercent = 0f;
            DodgeNextBasicAttack = false;
            PhantasmGlowStacks = 0;
            AccumulatedDamageTakenInCombat = 0;
            BasiliskShieldTriggeredInCombat = false;
            DefenseRegenAccumulatedInCombat = 0;
            PerfectResonanceUsedThisTurn = false;
            LastUsedSkillId = null;
        }

        public int GetCooldownRemaining(string skillId)
        {
            return SkillCooldowns.TryGetValue(skillId, out int turns) ? Mathf.Max(0, turns) : 0;
        }

        public void PutOnCooldown(string skillId, int baseCooldownTurns)
        {
            int adjusted = GetAdjustedCooldown(baseCooldownTurns);
            if (adjusted > 0)
            {
                SkillCooldowns[skillId] = adjusted;
            }
        }

        public void TickTurnEndTimers()
        {
            // Decrement cooldowns
            var keys = new List<string>(SkillCooldowns.Keys);
            foreach (var key in keys)
            {
                SkillCooldowns[key]--;
                if (SkillCooldowns[key] <= 0)
                {
                    SkillCooldowns.Remove(key);
                }
            }

            // Decrement temporary buffs
            if (TempPhysicalDefenseBoostTurns > 0)
            {
                TempPhysicalDefenseBoostTurns--;
                if (TempPhysicalDefenseBoostTurns <= 0) TempPhysicalDefenseBoostPercent = 0f;
            }

            if (TempMagicResistanceBoostTurns > 0)
            {
                TempMagicResistanceBoostTurns--;
                if (TempMagicResistanceBoostTurns <= 0) TempMagicResistanceBoostPercent = 0f;
            }

            if (TempSpeedModifierTurns > 0)
            {
                TempSpeedModifierTurns--;
                if (TempSpeedModifierTurns <= 0) TempSpeedModifierPercent = 0f;
            }

            if (ShieldDurationTurns > 0)
            {
                ShieldDurationTurns--;
                if (ShieldDurationTurns <= 0) ShieldHP = 0;
            }

            // Decrement status durations
            for (int i = ActiveStatuses.Count - 1; i >= 0; i--)
            {
                ActiveStatuses[i].RemainingTurns--;
                if (ActiveStatuses[i].RemainingTurns <= 0)
                {
                    ActiveStatuses.RemoveAt(i);
                }
            }

            PerfectResonanceUsedThisTurn = false;
        }

        public void ReduceAllCooldownsByOne()
        {
            var keys = new List<string>(SkillCooldowns.Keys);
            foreach (var key in keys)
            {
                SkillCooldowns[key]--;
                if (SkillCooldowns[key] <= 0)
                {
                    SkillCooldowns.Remove(key);
                }
            }
        }
    }
}
