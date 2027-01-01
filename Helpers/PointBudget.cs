using System;
using System.Collections.Generic;
using System.Linq;

namespace CulturedStartReloaded.Helpers
{
    /// <summary>What the Point-Buy Start sells, and the drawbacks that pay points back.</summary>
    public enum PointBuyItem { Gold, Troops, GearTier, Companion, Influence, Workshop, Land }

    public enum PointBuyDrawback { BloodFeud, Wanted, WornGear, Debt }

    /// <summary>
    ///     The Point-Buy Start's budget. Pure: no game types, so the tests read it directly.
    ///     Costs are points per step; the size of a step and the caps come from the running game.
    /// </summary>
    public sealed class PointBudget
    {
        public const int StartingPoints = 10;

        public static readonly IReadOnlyDictionary<PointBuyItem, int> Cost = new Dictionary<PointBuyItem, int>
        {
            [PointBuyItem.Gold] = 1,
            [PointBuyItem.Troops] = 1,
            [PointBuyItem.GearTier] = 3,
            [PointBuyItem.Companion] = 2,
            [PointBuyItem.Influence] = 1,
            [PointBuyItem.Workshop] = 3,
            [PointBuyItem.Land] = 8,
        };

        public static readonly IReadOnlyDictionary<PointBuyDrawback, int> Refund = new Dictionary<PointBuyDrawback, int>
        {
            [PointBuyDrawback.BloodFeud] = 3,
            [PointBuyDrawback.Wanted] = 3,
            [PointBuyDrawback.WornGear] = 2,
            [PointBuyDrawback.Debt] = 3,
        };

        private readonly Dictionary<PointBuyItem, int> _steps = new();
        private readonly HashSet<PointBuyDrawback> _drawbacks = new();
        private readonly IReadOnlyDictionary<PointBuyItem, int> _caps;

        /// <param name="caps">Most steps of each item the game allows; an item missing or at 0 is not for sale.</param>
        public PointBudget(IReadOnlyDictionary<PointBuyItem, int> caps) => _caps = caps;

        public int Steps(PointBuyItem item) => _steps.TryGetValue(item, out var n) ? n : 0;
        public bool Has(PointBuyDrawback drawback) => _drawbacks.Contains(drawback);
        public int Cap(PointBuyItem item) => _caps.TryGetValue(item, out var c) ? Math.Max(0, c) : 0;

        public int Spent => _steps.Sum(p => p.Value * Cost[p.Key]);
        public int Earned => _drawbacks.Sum(d => Refund[d]);
        public int Left => StartingPoints + Earned - Spent;

        public bool CanBuy(PointBuyItem item) => Steps(item) < Cap(item) && Left >= Cost[item];
        public bool CanSell(PointBuyItem item) => Steps(item) > 0;

        public bool Buy(PointBuyItem item)
        {
            if (!CanBuy(item)) return false;
            _steps[item] = Steps(item) + 1;
            return true;
        }

        public bool Sell(PointBuyItem item)
        {
            if (!CanSell(item)) return false;
            _steps[item] = Steps(item) - 1;
            return true;
        }

        /// <summary>Sells every step above its cap, for a cap that shrank after the purchase. True when any was sold.</summary>
        public bool TrimToCaps()
        {
            bool sold = false;
            foreach (var item in _steps.Keys.ToList())
            {
                if (_steps[item] <= Cap(item)) continue;
                _steps[item] = Cap(item);
                sold = true;
            }
            return sold;
        }

        /// <summary>Takes a drawback, or gives it up when the points it paid are not spent.</summary>
        public bool Toggle(PointBuyDrawback drawback)
        {
            if (_drawbacks.Contains(drawback))
            {
                if (Left < Refund[drawback]) return false;
                _drawbacks.Remove(drawback);
                return true;
            }
            _drawbacks.Add(drawback);
            return true;
        }

        public void Clear()
        {
            _steps.Clear();
            _drawbacks.Clear();
        }
    }
}
