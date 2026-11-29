using System;
using System.Collections.Generic;

namespace Isthyl.Data
{
    /// <summary>
    /// Central catalog of Isthyl skills, spells, backpack items, equipment, enemies, and localized labels.
    /// </summary>
    public static class IsthylCatalog
    {
        public const int BaseStartingCoins = 30;

        public static string GetClassName(ClassType classType)
        {
            return classType == ClassType.Warrior ? "Guerrero (Aura)" : "Mago (Arcano)";
        }

        public static string GetOriginName(OriginType origin)
        {
            switch (origin)
            {
                case OriginType.Noble: return "Noble";
                case OriginType.Merchant: return "Mercader";
                case OriginType.Peasant: return "Campesino";
                default: return origin.ToString();
            }
        }

        public static string GetOriginSummary(OriginType origin, ClassType classType)
        {
            switch (origin)
            {
                case OriginType.Noble:
                    return classType == ClassType.Warrior
                        ? "+20 monedas (50), +8% Aura, inicia en Nivel 2 con espada y armadura básicas"
                        : "+20 monedas (50), +8% Maná, conoce 2 hechizos extra (4 iniciales)";
                case OriginType.Merchant:
                    return "+50 monedas (80), 10% descuento en compras, +10% Vida";
                case OriginType.Peasant:
                    return "30 monedas base, +10% Maná/Aura, +8% Vida";
                default:
                    return string.Empty;
            }
        }

        public static string GetElementName(ElementType element)
        {
            switch (element)
            {
                case ElementType.Fire: return "Fuego";
                case ElementType.Water: return "Agua";
                case ElementType.Earth: return "Tierra";
                case ElementType.Wind: return "Viento";
                case ElementType.Lightning: return "Rayo";
                case ElementType.Light: return "Luz";
                case ElementType.Dark: return "Oscuridad";
                default: return element.ToString();
            }
        }

        public static string GetAbilityName(ReincarnationAbilityType ability)
        {
            switch (ability)
            {
                case ReincarnationAbilityType.TimeControl: return "Control del Tiempo";
                case ReincarnationAbilityType.BeastDominion: return "Dominio y Control de Bestias";
                case ReincarnationAbilityType.BestialDivineBody: return "Cuerpo Divino Bestial";
                case ReincarnationAbilityType.AbsoluteArsenalMastery: return "Maestría del Arsenal Absoluto";
                default: return ability.ToString();
            }
        }

        public static string GetLineageName(BeastLineageType lineage)
        {
            switch (lineage)
            {
                case BeastLineageType.Kitsune: return "Kitsune (Mágica)";
                case BeastLineageType.Basilisk: return "Basilisco Menor (Tanque)";
                case BeastLineageType.Worg: return "Huargo (Ágil)";
                default: return lineage.ToString();
            }
        }

        public static string GetArsenalPathName(ArsenalPathType path)
        {
            switch (path)
            {
                case ArsenalPathType.Offensive: return "Vía Ofensiva";
                case ArsenalPathType.Defensive: return "Vía Defensiva";
                case ArsenalPathType.Versatile: return "Vía Versátil";
                default: return path.ToString();
            }
        }

        public static string GetRankName(ClassType classType, RankType rank)
        {
            if (classType == ClassType.Warrior)
            {
                switch (rank)
                {
                    case RankType.Rank1: return "Iniciado";
                    case RankType.Rank2: return "Oficial";
                    case RankType.Rank3: return "Comandante";
                    case RankType.Rank4: return "Maestro de Guerra";
                    case RankType.Rank5: return "Soberano de la Guerra";
                }
            }
            else
            {
                switch (rank)
                {
                    case RankType.Rank1: return "Aprendiz";
                    case RankType.Rank2: return "Adepto";
                    case RankType.Rank3: return "Archimago";
                    case RankType.Rank4: return "Gran Magus";
                    case RankType.Rank5: return "Magíster";
                }
            }

            return rank.ToString();
        }

