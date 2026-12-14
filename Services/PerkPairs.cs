using System.Collections.Generic;

namespace CulturedStartReloaded.Services
{
    /// <summary>
    ///     Pure rules for perks that exclude each other in pairs. With Double Perk Selection on
    ///     (or a module that allows both), both halves of a pair may be taken and Automatic takes
    ///     both; otherwise a pair keeps exactly one half.
    /// </summary>
    public static class PerkPairs
    {
        /// <summary>
        ///     What Automatic grants for one open perk slot: both halves of a pair when both are
        ///     allowed, otherwise the single pick the game model made.
        /// </summary>
        public static IReadOnlyList<T> AutoPicks<T>(bool allowBoth, T perk, T? alternative, T pick)
            where T : class
        {
            if (allowBoth && alternative != null)
                return new[] { perk, alternative };
            return new[] { pick };
        }

        /// <summary>True when an explicit choice must be dropped because its partner is already held.</summary>
        public static bool BlockedByPartner(bool allowBoth, bool hasAlternative, bool partnerHeld) =>
            !allowBoth && hasAlternative && partnerHeld;
    }
}
