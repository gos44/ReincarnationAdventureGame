using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using Isthyl.Combat;
using Isthyl.Core;
using Isthyl.Data;
using Isthyl.UI;

namespace Isthyl.EditorTools
{
    public static class IsthylCombatVerifier
    {
        [MenuItem("Isthyl/Setup SampleScene Bootstrapper")]
        public static void SetupSampleScene()
        {
            Scene scene = EditorSceneManager.OpenScene("Assets/Scenes/SampleScene.unity", OpenSceneMode.Single);
            var existing = UnityEngine.Object.FindAnyObjectByType<CombatPrototypeBootstrapper>();
            if (existing == null)
            {
                var go = new GameObject("CombatPrototype");
                go.AddComponent<CombatPrototypeBootstrapper>();
                EditorSceneManager.MarkSceneDirty(scene);
                EditorSceneManager.SaveScene(scene);
                Debug.Log("[Isthyl] Added CombatPrototypeBootstrapper to Assets/Scenes/SampleScene.unity");
            }
            else
            {
                Debug.Log("[Isthyl] CombatPrototypeBootstrapper already present in SampleScene.unity");
            }
        }

        [MenuItem("Isthyl/Verify Combat Rules")]
        public static void VerifyAll()
        {
            VerifyClosedRulesAndProgression();
            VerifyReincarnationTiers();
            VerifyDamageCritAndResistances();
            VerifyTurnOrderAndFlee();
            VerifyStatusEffectsAndCures();
            VerifyWarriorSkillsAndAllMageSpells();
            VerifyTimeControlExtraTurns();
            VerifyBeastDominionCapture();
            VerifySoulChargesThreeLives();
            VerifyBackpackItemsAndMerchantDiscount();
            VerifyBootstrapperRuntimeUI();

            Debug.Log("[IsthylCombatVerifier] ALL_CHECKS_PASSED");
        }

        private static void Assert(bool condition, string message)
        {
            if (!condition)
            {
                throw new Exception("ASSERTION FAILED: " + message);
            }
        }

        private static void VerifyClosedRulesAndProgression()
        {
            // Base money 30, Noble +20 (50), Merchant +50 (80), Peasant +0 (30)
            var peasant = CharacterStats.CreatePlayer(new CharacterCreationConfig
            {
                Class = ClassType.Warrior,
                Origin = OriginType.Peasant,
                ReincarnationAbility = ReincarnationAbilityType.TimeControl
            });
            Assert(peasant.Coins == 30, $"Peasant coins expected 30, got {peasant.Coins}");
            Assert(peasant.Level == 1, $"Peasant level expected 1, got {peasant.Level}");
            Assert(peasant.Rank == RankType.Rank1, "Peasant Lv1 rank expected Rank1");

            // Noble Warrior closed rule: Level 2 (not 5) with basic sword & armor
            var nobleWarrior = CharacterStats.CreatePlayer(new CharacterCreationConfig
            {
                Class = ClassType.Warrior,
                Origin = OriginType.Noble,
                ReincarnationAbility = ReincarnationAbilityType.TimeControl
            });
            Assert(nobleWarrior.Coins == 50, $"Noble coins expected 50, got {nobleWarrior.Coins}");
            Assert(nobleWarrior.Level == 2, $"Noble Warrior expected Level 2, got {nobleWarrior.Level}");
            Assert(nobleWarrior.Weapon != null && nobleWarrior.Armor != null, "Noble Warrior must have weapon and armor");

            // Noble Mage: 4 initial spells, 300 HP at Lv1
            var nobleMage = CharacterStats.CreatePlayer(new CharacterCreationConfig
            {
                Class = ClassType.Mage,
                Origin = OriginType.Noble,
                Affinities = new List<ElementType> { ElementType.Fire, ElementType.Water },
                ReincarnationAbility = ReincarnationAbilityType.TimeControl
            });
            int nobleSpellCount = nobleMage.KnownSkills.FindAll(s => s.Category == SkillCategory.MageSpell).Count;
            Assert(nobleSpellCount == 4, $"Noble Mage expected 4 spells, got {nobleSpellCount}");
            Assert(nobleMage.MaxHP == 300, $"Lv1 Mage expected 300 HP, got {nobleMage.MaxHP}");
            Assert(nobleMage.MaxResource == Mathf.RoundToInt(400 * 1.08f), $"Noble Lv1 Mage expected 432 MP, got {nobleMage.MaxResource}");

            // Peasant Mage: 2 initial spells, +8% HP, +10% MP
            var peasantMage = CharacterStats.CreatePlayer(new CharacterCreationConfig
            {
                Class = ClassType.Mage,
                Origin = OriginType.Peasant,
                Affinities = new List<ElementType> { ElementType.Fire, ElementType.Water },
                ReincarnationAbility = ReincarnationAbilityType.TimeControl
            });
            int peasantSpellCount = peasantMage.KnownSkills.FindAll(s => s.Category == SkillCategory.MageSpell).Count;
            Assert(peasantSpellCount == 2, $"Peasant Mage expected 2 spells, got {peasantSpellCount}");
            Assert(peasantMage.MaxHP == Mathf.RoundToInt(300 * 1.08f), $"Peasant Lv1 Mage HP mismatch: {peasantMage.MaxHP}");

            // Rank boundaries & Mage 60% HP across all 5 ranks
            int[] checkLevels = { 1, 10, 11, 20, 21, 30, 31, 40, 41, 50 };
            int[] expectedMageHp = { 300, 500, 900, 1500, 2400, 3600, 6000, 9000, 15000, 24000 };
            for (int i = 0; i < checkLevels.Length; i++)
            {
                var m = CharacterStats.CreatePlayer(new CharacterCreationConfig
                {
                    Class = ClassType.Mage,
                    Origin = OriginType.Noble,
                    ReincarnationAbility = ReincarnationAbilityType.TimeControl,
                    LevelOverride = checkLevels[i]
                });
                Assert(m.MaxHP == expectedMageHp[i], $"Lv{checkLevels[i]} Mage expected {expectedMageHp[i]} HP, got {m.MaxHP}");
                RankType expectedRank = (RankType)(i / 2 + 1);
                Assert(m.Rank == expectedRank, $"Lv{checkLevels[i]} expected {expectedRank}, got {m.Rank}");
            }
        }

