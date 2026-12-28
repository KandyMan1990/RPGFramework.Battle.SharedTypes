#if UNITY_EDITOR
using System.Collections.Generic;

namespace RPGFramework.Battle.SharedTypes
{
    /// <summary>What the project's enemies can give, for another module's editor to offer and check.</summary>
    public interface IBattleSpoilsNames
    {
        /// <summary>Every kind of points' name, from every enemy database in the project.</summary>
        IReadOnlyList<string> Points { get; }

        /// <summary>Whether any enemy gives anything, so that the victory screens can open.</summary>
        bool AnyGiven { get; }
    }
}
#endif
