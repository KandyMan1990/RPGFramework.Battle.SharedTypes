using System.Collections.Generic;

namespace RPGFramework.Battle.SharedTypes
{
    /// <summary>
    /// What a battle gave, for the victory screens to show and give: points by name, money, and goods of any kind. One with
    /// nothing in it still opens them, to say that nothing was won; none at all opens none.
    /// </summary>
    public sealed class BattleSpoils
    {
        private readonly SpoilsPoints[] m_Points;
        private readonly SpoilsGoods[]  m_Goods;
        private readonly uint           m_Money;

        /// <summary>Points, a member's or the party's; the same name and member at most once.</summary>
        public IReadOnlyList<SpoilsPoints> Points => m_Points;

        /// <summary>Money, the party's.</summary>
        public uint Money => m_Money;

        /// <summary>Goods, each kind at most once, in the order they are shown.</summary>
        public IReadOnlyList<SpoilsGoods> Goods => m_Goods;

        public BattleSpoils(SpoilsPoints[] points, uint money, SpoilsGoods[] goods)
        {
            m_Points = points;
            m_Money  = money;
            m_Goods  = goods;
        }
    }
}
