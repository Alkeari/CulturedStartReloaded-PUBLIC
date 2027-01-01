using CulturedStartReloaded.Models;

namespace CulturedStartReloaded.Services
{
    /// <summary>
    ///     Whether the game's Advanced Starting Options decided a start, and which route it named,
    ///     free of engine types so the cases can be measured without a running game.
    ///
    ///     A total conversion that starts its campaign its own way (Realm of Thrones 8.2 on v1.5.x)
    ///     has no such screen for the player, so the mod's own first menu, with Cultured Start,
    ///     Point-Buy Start, Cultured Start Revamped and the Start Editor beside Vanilla, must be what asks. The game
    ///     still HAS the screen's types there, and a note that its factory ran may be left over from
    ///     an earlier visit to a Sandbox screen, so neither alone proves the player was asked.
    /// </summary>
    public static class StartScreenDecision
    {
        /// <summary>
        ///     True only when the screen was built for this start, the game has it, the start is not
        ///     Story Mode, and no total conversion is running (a conversion's start never shows it).
        /// </summary>
        public static bool Asked(bool screenBuilt, bool gameHasScreen, bool storyMode, bool conversionActive) =>
            screenBuilt && gameHasScreen && !storyMode && !conversionActive;

        /// <summary>
        ///     The route named, or null when the mod's first menu must ask. A chosen mod entry always
        ///     names its route, since only the screen can have written one; any other chosen type is a
        ///     vanilla start; no chosen type is vanilla only when the screen really asked.
        /// </summary>
        public static SetupMode? Route(bool asked, string? chosen, string culturedId, string revampedId,
            string experimentalId, string editorId, string storyId, string? alternateId = null)
        {
            if (chosen == null) return asked ? SetupMode.Vanilla : null;
            if (chosen == culturedId) return SetupMode.LifePath;
            if (chosen == revampedId) return SetupMode.Narrative;
            if (chosen == experimentalId) return SetupMode.Revamped;
            if (chosen == editorId) return SetupMode.Custom;
            if (chosen == storyId) return SetupMode.Story;
            if (alternateId != null && chosen == alternateId) return SetupMode.AlternateStart;
            return SetupMode.Vanilla;
        }
    }
}
