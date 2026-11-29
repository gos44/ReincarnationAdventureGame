using System;

namespace Isthyl.Data
{
    public enum ClassType
    {
        Warrior,
        Mage
    }

    public enum ElementType
    {
        Fire,
        Water,
        Earth,
        Wind,
        Lightning,
        Light,
        Dark
    }

    public enum OriginType
    {
        Noble,
        Merchant,
        Peasant
    }

    public enum ReincarnationAbilityType
    {
        TimeControl,
        BeastDominion,
        BestialDivineBody,
        AbsoluteArsenalMastery
    }

    public enum BeastLineageType
    {
        Kitsune,
        Basilisk,
        Worg
    }

    public enum ArsenalPathType
    {
        Offensive,
        Defensive,
        Versatile
    }

    public enum StatusEffectType
    {
        Burn,
        Bleed,
        Stun,
        Paralysis,
        Blind,
        Weakness
    }

    public enum RankType
    {
        Rank1 = 1,
        Rank2 = 2,
        Rank3 = 3,
        Rank4 = 4,
        Rank5 = 5
    }

    public enum SkillCategory
    {
        BasicAttack,
        WarriorSkill,
        MageSpell,
        ReincarnationActive,
        EnemyAction
    }

    public enum SkillTargetType
    {
        Enemy,
        Self
    }

    public enum ItemEffectType
    {
        RestoreHealth,
        RestoreResource,
        CureStatus,
        GuaranteedFlee
    }

    public enum EquipmentSlot
    {
        Weapon,
        Armor,
        Accessory
    }

    public enum EnemyCategory
    {
        Humanoid,
        Beast,
        BossBeast
    }
}
