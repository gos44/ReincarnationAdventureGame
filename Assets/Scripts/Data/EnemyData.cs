using System;
using System.Collections.Generic;

namespace Isthyl.Data
{
    /// <summary>
    /// Serializable template describing a prototype test enemy (humanoid or capturable beast).
    /// </summary>
    [Serializable]
    public class EnemyData
    {
        public string Id;
        public string Name;
        public string Description;
        public EnemyCategory Category;
        public ClassType CombatStyle;
        public int LevelOffset;
        public float HpScale = 1f;
        public float AttackScale = 0.85f;
        public float DefenseScale = 0.9f;
        public float BasePhysicalResistance;
        public float BaseMagicResistance;
        public float BaseElementalResistance;
        public int CoinRewardBase = 15;
        public int ExpRewardBase = 40;
        public List<SkillData> Actions = new List<SkillData>();
    }
}