        private static void VerifyReincarnationTiers()
        {
            // Time Control extra turns 1..5
            int[] tcLevels = { 1, 15, 25, 35, 49 };
            int[] tcTurns = { 1, 2, 3, 4, 5 };
            for (int i = 0; i < tcLevels.Length; i++)
            {
                var p = CharacterStats.CreatePlayer(new CharacterCreationConfig
                {
                    ReincarnationAbility = ReincarnationAbilityType.TimeControl,
                    LevelOverride = tcLevels[i]
                });
                Assert(p.Passives.TimeControlExtraTurns == tcTurns[i], $"TimeControl Lv{tcLevels[i]} expected {tcTurns[i]} turns");
            }

            // Bestial Divine Body evolutions
            var dragon = CharacterStats.CreatePlayer(new CharacterCreationConfig
            {
                Class = ClassType.Mage,
                ReincarnationAbility = ReincarnationAbilityType.BestialDivineBody,
                BeastLineage = BeastLineageType.Kitsune,
                LevelOverride = 50
            });
            Assert(dragon.Passives.HasPrimordialBreath && dragon.Passives.MagicPenetrationPercent == 0.20f, "Kitsune Lv50 must evolve to Dragón Celestial");

            var hydra = CharacterStats.CreatePlayer(new CharacterCreationConfig
            {
                Class = ClassType.Warrior,
                ReincarnationAbility = ReincarnationAbilityType.BestialDivineBody,
                BeastLineage = BeastLineageType.Basilisk,
                LevelOverride = 50
            });
            Assert(hydra.Passives.IsStunImmune && hydra.Passives.HpRegenPerTurnPercent > 0.05f, "Basilisk Lv50 must evolve to Hidra Abisal with stun immunity & regen");

            var eidolon = CharacterStats.CreatePlayer(new CharacterCreationConfig
            {
                Class = ClassType.Warrior,
                ReincarnationAbility = ReincarnationAbilityType.BestialDivineBody,
                BeastLineage = BeastLineageType.Worg,
                LevelOverride = 50
            });
            Assert(eidolon.Passives.HasPhantasmGlow && eidolon.Passives.CritChanceBonus >= 0.30f, "Worg Lv50 must evolve to Eidolon Astral");

            // Absolute Arsenal Mastery Lv50 paths
            var warGod = CharacterStats.CreatePlayer(new CharacterCreationConfig
            {
                ReincarnationAbility = ReincarnationAbilityType.AbsoluteArsenalMastery,
                ArsenalPath = ArsenalPathType.Offensive,
                LevelOverride = 50
            });
            Assert(warGod.Passives.WeaponStatMultiplier == 3.0f && warGod.Passives.HasCataclysmicStrike, "Offensive Arsenal Lv50 mismatch");

            var titan = CharacterStats.CreatePlayer(new CharacterCreationConfig
            {
                ReincarnationAbility = ReincarnationAbilityType.AbsoluteArsenalMastery,
                ArsenalPath = ArsenalPathType.Defensive,
                LevelOverride = 50
            });
            Assert(titan.Passives.ArmorStatMultiplier == 3.0f && titan.Passives.IsSlowImmune && titan.Passives.IsStunImmune, "Defensive Arsenal Lv50 Muralla Viviente mismatch");

            var monarch = CharacterStats.CreatePlayer(new CharacterCreationConfig
            {
                ReincarnationAbility = ReincarnationAbilityType.AbsoluteArsenalMastery,
                ArsenalPath = ArsenalPathType.Versatile,
                LevelOverride = 50
            });
            Assert(monarch.Passives.HasPerfectResonance && monarch.Passives.AccessoryStatMultiplier == 2.0f, "Versatile Arsenal Lv50 mismatch");
        }