        public static SkillData CreateBasicAttack()
        {
            return new SkillData
            {
                Id = "basic_attack",
                Name = "Ataque cuerpo a cuerpo",
                Description = "Golpe básico sin gasto de Aura ni Maná (100% Fuerza Física).",
                Category = SkillCategory.BasicAttack,
                TargetType = SkillTargetType.Enemy,
                IsMagical = false,
                IsFastSkill = true,
                ResourceCost = 0,
                CooldownTurns = 0,
                DamageMultiplier = 1.0f
            };
        }

        public static List<SkillData> CreateWarriorSkills()
        {
            return new List<SkillData>
            {
                new SkillData
                {
                    Id = "warrior_aura_slash",
                    Name = "Tajo de Aura",
                    Description = "Envuelve el arma en energía vital e inflige 145% de Fuerza Física.",
                    Category = SkillCategory.WarriorSkill,
                    TargetType = SkillTargetType.Enemy,
                    IsMagical = false,
                    IsFastSkill = true,
                    ResourceCost = 15,
                    CooldownTurns = 1,
                    DamageMultiplier = 1.45f
                },
                new SkillData
                {
                    Id = "warrior_iron_guard",
                    Name = "Guardia Férrea",
                    Description = "Aumenta la Defensa Física un +40% durante 2 turnos.",
                    Category = SkillCategory.WarriorSkill,
                    TargetType = SkillTargetType.Self,
                    IsMagical = false,
                    ResourceCost = 20,
                    CooldownTurns = 3,
                    DamageMultiplier = 0f,
                    SelfPhysicalDefenseBoostPercent = 0.40f,
                    SelfPhysicalDefenseBoostDuration = 2
                },
                new SkillData
                {
                    Id = "warrior_thunder_strike",
                    Name = "Golpe Atronador",
                    Description = "Inflige 125% de Fuerza Física y tiene 50% de aplicar Aturdimiento (1 turno).",
                    Category = SkillCategory.WarriorSkill,
                    TargetType = SkillTargetType.Enemy,
                    IsMagical = false,
                    ResourceCost = 25,
                    CooldownTurns = 3,
                    DamageMultiplier = 1.25f,
                    AppliesStatus = StatusEffectType.Stun,
                    StatusChance = 0.50f,
                    StatusDurationTurns = 1
                },
                new SkillData
                {
                    Id = "warrior_vital_pulse",
                    Name = "Pulso Vital",
                    Description = "Canaliza aura interna para recuperar el 15% de la Vida Máxima.",
                    Category = SkillCategory.WarriorSkill,
                    TargetType = SkillTargetType.Self,
                    IsMagical = false,
                    ResourceCost = 30,
                    CooldownTurns = 4,
                    DamageMultiplier = 0f,
                    HealMaxHpPercent = 0.15f
                }
            };
        }

