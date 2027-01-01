using CulturedStartReloaded.CharacterCreation.Session;
using CulturedStartReloaded.Models;

namespace CulturedStartReloaded.Services
{
    /// <summary>
    ///     Reads the game's own Advanced Starting Options, which exist from v1.5.0 and
    ///     only in Sandbox. Everything here answers null or false on older games and in
    ///     Campaign mode, where the options carry nothing.
    /// </summary>
    public static class AdvancedStartBridge
    {
        /// <summary>
        ///     The Player Start entries this mod adds to the game's own list, one per
        ///     route it owns. Vanilla is not among them: it is what the screen already
        ///     offers, and a player who names none of these is taken to have chosen it.
        /// </summary>
        public const string CulturedStartId = "csr_cultured";

        /// <summary>
        ///     The Point-Buy Start. It keeps Cultured Start Revamped's old id, which saves and
        ///     presets hold, so the name no longer matches the route.
        /// </summary>
        public const string RevampedStartId = "csr_revamped";

        /// <summary>Cultured Start Revamped (Experimental): the thirteen scenes, under a new id.</summary>
        public const string ExperimentalStartId = "csr_revamped_experimental";

        public const string StartEditorId = "csr_editor";

        /// <summary>Story Start.</summary>
        public const string StoryStartId = "csr_story";

        /// <summary>Every entry this mod adds, in the order the screen lists them.</summary>
        public static string[] EntryIds => AlternateStartBridge.IsOffered
            ? new[] { CulturedStartId, RevampedStartId, ExperimentalStartId, StoryStartId, AlternateStartId, StartEditorId }
            : new[] { CulturedStartId, RevampedStartId, ExperimentalStartId, StoryStartId, StartEditorId };

        /// <summary>Alternate Start's starts, offered only while that mod has one to offer.</summary>
        public const string AlternateStartId = "csr_alternate_start";

        /// <summary>
        ///     The start type the player chose on the game's Advanced Starting Options
        ///     screen, or null when there is none: game v1.4.8 and older, Campaign mode,
        ///     or a Sandbox game started without opening the screen.
        /// </summary>
        public static string? ChosenStartType() => GameCompat.AdvancedStartType();

        /// <summary>
        ///     The route the game's own screen already decided, or null when there was
        ///     no such screen: game v1.4.8 and older, Campaign mode, or a total conversion
        ///     that starts without it, where the player picks a route on this mod's first
        ///     menu as usual.
        ///
        ///     Anything the screen offers that is not one of this mod's two entries is a
        ///     vanilla start, so the mod stays out of the way entirely.
        /// </summary>
        public static SetupMode? RouteFromAdvancedStart() =>
            StartScreenDecision.Route(ScreenAsked(), ChosenStartType(),
                CulturedStartId, RevampedStartId, ExperimentalStartId, StartEditorId, StoryStartId, AlternateStartId);

        /// <summary>
        ///     Set when the game built its starting-options screen for the start about to begin,
        ///     and read once by the creation session that start opens.
        /// </summary>
        private static bool _screenBuilt;

        /// <summary>Called when the game builds its starting-options screen.</summary>
        public static void NoteScreenBuilt() => _screenBuilt = true;

        /// <summary>
        ///     Whether the game put its own starting-options screen to this player. It arrived in
        ///     v1.5.0 and renders for Sandbox alone, and a total conversion that starts its campaign
        ///     its own way (Realm of Thrones 8.2 on v1.5.3) never shows it although the game has it,
        ///     so having the screen is not enough: it must have been built for this start. The note is
        ///     cleared on every read, so one screen decides at most one start.
        /// </summary>
        private static bool ScreenAsked()
        {
            var built = _screenBuilt;
            _screenBuilt = false;
            return StartScreenDecision.Asked(built, GameCompat.HasAdvancedStartOptions,
                Helpers.CSGameModeService.IsStoryMode(), TotalConversionService.IsActive);
        }

        /// <summary>
        ///     True when this mod, not the game's own starting-options behavior, grants
        ///     the start. The Vanilla route is exactly the promise that it does not, so
        ///     the game keeps whatever its own screen was told to do.
        /// </summary>
        public static bool ModOwnsTheStart() => CreationSession.Current.Mode != SetupMode.Vanilla;
    }
}