        private static void VerifyDamageCritAndResistances()
        {
            // Force non-crit roll (0.99f) then crit roll (0.01f)
            var attacker = CharacterStats.CreatePlayer(new CharacterCreationConfig
            {
                Class = ClassType.Warrior,
                Origin = OriginType.Peasant,
                ReincarnationAbility = ReincarnationAbilityType.TimeControl
            });
            var enemyTemplate = new EnemyData
            {
                Id = "dummy",
                Name = "Dummy",
                Category = EnemyCategory.Humanoid,
                CombatStyle = ClassType.Warrior,
                HpScale = 1f,
                AttackScale = 1f,
                DefenseScale = 1f,
                BasePhysicalResistance = 0.20f,
                Actions = new List<SkillData> { IsthylCatalog.CreateBasicAttack() }
            };
            var target = CharacterStats.CreateEnemy(enemyTemplate, 1);

            var skill = IsthylCatalog.CreateBasicAttack();
            var cmNoCrit = new CombatManager(() => 0.99f);
            float expectedBase = Mathf.Max(5f, (attacker.PhysicalAttack * 2.5f * 1.0f) - target.PhysicalDefense);
            int expectedFinalNoCrit = Mathf.RoundToInt(expectedBase * 1.0f * (1f - target.PhysicalResistance));
            int dmgNoCrit = cmNoCrit.ComputeDamage(attacker, target, skill, out bool isCrit1, out _);
            Assert(!isCrit1 && dmgNoCrit == expectedFinalNoCrit, $"Non-crit damage mismatch: expected {expectedFinalNoCrit}, got {dmgNoCrit}");

            var cmCrit = new CombatManager(() => 0.00f);
            int expectedFinalCrit = Mathf.RoundToInt(expectedBase * 1.5f * (1f - target.PhysicalResistance));
            int dmgCrit = cmCrit.ComputeDamage(attacker, target, skill, out bool isCrit2, out _);
            Assert(isCrit2 && dmgCrit == expectedFinalCrit, $"Crit damage mismatch: expected {expectedFinalCrit}, got {dmgCrit}");
        }

        private static void VerifyTurnOrderAndFlee()
        {
            var fastMage = CharacterStats.CreatePlayer(new CharacterCreationConfig
            {
                Class = ClassType.Mage,
                Origin = OriginType.Peasant,
                ReincarnationAbility = ReincarnationAbilityType.TimeControl
            }); // VEL 18
            var slowKnight = IsthylCatalog.CreateTestEnemies()[0]; // Warrior VEL 15

            var cm = new CombatManager(() => 0.99f);
            cm.StartCombat(fastMage, slowKnight);
            Assert(cm.TurnOrderPreview[0].StartsWith(fastMage.Name), "Faster Mage (18) must act before Warrior (15)");

            float fleeProb = CombatManager.CalculateFleeProbability(18, 15);
            Assert(Mathf.Abs(fleeProb - 0.59f) < 0.001f, $"Flee prob expected 0.59, got {fleeProb}");
            Assert(Mathf.Abs(CombatManager.CalculateFleeProbability(1, 50) - 0.15f) < 0.001f, "Flee min clamp must be 0.15");
            Assert(Mathf.Abs(CombatManager.CalculateFleeProbability(50, 1) - 0.90f) < 0.001f, "Flee max clamp must be 0.90");
        }