        public static (SkillData primary, SkillData technique) CreateElementSpells(ElementType element)
        {
            switch (element)
            {
                case ElementType.Fire:
                    return (
                        new SkillData
                        {
                            Id = "spell_fire_1",
                            Name = "Ascua Ígnea",
                            Description = "120% F. Mágica + 35% prob. de Quemadura (2 turnos).",
                            Category = SkillCategory.MageSpell,
                            TargetType = SkillTargetType.Enemy,
                            Element = ElementType.Fire,
                            IsMagical = true,
                            IsFastSkill = true,
                            ResourceCost = 25,
                            CooldownTurns = 0,
                            DamageMultiplier = 1.20f,
                            AppliesStatus = StatusEffectType.Burn,
                            StatusChance = 0.35f,
                            StatusDurationTurns = 2
                        },
                        new SkillData
                        {
                            Id = "spell_fire_2",
                            Name = "Estallido Carmesí",
                            Description = "165% F. Mágica de daño directo en área.",
                            Category = SkillCategory.MageSpell,
                            TargetType = SkillTargetType.Enemy,
                            Element = ElementType.Fire,
                            IsMagical = true,
                            IsAreaOfEffect = true,
                            ResourceCost = 50,
                            CooldownTurns = 2,
                            DamageMultiplier = 1.65f
                        }
                    );

                case ElementType.Water:
                    return (
                        new SkillData
                        {
                            Id = "spell_water_1",
                            Name = "Chorro Presurizado",
                            Description = "115% F. Mágica y reduce la VEL enemiga un 15% (2 turnos).",
                            Category = SkillCategory.MageSpell,
                            TargetType = SkillTargetType.Enemy,
                            Element = ElementType.Water,
                            IsMagical = true,
                            IsFastSkill = true,
                            ResourceCost = 25,
                            CooldownTurns = 0,
                            DamageMultiplier = 1.15f,
                            TargetSpeedModifierPercent = -0.15f,
                            TargetSpeedModifierDuration = 2
                        },
                        new SkillData
                        {
                            Id = "spell_water_2",
                            Name = "Manto de Marea",
                            Description = "Restaura 18% de Vida Máxima y limpia 1 estado adverso.",
                            Category = SkillCategory.MageSpell,
                            TargetType = SkillTargetType.Self,
                            Element = ElementType.Water,
                            IsMagical = true,
                            ResourceCost = 45,
                            CooldownTurns = 3,
                            DamageMultiplier = 0f,
                            HealMaxHpPercent = 0.18f,
                            CuresNegativeStatusesCount = 1
                        }
                    );

                case ElementType.Earth:
                    return (
                        new SkillData
                        {
                            Id = "spell_earth_1",
                            Name = "Lanza de Roca",
                            Description = "130% F. Mágica; ignora 15% de la Defensa Mágica.",
                            Category = SkillCategory.MageSpell,
                            TargetType = SkillTargetType.Enemy,
                            Element = ElementType.Earth,
                            IsMagical = true,
                            IsFastSkill = true,
                            ResourceCost = 30,
                            CooldownTurns = 0,
                            DamageMultiplier = 1.30f,
                            IgnoreDefensePercent = 0.15f
                        },
                        new SkillData
                        {
                            Id = "spell_earth_2",
                            Name = "Muralla Telúrica",
                            Description = "Crea un escudo igual al 20% de la Vida Máxima (2 turnos).",
                            Category = SkillCategory.MageSpell,
                            TargetType = SkillTargetType.Self,
                            Element = ElementType.Earth,
                            IsMagical = true,
                            ResourceCost = 45,
                            CooldownTurns = 3,
                            DamageMultiplier = 0f,
                            ShieldMaxHpPercent = 0.20f,
                            ShieldDurationTurns = 2
                        }
                    );

                case ElementType.Wind:
                    return (
                        new SkillData
                        {
                            Id = "spell_wind_1",
                            Name = "Filo de Vendaval",
                            Description = "115% F. Mágica con +15% de probabilidad de crítico.",
                            Category = SkillCategory.MageSpell,
                            TargetType = SkillTargetType.Enemy,
                            Element = ElementType.Wind,
                            IsMagical = true,
                            IsFastSkill = true,
                            ResourceCost = 25,
                            CooldownTurns = 0,
                            DamageMultiplier = 1.15f,
                            CritChanceBonus = 0.15f
                        },
                        new SkillData
                        {
                            Id = "spell_wind_2",
                            Name = "Paso de Céfiro",
                            Description = "Aumenta la VEL un +30% (2 turnos) y esquiva el siguiente ataque básico.",
                            Category = SkillCategory.MageSpell,
                            TargetType = SkillTargetType.Self,
                            Element = ElementType.Wind,
                            IsMagical = true,
                            ResourceCost = 40,
                            CooldownTurns = 3,
                            DamageMultiplier = 0f,
                            SelfSpeedBoostPercent = 0.30f,
                            SelfSpeedBoostDuration = 2,
                            GrantsBasicAttackDodge = true
                        }
                    );

                case ElementType.Lightning:
                    return (
                        new SkillData
                        {
                            Id = "spell_lightning_1",
                            Name = "Descarga Estática",
                            Description = "125% F. Mágica + 30% prob. de Parálisis (2 turnos).",
                            Category = SkillCategory.MageSpell,
                            TargetType = SkillTargetType.Enemy,
                            Element = ElementType.Lightning,
                            IsMagical = true,
                            IsFastSkill = true,
                            ResourceCost = 30,
                            CooldownTurns = 0,
                            DamageMultiplier = 1.25f,
                            AppliesStatus = StatusEffectType.Paralysis,
                            StatusChance = 0.30f,
                            StatusDurationTurns = 2
                        },
                        new SkillData
                        {
                            Id = "spell_lightning_2",
                            Name = "Lanza Relámpago",
                            Description = "170% F. Mágica (+25% de daño extra si el enemigo sufre Parálisis).",
                            Category = SkillCategory.MageSpell,
                            TargetType = SkillTargetType.Enemy,
                            Element = ElementType.Lightning,
                            IsMagical = true,
                            ResourceCost = 55,
                            CooldownTurns = 2,
                            DamageMultiplier = 1.70f,
                            BonusDamageIfTargetStatus = StatusEffectType.Paralysis,
                            BonusDamagePercentIfTargetStatus = 0.25f
                        }
                    );

                case ElementType.Light:
                    return (
                        new SkillData
                        {
                            Id = "spell_light_1",
                            Name = "Destello Sagrado",
                            Description = "120% F. Mágica + 40% prob. de Ceguera (2 turnos).",
                            Category = SkillCategory.MageSpell,
                            TargetType = SkillTargetType.Enemy,
                            Element = ElementType.Light,
                            IsMagical = true,
                            IsAreaOfEffect = true,
                            IsFastSkill = true,
                            ResourceCost = 30,
                            CooldownTurns = 0,
                            DamageMultiplier = 1.20f,
                            AppliesStatus = StatusEffectType.Blind,
                            StatusChance = 0.40f,
                            StatusDurationTurns = 2
                        },
                        new SkillData
                        {
                            Id = "spell_light_2",
                            Name = "Bendición del Alba",
                            Description = "Restaura 22% de Vida Máxima, da +15% Res. Mágica (2 turnos) y cura Debilidad.",
                            Category = SkillCategory.MageSpell,
                            TargetType = SkillTargetType.Self,
                            Element = ElementType.Light,
                            IsMagical = true,
                            ResourceCost = 50,
                            CooldownTurns = 3,
                            DamageMultiplier = 0f,
                            HealMaxHpPercent = 0.22f,
                            SelfMagicResistanceBoostPercent = 0.15f,
                            SelfMagicResistanceBoostDuration = 2,
                            CuresWeakness = true
                        }
                    );

                case ElementType.Dark:
                default:
                    return (
                        new SkillData
                        {
                            Id = "spell_dark_1",
                            Name = "Toque Marchito",
                            Description = "115% F. Mágica + aplica Debilidad (2 turnos).",
                            Category = SkillCategory.MageSpell,
                            TargetType = SkillTargetType.Enemy,
                            Element = ElementType.Dark,
                            IsMagical = true,
                            IsFastSkill = true,
                            ResourceCost = 30,
                            CooldownTurns = 0,
                            DamageMultiplier = 1.15f,
                            AppliesStatus = StatusEffectType.Weakness,
                            StatusChance = 1.0f,
                            StatusDurationTurns = 2
                        },
                        new SkillData
                        {
                            Id = "spell_dark_2",
                            Name = "Sifón Sombrío",
                            Description = "140% F. Mágica y cura al mago por el 30% del daño infligido.",
                            Category = SkillCategory.MageSpell,
                            TargetType = SkillTargetType.Enemy,
                            Element = ElementType.Dark,
                            IsMagical = true,
                            ResourceCost = 50,
                            CooldownTurns = 2,
                            DamageMultiplier = 1.40f,
                            LifestealPercent = 0.30f
                        }
                    );
            }
        }

