namespace CulturedStartReloaded.Helpers
{
    /// <summary>Which of Custom Startup Options' two starts a pick switches on; null leaves its own settings alone.</summary>
    public static class CsoStart
    {
        public const string Gladiator = "gladiator";
        public const string CaravanKing = "caravan_king";

        public static (bool Gladiator, bool CaravanKing)? Flags(string? pick) => pick switch
        {
            Gladiator => (true, false),
            CaravanKing => (false, true),
            _ => null
        };
    }
}