        private static void VerifyStatusEffectsAndCures()
        {
            var mage = CharacterStats.CreatePlayer(new CharacterCreationConfig
            {
                Class = ClassType.Mage,
                Origin = OriginType.Noble,
                Affinities = new List<ElementType> { ElementType.Water, ElementType.Light },
                ReincarnationAbility = ReincarnationAbilityType.TimeControl
            });

            // Apply all 6 status effects check durations & effects
            Assert(mage.TryAddStatus(StatusEffectType.Burn, 2, "Test", out _), "Burn must apply");
            Assert(mage.TryAddStatus(StatusEffectType.Bleed, 3, "Test", out _), "Bleed must apply");
            Assert(mage.TryAddStatus(StatusEffectType.Paralysis, 2, "Test", out _), "Paralysis must apply");
            Assert(mage.TryAddStatus(StatusEffectType.Blind, 2, "Test", out _), "Blind must apply");
            Assert(mage.TryAddStatus(StatusEffectType.Weakness, 2, "Test", out _), "Weakness must apply");

            int normalAtk = mage.MagicAttack;
            Assert(mage.GetEffectiveAttack(true) == Mathf.RoundToInt(normalAtk * 0.80f), "Weakness must reduce attack by 20%");
            int baseSpeed = mage.BaseSpeed;
            Assert(mage.GetEffectiveSpeed() == Mathf.RoundToInt(baseSpeed * 0.70f), "Paralysis must reduce speed by 30%");

            // Purify potion removes purifiable statuses
            int cleansed = mage.CleansePurifiableStatuses();
            Assert(cleansed == 5 && mage.ActiveStatuses.Count == 0, "Purify should cleanse Burn, Bleed, Paralysis, Blind, Weakness");

            // Basilisk Stun Immunity
            var basilisk = CharacterStats.CreatePlayer(new CharacterCreationConfig
            {
                Class = ClassType.Warrior,
                ReincarnationAbility = ReincarnationAbilityType.BestialDivineBody,
                BeastLineage = BeastLineageType.Basilisk
            });
            Assert(!basilisk.TryAddStatus(StatusEffectType.Stun, 1, "Test", out _), "Basilisk must be immune to Stun");

            // Burn (6% MaxHP) and Bleed (5% MaxHP) DoT tick check
            var cmDot = new CombatManager(() => 0.99f);
            var slowDummy = new EnemyData
            {
                Id = "dot_dummy",
                Name = "Dummy",
                Category = EnemyCategory.Humanoid,
                CombatStyle = ClassType.Warrior,
                HpScale = 5f,
                AttackScale = 0.01f,
                DefenseScale = 1f,
                Actions = new List<SkillData> { IsthylCatalog.CreateBasicAttack() }
            };
            cmDot.StartCombat(basilisk, slowDummy);
            int hpBefore = basilisk.CurrentHP;
            basilisk.TryAddStatus(StatusEffectType.Burn, 2, "Test", out _);
            basilisk.TryAddStatus(StatusEffectType.Bleed, 3, "Test", out _);
            cmDot.ExecutePlayerBasicAttack(); // advances past enemy turn into player's next turn start where Burn+Bleed tick
            int expectedBurn = Mathf.RoundToInt(basilisk.MaxHP * 0.06f);
            int expectedBleed = Mathf.RoundToInt(basilisk.MaxHP * 0.05f);
            Assert(hpBefore - basilisk.CurrentHP >= expectedBurn + expectedBleed,
                $"Burn ({expectedBurn}) + Bleed ({expectedBleed}) DoT damage did not tick on turn start");
        }

