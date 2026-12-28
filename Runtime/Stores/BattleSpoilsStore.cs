namespace RPGFramework.Battle.SharedTypes.Stores
{
    /// <summary>
    /// What the last battle gave, until the victory screens take it: written by the battle as it ends, read by the router to
    /// open them. Not saved, as nothing can save between a battle and the module it goes back to.
    /// </summary>
    public interface IBattleSpoilsStore
    {
        /// <summary>Whether there is something for the screens to show, whatever the battle's result.</summary>
        bool HasSpoils { get; }

        /// <summary>Records what the battle gave, or null for no screens.</summary>
        void Set(BattleSpoils spoils);

        /// <summary>What the battle gave, leaving nothing behind, so it is given once; null where there is none.</summary>
        BattleSpoils Take();
    }
}