        public static List<SkillData> BuildStartingMageSpells(List<ElementType> affinities, OriginType origin, int level)
        {
            var result = new List<SkillData>();
            if (affinities == null || affinities.Count == 0)
            {
                affinities = new List<ElementType> { ElementType.Fire };
            }

            // Rank 2+ (Adepto, Lv >= 11) unlocks both spells of every chosen affinity.
            if (level >= 11)
            {
                foreach (var element in affinities)
                {
                    var (p, t) = CreateElementSpells(element);
                    result.Add(p);
                    result.Add(t);
                }
                return result;
            }

            // At Rank 1 (Aprendiz): 2 initial spells, or 4 if Noble origin.
            int cap = origin == OriginType.Noble ? 4 : 2;
            var primaries = new List<SkillData>();
            var techniques = new List<SkillData>();

            foreach (var element in affinities)
            {
                var (p, t) = CreateElementSpells(element);
                primaries.Add(p);
                techniques.Add(t);
            }

            foreach (var p in primaries)
            {
                if (result.Count >= cap) break;
                result.Add(p);
            }
            foreach (var t in techniques)
            {
                if (result.Count >= cap) break;
                result.Add(t);
            }

            return result;
        }

        public static List<ItemData> CreateDefaultBackpack()
        {
            return new List<ItemData>
            {
                new ItemData
                {
                    Id = "potion_hp",
                    Name = "Poción de Vida",
                    Description = "Restaura 40% de Vida Máxima (mín. 150 HP) y cura Sangrado.",
                    EffectType = ItemEffectType.RestoreHealth,
                    RestorePercent = 0.40f,
                    MinFlatRestore = 150,
                    Price = 15,
                    Quantity = 3,
                    CuresBleed = true
                },
                new ItemData
                {
                    Id = "potion_resource",
                    Name = "Poción de Maná/Aura",
                    Description = "Restaura 45% de Maná o Aura máximo (mín. 50).",
                    EffectType = ItemEffectType.RestoreResource,
                    RestorePercent = 0.45f,
                    MinFlatRestore = 50,
                    Price = 15,
                    Quantity = 3
                },
                new ItemData
                {
                    Id = "potion_purify",
                    Name = "Poción Purificadora",
                    Description = "Elimina Quemadura, Parálisis, Ceguera, Debilidad y Sangrado.",
                    EffectType = ItemEffectType.CureStatus,
                    Price = 12,
                    Quantity = 2,
                    CuresPurifiableStatuses = true
                },
                new ItemData
                {
                    Id = "smoke_bomb",
                    Name = "Bomba de Humo",
                    Description = "Garantiza la huida del combate al instante.",
                    EffectType = ItemEffectType.GuaranteedFlee,
                    Price = 20,
                    Quantity = 2
                }
            };
        }

