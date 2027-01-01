using System;
using System.Collections.Generic;
using System.Linq;

namespace CulturedStartReloaded.Helpers
{
    /// <summary>
    ///     Seasons spent on one skill: the highest skill on a sheet rises and every
    ///     other skill drops a little. Free of engine types so it is testable.
    /// </summary>
    public static class SkillHone
    {
        /// <summary>How much the best skill rises for each season, as a share of itself.</summary>
        public const double RisePerSeason = 0.15;

        /// <summary>How much every other skill drops for each season, as a share of itself.</summary>
        public const double DropPerSeason = 0.05;

        public static Dictionary<TKey, int> Apply<TKey>(Dictionary<TKey, int> levels, int seasons, int cap)
            where TKey : notnull
        {
            if (seasons <= 0 || levels.Count == 0) return levels;
            var best = levels.OrderByDescending(p => p.Value).First().Key;
            var result = new Dictionary<TKey, int>(levels.Count);
            foreach (var pair in levels)
            {
                double factor = pair.Key.Equals(best)
                    ? 1 + RisePerSeason * seasons
                    : Math.Max(0, 1 - DropPerSeason * seasons);
                int level = (int)Math.Round(pair.Value * factor);
                // A low skill rounds back to itself, so every skill that drops loses at least a point
                if (!pair.Key.Equals(best) && pair.Value > 0) level = Math.Min(level, pair.Value - 1);
                result[pair.Key] = Math.Max(0, Math.Min(cap, level));
            }

            return result;
        }
    }
}