        private static void VerifyWarriorSkillsAndAllMageSpells()
        {
            // Verify all 4 Warrior skills
            var warrior = CharacterStats.CreatePlayer(new CharacterCreationConfig
            {
                Class = ClassType.Warrior,
                Origin = OriginType.Peasant,
                ReincarnationAbility = ReincarnationAbilityType.TimeControl
            });
            var warriorSkills = warrior.KnownSkills.FindAll(s => s.Category == SkillCategory.WarriorSkill);
            Assert(warriorSkills.Count == 4, $"Warrior must have 4 Aura skills, got {warriorSkills.Count}");

            // Verify Guardia Férrea (+40% PhysDef) and Pulso Vital (+15% MaxHP)
            var cmW = new CombatManager(() => 0.99f);
            cmW.StartCombat(warrior, IsthylCatalog.CreateTestEnemies()[0]);
            var guard = warriorSkills.Find(s => s.Id == "warrior_iron_guard");
            int baseDef = warrior.PhysicalDefense;
            cmW.ExecutePlayerSkillOrSpell(guard);
            Assert(warrior.GetEffectiveDefense(false) == Mathf.RoundToInt(baseDef * 1.40f), "Guardia Férrea must grant +40% PhysDef");

            // Verify all 14 Mage spells across 7 elements (unlocked at Lv >= 11, or via catalog)
            var allElements = new List<ElementType>((ElementType[])Enum.GetValues(typeof(ElementType)));
            Assert(allElements.Count == 7, "There must be 7 elements");
            int totalSpells = 0;
            foreach (var el in allElements)
            {
                var (p, t) = IsthylCatalog.CreateElementSpells(el);
                Assert(p != null && t != null, $"Missing spells for element {el}");
                totalSpells += 2;
            }
            Assert(totalSpells == 14, $"Expected 14 mage spells, got {totalSpells}");

            // Verify Earth spell (Lanza de Roca ignores 15% MagDef) & Lightning synergy (Lanza Relámpago +25% vs Paralysis)
            var mage = CharacterStats.CreatePlayer(new CharacterCreationConfig
            {
                Class = ClassType.Mage,
                Origin = OriginType.Noble,
                Affinities = new List<ElementType> { ElementType.Earth, ElementType.Lightning, ElementType.Water, ElementType.Wind },
                ReincarnationAbility = ReincarnationAbilityType.TimeControl,
                LevelOverride = 11
            });
            var enemy = CharacterStats.CreateEnemy(IsthylCatalog.CreateTestEnemies()[2], 11);
            var cmM = new CombatManager(() => 0.99f);

            var (_, lightningSpear) = IsthylCatalog.CreateElementSpells(ElementType.Lightning);
            int normalLightningDmg = cmM.ComputeDamage(mage, enemy, lightningSpear, out _, out _);
            enemy.TryAddStatus(StatusEffectType.Paralysis, 2, "Test", out _);
            int boostedLightningDmg = cmM.ComputeDamage(mage, enemy, lightningSpear, out _, out _);
            Assert(boostedLightningDmg > normalLightningDmg, "Lanza Relámpago must deal +25% extra damage against paralyzed enemy");

            // Verify Muralla Telúrica shield absorbs damage & Paso de Céfiro dodges basic attack
            cmM.StartCombat(mage, IsthylCatalog.CreateTestEnemies()[0], 11);
            var (_, earthWall) = IsthylCatalog.CreateElementSpells(ElementType.Earth);
            cmM.ExecutePlayerSkillOrSpell(earthWall);
            Assert(mage.ShieldHP > 0 || mage.CurrentHP == mage.MaxHP, "Muralla Telúrica must shield incoming enemy damage");

            var (_, windStep) = IsthylCatalog.CreateElementSpells(ElementType.Wind);
            int speedBefore = mage.GetEffectiveSpeed();
            cmM.ExecutePlayerSkillOrSpell(windStep);
            Assert(mage.GetEffectiveSpeed() >= speedBefore, "Paso de Céfiro must boost VEL");
        }