        public static (EquipmentData weapon, EquipmentData armor, EquipmentData accessory) CreateStartingEquipment(
            ClassType classType, OriginType origin, int level)
        {
            // Scale starter gear neatly if user tests higher levels (1..50), while preserving exact Level 1-2 Noble Warrior rules.
            int rank = Math.Clamp((level - 1) / 10 + 1, 1, 5);
            int tierBonus = (rank - 1) * 18;

            if (origin == OriginType.Noble && classType == ClassType.Warrior)
            {
                return (
                    new EquipmentData
                    {
                        Id = "noble_basic_sword",
                        Name = rank == 1 ? "Espada Básica de Noble" : $"Espada de Rango {rank}",
                        Slot = EquipmentSlot.Weapon,
                        PhysicalAttack = 8 + tierBonus,
                        Weight = 4,
                        RequiredLevel = 1
                    },
                    new EquipmentData
                    {
                        Id = "noble_basic_armor",
                        Name = rank == 1 ? "Armadura Básica de Noble" : $"Armadura de Rango {rank}",
                        Slot = EquipmentSlot.Armor,
                        PhysicalDefense = 8 + tierBonus,
                        MagicDefense = 3 + tierBonus / 2,
                        Weight = 8,
                        RequiredLevel = 1
                    },
                    new EquipmentData
                    {
                        Id = "starter_signet",
                        Name = "Sello de Linaje",
                        Slot = EquipmentSlot.Accessory,
                        PhysicalAttack = 2 + tierBonus / 4,
                        PhysicalDefense = 2 + tierBonus / 4,
                        Weight = 1,
                        RequiredLevel = 1
                    }
                );
            }

            if (classType == ClassType.Warrior)
            {
                return (
                    new EquipmentData
                    {
                        Id = "starter_sword",
                        Name = rank == 1 ? "Hoja de Entrenamiento" : $"Mandoble Rango {rank}",
                        Slot = EquipmentSlot.Weapon,
                        PhysicalAttack = 4 + tierBonus,
                        Weight = 3,
                        RequiredLevel = 1
                    },
                    new EquipmentData
                    {
                        Id = "starter_jerkin",
                        Name = rank == 1 ? "Jubón Reforzado" : $"Cota Rango {rank}",
                        Slot = EquipmentSlot.Armor,
                        PhysicalDefense = 4 + tierBonus,
                        MagicDefense = 2 + tierBonus / 3,
                        Weight = 5,
                        RequiredLevel = 1
                    },
                    new EquipmentData
                    {
                        Id = "starter_charm",
                        Name = "Amuleto Simple",
                        Slot = EquipmentSlot.Accessory,
                        PhysicalAttack = 1 + tierBonus / 4,
                        PhysicalDefense = 1 + tierBonus / 4,
                        Weight = 1,
                        RequiredLevel = 1
                    }
                );
            }

            return (
                new EquipmentData
                {
                    Id = "starter_staff",
                    Name = rank == 1 ? "Báculo de Aprendiz" : $"Báculo Arcano Rango {rank}",
                    Slot = EquipmentSlot.Weapon,
                    MagicAttack = 5 + tierBonus,
                    PhysicalAttack = 2 + tierBonus / 3,
                    Weight = 2,
                    RequiredLevel = 1
                },
                new EquipmentData
                {
                    Id = "starter_robe",
                    Name = rank == 1 ? "Túnica de Academia" : $"Manto Rango {rank}",
                    Slot = EquipmentSlot.Armor,
                    MagicDefense = 5 + tierBonus,
                    PhysicalDefense = 2 + tierBonus / 3,
                    Weight = 3,
                    RequiredLevel = 1
                },
                new EquipmentData
                {
                    Id = "starter_focus",
                    Name = "Talismán Elemental",
                    Slot = EquipmentSlot.Accessory,
                    MagicAttack = 2 + tierBonus / 4,
                    MagicDefense = 2 + tierBonus / 4,
                    Weight = 1,
                    RequiredLevel = 1
                }
            );
        }

