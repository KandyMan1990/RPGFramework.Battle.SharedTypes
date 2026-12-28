namespace RPGFramework.Battle.SharedTypes
{
    /// <summary>Points of one kind a battle gave, to a member or to the party as a whole.</summary>
    public readonly struct SpoilsPoints
    {
        /// <summary>
        /// The name of the points Core turns into levels, which <see cref="BattleFlags.DISABLE_EXPERIENCE" /> takes away; every
        /// other name is the game's own.
        /// </summary>
        public const string EXPERIENCE = "Experience";

        /// <summary>The <see cref="Record" /> of points that are the party's, no one member's.</summary>
        public const int PARTY = -1;

        /// <summary>The hash of the points' name: <see cref="EXPERIENCE" />, or a game's own.</summary>
        public ulong Points { get; }

        /// <summary>The roster record of the member they are for, or <see cref="PARTY" />.</summary>
        public int Record { get; }

        /// <summary>How many, this member's own: a share, a half or a bonus is worked out by the battle.</summary>
        public uint Amount { get; }

        public SpoilsPoints(ulong points, int record, uint amount)
        {
            Points = points;
            Record = record;
            Amount = amount;
        }
    }
}
