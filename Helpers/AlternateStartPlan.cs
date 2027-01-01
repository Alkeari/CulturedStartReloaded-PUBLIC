namespace CulturedStartReloaded.Helpers
{
    /// <summary>The pure rules of the Alternate Start bridge, free of engine types.</summary>
    public static class AlternateStartPlan
    {
        public const string OptionPrefix = "cs_alt_";

        /// <summary>The realm to queue: only a start that needs one gets the realm the player picked, "homeland" is none.</summary>
        public static string? RealmToQueue(bool startNeedsRealm, string? pickedRealm) =>
            startNeedsRealm && !string.IsNullOrEmpty(pickedRealm) ? pickedRealm : null;

        public static string StartOptionId(string startId) => OptionPrefix + "start_" + startId;

        public static string RealmOptionId(string realmId) => OptionPrefix + "realm_" + realmId;
    }
}