        public static List<EnemyData> CreateTestEnemies()
        {
            return new List<EnemyData>
            {
                new EnemyData
                {
                    Id = "enemy_renegade_knight",
                    Name = "Caballero Renegado",
                    Description = "Humanoide de Val-Ignis (camino del Aura). Combate estándar.",
                    Category = EnemyCategory.Humanoid,
                    CombatStyle = ClassType.Warrior,
                    LevelOffset = 0,
                    HpScale = 0.85f,
                    AttackScale = 0.82f,
                    DefenseScale = 0.85f,
                    BasePhysicalResistance = 0.05f,
                    BaseMagicResistance = 0.05f,
                    CoinRewardBase = 20,
                    ExpRewardBase = 55,
                    Actions = new List<SkillData>
                    {
                        new SkillData
                        {
                            Id = "e_knight_slash",
                            Name = "Corte Férreo",
                            Category = SkillCategory.EnemyAction,
                            DamageMultiplier = 1.0f
                        },
                        new SkillData
                        {
                            Id = "e_knight_bleed",
                            Name = "Estocada Sangrante",
                            Category = SkillCategory.EnemyAction,
                            DamageMultiplier = 1.15f,
                            AppliesStatus = StatusEffectType.Bleed,
                            StatusChance = 0.45f,
                            StatusDurationTurns = 3
                        },
                        new SkillData
                        {
                            Id = "e_knight_bash",
                            Name = "Embiste de Escudo",
                            Category = SkillCategory.EnemyAction,
                            DamageMultiplier = 1.05f,
                            AppliesStatus = StatusEffectType.Weakness,
                            StatusChance = 0.35f,
                            StatusDurationTurns = 2
                        }
                    }
                },
                new EnemyData
                {
                    Id = "enemy_savage_worg",
                    Name = "Huargo Salvaje",
                    Description = "Bestia de los bosques (<=5% HP para capturar con Dominio de Bestias).",
                    Category = EnemyCategory.Beast,
                    CombatStyle = ClassType.Warrior,
                    LevelOffset = 0,
                    HpScale = 0.80f,
                    AttackScale = 0.78f,
                    DefenseScale = 0.75f,
                    BasePhysicalResistance = 0.0f,
                    BaseMagicResistance = 0.05f,
                    CoinRewardBase = 18,
                    ExpRewardBase = 60,
                    Actions = new List<SkillData>
                    {
                        new SkillData
                        {
                            Id = "e_worg_claw",
                            Name = "Zarpazo Desgarrador",
                            Category = SkillCategory.EnemyAction,
                            DamageMultiplier = 1.0f,
                            AppliesStatus = StatusEffectType.Bleed,
                            StatusChance = 0.40f,
                            StatusDurationTurns = 3
                        },
                        new SkillData
                        {
                            Id = "e_worg_howl",
                            Name = "Mordida de Tormenta",
                            Category = SkillCategory.EnemyAction,
                            DamageMultiplier = 1.15f,
                            AppliesStatus = StatusEffectType.Paralysis,
                            StatusChance = 0.30f,
                            StatusDurationTurns = 2
                        },
                        new SkillData
                        {
                            Id = "e_worg_pounce",
                            Name = "Embestida Bestial",
                            Category = SkillCategory.EnemyAction,
                            DamageMultiplier = 1.20f,
                            AppliesStatus = StatusEffectType.Stun,
                            StatusChance = 0.20f,
                            StatusDurationTurns = 1
                        }
                    }
                },
                new EnemyData
                {
                    Id = "enemy_exile_pyromancer",
                    Name = "Arcanista Exiliado",
                    Description = "Humanoide Mago rebelde. Lanza hechizos con estados alterados.",
                    Category = EnemyCategory.Humanoid,
                    CombatStyle = ClassType.Mage,
                    LevelOffset = 0,
                    HpScale = 0.90f,
                    AttackScale = 0.78f,
                    DefenseScale = 0.80f,
                    BasePhysicalResistance = 0.0f,
                    BaseMagicResistance = 0.10f,
                    CoinRewardBase = 24,
                    ExpRewardBase = 65,
                    Actions = new List<SkillData>
                    {
                        new SkillData
                        {
                            Id = "e_mage_ember",
                            Name = "Ascua Hostil",
                            Category = SkillCategory.EnemyAction,
                            IsMagical = true,
                            DamageMultiplier = 1.05f,
                            AppliesStatus = StatusEffectType.Burn,
                            StatusChance = 0.45f,
                            StatusDurationTurns = 2
                        },
                        new SkillData
                        {
                            Id = "e_mage_flash",
                            Name = "Destello Cegador",
                            Category = SkillCategory.EnemyAction,
                            IsMagical = true,
                            DamageMultiplier = 1.0f,
                            AppliesStatus = StatusEffectType.Blind,
                            StatusChance = 0.40f,
                            StatusDurationTurns = 2
                        },
                        new SkillData
                        {
                            Id = "e_mage_spark",
                            Name = "Chispa Paralizante",
                            Category = SkillCategory.EnemyAction,
                            IsMagical = true,
                            DamageMultiplier = 1.10f,
                            AppliesStatus = StatusEffectType.Paralysis,
                            StatusChance = 0.35f,
                            StatusDurationTurns = 2
                        }
                    }
                },
                new EnemyData
                {
                    Id = "enemy_boss_hydra",
                    Name = "Hidra Menor (Bestia Jefe)",
                    Description = "Bestia Jefe de nivel equivalente. Capturable con ranura de Jefe.",
                    Category = EnemyCategory.BossBeast,
                    CombatStyle = ClassType.Warrior,
                    LevelOffset = 0,
                    HpScale = 1.25f,
                    AttackScale = 0.92f,
                    DefenseScale = 0.95f,
                    BasePhysicalResistance = 0.08f,
                    BaseMagicResistance = 0.08f,
                    CoinRewardBase = 45,
                    ExpRewardBase = 120,
                    Actions = new List<SkillData>
                    {
                        new SkillData
                        {
                            Id = "e_hydra_bite",
                            Name = "Fauces Abisales",
                            Category = SkillCategory.EnemyAction,
                            DamageMultiplier = 1.15f,
                            AppliesStatus = StatusEffectType.Bleed,
                            StatusChance = 0.45f,
                            StatusDurationTurns = 3
                        },
                        new SkillData
                        {
                            Id = "e_hydra_breath",
                            Name = "Vaho Cáustico",
                            Category = SkillCategory.EnemyAction,
                            IsMagical = true,
                            DamageMultiplier = 1.10f,
                            AppliesStatus = StatusEffectType.Burn,
                            StatusChance = 0.40f,
                            StatusDurationTurns = 2
                        }
                    }
                }
            };
        }
    }
}