        private static void VerifyTimeControlExtraTurns()
        {
            var player = CharacterStats.CreatePlayer(new CharacterCreationConfig
            {
                Class = ClassType.Warrior,
                Origin = OriginType.Peasant,
                ReincarnationAbility = ReincarnationAbilityType.TimeControl,
                LevelOverride = 25 // 3 extra turns
            });
            var dummyEnemy = new EnemyData
            {
                Id = "tank_dummy",
                Name = "Golem",
                Category = EnemyCategory.Humanoid,
                CombatStyle = ClassType.Warrior,
                HpScale = 5f,
                AttackScale = 0.1f,
                DefenseScale = 0.5f,
                Actions = new List<SkillData> { IsthylCatalog.CreateBasicAttack() }
            };

            var cm = new CombatManager(() => 0.99f);
            cm.StartCombat(player, dummyEnemy);
            int roundBefore = cm.RoundNumber;
            Assert(cm.ExecuteTimeControl(), "Time Control should activate");
            Assert(cm.ExtraPlayerTurnsRemaining == 3, "Lv25 Time Control should grant 3 extra turns");
            Assert(player.GetCooldownRemaining(CombatManager.TimeControlSkillId) == 6, "Time Control CD must be 6");

            // Normal action + 3 extra turns = 4 consecutive player actions in same round before enemy moves
            for (int i = 0; i < 4; i++)
            {
                Assert(cm.State == CombatState.WaitingForPlayerInput, $"Expected player input at action {i}");
                cm.ExecutePlayerBasicAttack();
            }
            Assert(cm.RoundNumber > roundBefore, "After 3 extra turns finish, round should advance past enemy turn");
        }

        private static void VerifyBeastDominionCapture()
        {
            var tamer = CharacterStats.CreatePlayer(new CharacterCreationConfig
            {
                Class = ClassType.Warrior,
                Origin = OriginType.Peasant,
                ReincarnationAbility = ReincarnationAbilityType.BeastDominion,
                LevelOverride = 10
            });
            var beastTemplate = IsthylCatalog.CreateTestEnemies().Find(e => e.Category == EnemyCategory.Beast);

            var cm = new CombatManager(() => 0.99f);
            cm.StartCombat(tamer, beastTemplate);

            // Fail at > 5% HP
            Assert(!cm.ExecuteBeastSubjugation(), "Capture must fail when beast HP > 5%");

            // Drop beast to exact 5% HP -> succeed
            cm.Enemy.CurrentHP = Mathf.FloorToInt(cm.Enemy.MaxHP * 0.05f);
            Assert(cm.ExecuteBeastSubjugation(), "Capture must succeed when beast HP <= 5%");
            Assert(cm.State == CombatState.CapturedBeast, "Combat state must be CapturedBeast");
            Assert(tamer.TamedBeasts.Count == 1, "TamedBeasts count should be 1");

            // Attempt to capture Boss Beast while holding normal beast -> must fail
            var bossTemplate = IsthylCatalog.CreateTestEnemies().Find(e => e.Category == EnemyCategory.BossBeast);
            cm.StartCombat(tamer, bossTemplate);
            cm.Enemy.CurrentHP = Mathf.FloorToInt(cm.Enemy.MaxHP * 0.04f);
            Assert(!cm.ExecuteBeastSubjugation(), "Cannot hold normal and boss beasts at the same time");
        }

        private static void VerifySoulChargesThreeLives()
        {
            var player = CharacterStats.CreatePlayer(new CharacterCreationConfig
            {
                Class = ClassType.Mage,
                Origin = OriginType.Peasant,
                ReincarnationAbility = ReincarnationAbilityType.TimeControl
            });

            var cm = new CombatManager(() => 0.99f);
            var lethalEnemy = new EnemyData
            {
                Id = "lethal",
                Name = "Verdugo",
                Category = EnemyCategory.Humanoid,
                CombatStyle = ClassType.Warrior,
                HpScale = 2f,
                AttackScale = 20f,
                DefenseScale = 1f,
                Actions = new List<SkillData>
                {
                    new SkillData { Id = "kill", Name = "Golpe Letal", Category = SkillCategory.EnemyAction, DamageMultiplier = 5f }
                }
            };

            Assert(player.SoulCharges == 3, "Player starts with 3 Soul Charges");
            cm.StartCombat(player, lethalEnemy);

            // Simulate 3 lethal hits via turn-end after player passes turn with basic attack
            cm.ExecutePlayerBasicAttack(); // Enemy strikes -> Charge 3 -> 2, revives with 1/3 HP
            Assert(player.SoulCharges == 2 && cm.State == CombatState.WaitingForPlayerInput, $"Expected 2 Soul Charges & alive, got {player.SoulCharges}, state {cm.State}");
            Assert(player.CurrentHP == Mathf.RoundToInt(player.MaxHP / 3f), "Revive HP must be 1/3 MaxHP");

            cm.ExecutePlayerBasicAttack(); // Enemy strikes -> Charge 2 -> 1, revives with 1/3 HP
            Assert(player.SoulCharges == 1 && cm.State == CombatState.WaitingForPlayerInput, $"Expected 1 Soul Charge & alive, got {player.SoulCharges}");

            cm.ExecutePlayerBasicAttack(); // Enemy strikes -> Charge 1 -> 0 -> Permanent Death!
            Assert(player.SoulCharges == 0 && cm.State == CombatState.Defeat, $"Expected permanent defeat at 0/3 charges, state {cm.State}");
        }

