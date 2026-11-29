using System;

namespace Isthyl.Data
{
    /// <summary>
    /// Serializable equipment item (weapon, armor, or accessory) used by CharacterStats and Absolute Arsenal Mastery.
    /// </summary>
    [Serializable]
    public class EquipmentData
    {
        public string Id;
        public string Name;
        public EquipmentSlot Slot;
        public int PhysicalAttack;
        public int MagicAttack;
        public int PhysicalDefense;
        public int MagicDefense;
        public int Weight;
        public int RequiredLevel = 1;
        public int MaxDurability = 100;
        public int CurrentDurability = 100;
        public float CritChanceBonus;
        public int SpeedBonus;

        public bool IsIntact => CurrentDurability > 0;

        public EquipmentData Clone()
        {
            return (EquipmentData)MemberwiseClone();
        }
    }
}
