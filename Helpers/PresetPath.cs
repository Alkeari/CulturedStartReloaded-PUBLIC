using System;

namespace CulturedStartReloaded.Helpers
{
    /// <summary>
    ///     the shared settings and log layout: MCM keeps presets in ModSettings\Presets\&lt;Id&gt;\; ours go in
    ///     ModSettings\Cultured Start Reloaded\MCM Presets\. Not "Presets": the Start Editor's own
    ///     saved setups live in that folder and would list MCM's files.
    /// </summary>
    public static class PresetPath
    {
        public const string SettingsId = "CulturedStartReloaded";
        public const string ModName = "Cultured Start Reloaded";
        public const string NewFolder = "MCM Presets";
        private const string From = @"ModSettings\Presets\" + SettingsId + @"\";
        private const string To = @"ModSettings\" + ModName + @"\" + NewFolder + @"\";

        /// <summary>The redirected folder, or null when the path is not our preset folder.</summary>
        public static string? Rewrite(string? path)
        {
            if (path == null || !path.EndsWith(From, StringComparison.OrdinalIgnoreCase)) return null;
            return path.Substring(0, path.Length - From.Length) + To;
        }
    }
}
