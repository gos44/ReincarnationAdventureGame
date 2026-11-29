using System;

namespace Isthyl.Data
{
    /// <summary>
    /// Active status effect attached to a combatant with remaining duration in turns.
    /// </summary>
    [Serializable]
    public class StatusEffectInstance
    {
        public StatusEffectType Type;
        public int RemainingTurns;
        public string SourceName;

        public StatusEffectInstance(StatusEffectType type, int durationTurns, string sourceName = "")
        {
            Type = type;
            RemainingTurns = Math.Max(1, durationTurns);
            SourceName = sourceName;
        }

        public static int GetDefaultDuration(StatusEffectType type)
        {
            switch (type)
            {
                case StatusEffectType.Burn: return 2;
                case StatusEffectType.Bleed: return 3;
                case StatusEffectType.Stun: return 1;
                case StatusEffectType.Paralysis: return 2;
                case StatusEffectType.Blind: return 2;
                case StatusEffectType.Weakness: return 2;
                default: return 1;
            }
        }

        public static string GetDisplayName(StatusEffectType type)
        {
            switch (type)
            {
                case StatusEffectType.Burn: return "Quemadura";
                case StatusEffectType.Bleed: return "Sangrado";
                case StatusEffectType.Stun: return "Aturdimiento";
                case StatusEffectType.Paralysis: return "Parálisis";
                case StatusEffectType.Blind: return "Ceguera";
                case StatusEffectType.Weakness: return "Debilidad";
                default: return type.ToString();
            }
        }

        public static bool IsPurifiableByPurifyPotion(StatusEffectType type)
        {
            switch (type)
            {
                case StatusEffectType.Burn:
                case StatusEffectType.Bleed:
                case StatusEffectType.Paralysis:
                case StatusEffectType.Blind:
                case StatusEffectType.Weakness:
                    return true;
                case StatusEffectType.Stun:
                default:
                    return false;
            }
        }
    }
}
