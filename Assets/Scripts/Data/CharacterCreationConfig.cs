using System;
using System.Collections.Generic;

namespace Isthyl.Data
{
    /// <summary>
    /// Player selections from the character creation screen.
    /// </summary>
    [Serializable]
    public class CharacterCreationConfig
    {
        public string CharacterName = "Reencarnado";
        public string Gender = "Hombre";
        public ClassType Class = ClassType.Warrior;
        public List<ElementType> Affinities = new List<ElementType> { ElementType.Fire };
        public OriginType Origin = OriginType.Noble;
        public ReincarnationAbilityType ReincarnationAbility = ReincarnationAbilityType.TimeControl;
        public BeastLineageType BeastLineage = BeastLineageType.Kitsune;
        public ArsenalPathType ArsenalPath = ArsenalPathType.Offensive;
        public int LevelOverride = 0; // 0 = natural starting level (2 for Noble Warrior, 1 otherwise)
    }
}
