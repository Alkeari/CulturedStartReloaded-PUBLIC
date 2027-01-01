using System.Collections.Generic;
using System.Linq;

namespace CulturedStartReloaded.Helpers
{
    /// <summary>Which mercenary clans a new crown can afford: cheapest first, at most three, and never more than half its gold.</summary>
    public static class MercenaryHire
    {
        public const int MaxClans = 3;

        public static List<T> Pick<T>(IEnumerable<(T Clan, int Wage)> offers, int gold)
        {
            int budget = gold / 2;
            var hired = new List<T>();
            foreach (var (clan, wage) in offers.Where(o => o.Wage > 0).OrderBy(o => o.Wage))
            {
                if (hired.Count == MaxClans || wage > budget) break;
                budget -= wage;
                hired.Add(clan);
            }
            return hired;
        }
    }
}
