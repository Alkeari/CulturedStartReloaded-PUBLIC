using System;

namespace CulturedStartReloaded.Helpers
{
    public static class RoleSplit
    {
        // Rounds each share but never lets the shares together pass the total, so the roster gets exactly what was bought.
        public static int[] Counts(int total, int[] percents)
        {
            var counts = new int[percents.Length];
            var left = total;
            for (var i = 0; i < percents.Length; i++)
            {
                counts[i] = Math.Min((int)Math.Round(total * percents[i] / 100.0), left);
                left -= counts[i];
            }

            return counts;
        }
    }
}
