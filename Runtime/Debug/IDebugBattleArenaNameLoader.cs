#if ENABLE_RPG_FRAMEWORK_DEBUG
using System.Collections.Generic;
using System.Threading.Tasks;

namespace RPGFramework.Battle.SharedTypes
{
    /// <summary>Reads the name of every arena the game's battles can be fought in, for the debug room to start a battle in one.</summary>
    public interface IDebugBattleArenaNameLoader
    {
        /// <summary>Every arena's name, read from its bundle, whose hash is what <see cref="BattleArgs.Arena" /> holds.</summary>
        Task<IReadOnlyList<string>> LoadAsync();
    }
}
#endif
