namespace RPGFramework.Battle.SharedTypes
{
    /// <summary>One kind of goods a battle gave, named as a shop's ware is.</summary>
    public readonly struct SpoilsGoods
    {
        /// <summary>The hash of what they are one of: Core's <c>GoodsSources.Items</c> or <c>Equipment</c>, or a game's own.</summary>
        public ulong Source { get; }

        /// <summary>The hash of their own name.</summary>
        public ulong Goods { get; }

        /// <summary>How many.</summary>
        public int Count { get; }

        public SpoilsGoods(ulong source, ulong goods, int count)
        {
            Source = source;
            Goods  = goods;
            Count  = count;
        }
    }
}
