using System.Collections.Generic;

namespace KTs.KT_Patterns.Scripts
{
    public struct GameContext
    {
        public IReadOnlyList<UnitModel> units;
    }
    
    public interface IUnitStrategy
    {
        public GameContext Context { get; set; }
        public void Tick(UnitModel unit);
    }
}