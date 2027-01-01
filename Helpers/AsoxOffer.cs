namespace CulturedStartReloaded.Helpers
{
    /// <summary>The one boost a player takes from Advanced Starting Options Expanded's list.</summary>
    public enum AsoxBundle
    {
        None,
        Household,
        Trained,
        Purse,
        Standing,
        Muster
    }

    /// <summary>
    ///     What a bundle asks Advanced Starting Options Expanded to do. A null total is left alone.
    ///     That mod sets FINAL totals, so every total is raised to the bundle's figure and never
    ///     lowered: a start that already gave more keeps what it gave.
    /// </summary>
    public sealed record AsoxPlan(int Children, int SkillLevel, int? Gold, int? ClanTier, int? Influence, int? Troops)
    {
        public bool IsEmpty => Children <= 0 && SkillLevel <= 0 && Gold == null && ClanTier == null
                               && Influence == null && Troops == null;
    }

    public static class AsoxOffer
    {
        public const int Children = 5;
        public const int SkillLevel = 50;
        public const int Gold = 25000;
        public const int ClanTier = 3;
        public const int Influence = 300;
        public const int Troops = 100;

        /// <summary>The plan for a bundle against what the start has already given.</summary>
        public static AsoxPlan For(AsoxBundle bundle, int gold, int clanTier, int influence, int ordinaryTroops) =>
            bundle switch
            {
                AsoxBundle.Household => new AsoxPlan(Children, 0, null, null, null, null),
                AsoxBundle.Trained => new AsoxPlan(0, SkillLevel, null, null, null, null),
                AsoxBundle.Purse => new AsoxPlan(0, 0, Raise(gold, Gold), null, null, null),
                AsoxBundle.Standing => new AsoxPlan(0, 0, null, Raise(clanTier, ClanTier), Raise(influence, Influence), null),
                AsoxBundle.Muster => new AsoxPlan(0, 0, null, null, null, Raise(ordinaryTroops, Troops)),
                _ => new AsoxPlan(0, 0, null, null, null, null)
            };

        private static int? Raise(int current, int target) => current >= target ? null : target;
    }
}
