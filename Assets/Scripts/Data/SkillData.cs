using System;

namespace Isthyl.Data
{
    /// <summary>
    /// Serializable definition for a combat action, warrior skill, mage spell, or enemy technique.
    /// </summary>
    [Serializable]
    public class SkillData
    {
        public string Id;
        public string Name;
        public string Description;
        public SkillCategory Category;
        public SkillTargetType TargetType = SkillTargetType.Enemy;
        public bool HasElement;
        public ElementType Element;
        public bool IsMagical;
        public bool IsAreaOfEffect;
        public bool IsFastSkill;

        public int ResourceCost;
        public int CooldownTurns;

        // Damage & mitigation bypass
        public float DamageMultiplier = 1f;
        public float IgnoreDefensePercent;
        public float CritChanceBonus;

        // Bonus damage against afflicted target (e.g. Lanza Relámpago vs Paralysis)
        public StatusEffectType BonusDamageIfTargetStatus;
        public float BonusDamagePercentIfTargetStatus;

        // Healing & shielding
        public float HealMaxHpPercent;
        public float LifestealPercent;
        public float ShieldMaxHpPercent;
        public int ShieldDurationTurns;

        // Status effect application (active when StatusChance > 0)
        public StatusEffectType AppliesStatus;
        public float StatusChance;
        public int StatusDurationTurns;

        // Cleansing & buffs/debuffs
        public int CuresNegativeStatusesCount;
        public bool CuresWeakness;
        public float TargetSpeedModifierPercent;
        public int TargetSpeedModifierDuration;
        public float SelfSpeedBoostPercent;
        public int SelfSpeedBoostDuration;
        public float SelfPhysicalDefenseBoostPercent;
        public int SelfPhysicalDefenseBoostDuration;
        public float SelfMagicResistanceBoostPercent;
        public int SelfMagicResistanceBoostDuration;
        public bool GrantsBasicAttackDodge;

        public SkillData Clone()
        {
            return (SkillData)MemberwiseClone();
        }
    }
}
