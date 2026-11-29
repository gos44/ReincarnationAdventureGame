using System;

namespace Isthyl.Data
{
    /// <summary>
    /// Serializable backpack consumable item definition and stack state.
    /// </summary>
    [Serializable]
    public class ItemData
    {
        public string Id;
        public string Name;
        public string Description;
        public ItemEffectType EffectType;
        public float RestorePercent;
        public int MinFlatRestore;
        public int Price;
        public int Quantity;
        public bool CuresBleed;
        public bool CuresPurifiableStatuses;

        public ItemData Clone()
        {
            return (ItemData)MemberwiseClone();
        }
    }
}