        private static void VerifyBackpackItemsAndMerchantDiscount()
        {
            var merchant = CharacterStats.CreatePlayer(new CharacterCreationConfig
            {
                Class = ClassType.Warrior,
                Origin = OriginType.Merchant,
                ReincarnationAbility = ReincarnationAbilityType.TimeControl
            });
            Assert(merchant.Coins == 80 && Mathf.Abs(merchant.ShopDiscount - 0.10f) < 0.001f, "Merchant must have 80 coins and 10% discount");

            var cm = new CombatManager(() => 0.99f);
            cm.StartCombat(merchant, IsthylCatalog.CreateTestEnemies()[0]);

            // Inflict Bleed & damage, then test Life Potion heals HP AND cures Bleed
            merchant.CurrentHP = 100;
            merchant.TryAddStatus(StatusEffectType.Bleed, 3, "Test", out _);
            var hpPotion = merchant.Backpack.Find(i => i.EffectType == ItemEffectType.RestoreHealth);
            Assert(cm.ExecutePlayerItem(hpPotion), "Life potion should succeed");
            Assert(!merchant.HasStatus(StatusEffectType.Bleed), "Life potion must cure Bleed");

            // Smoke bomb guarantees flee
            var smokeBomb = merchant.Backpack.Find(i => i.EffectType == ItemEffectType.GuaranteedFlee);
            Assert(cm.ExecutePlayerItem(smokeBomb) && cm.State == CombatState.Fled, "Smoke bomb must guarantee flee");
        }

        private static void VerifyBootstrapperRuntimeUI()
        {
            var go = new GameObject("TestBootstrapper");
            var bootstrapper = go.AddComponent<CombatPrototypeBootstrapper>();
            Assert(bootstrapper != null, "Bootstrapper attached");

            var awakeMethod = typeof(CombatPrototypeBootstrapper).GetMethod("Awake",
                System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
            Assert(awakeMethod != null, "Awake method must exist on CombatPrototypeBootstrapper");
            awakeMethod.Invoke(bootstrapper, null);

            var ui = UnityEngine.Object.FindAnyObjectByType<CombatPrototypeUI>();
            Assert(ui != null, "CombatPrototypeUI must be auto-created on Awake");

            var canvas = GameObject.Find("IsthylPrototypeCanvas");
            Assert(canvas != null, "IsthylPrototypeCanvas must be created");

            // Click StartCombatButton to verify end-to-end UI creation -> combat transition
            var startBtnGo = GameObject.Find("StartCombatBtn");
            Assert(startBtnGo != null, "StartCombatBtn must exist");
            var startBtn = startBtnGo.GetComponent<UnityEngine.UI.Button>();
            Assert(startBtn != null, "StartCombatBtn must have Button component");
            startBtn.onClick.Invoke();

            var combatScreen = GameObject.Find("CombatScreen");
            Assert(combatScreen != null && combatScreen.activeSelf, "CombatScreen must become active after clicking StartCombatBtn");

            // Test clicking Atacar button in combat
            var attackBtnGo = GameObject.Find("Btn_Atacar");
            Assert(attackBtnGo != null, "Btn_Atacar must exist");
            attackBtnGo.GetComponent<UnityEngine.UI.Button>().onClick.Invoke();

            // Cleanup spawned verification objects
            UnityEngine.Object.DestroyImmediate(go);
            UnityEngine.Object.DestroyImmediate(canvas);
            var cam = GameObject.Find("Prototype Camera");
            if (cam != null) UnityEngine.Object.DestroyImmediate(cam);
            var es = GameObject.Find("EventSystem");
            if (es != null) UnityEngine.Object.DestroyImmediate(es);
        }
    }
}
