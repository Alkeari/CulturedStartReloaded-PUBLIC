using CulturedStartReloaded.Services;
using CulturedStartReloaded.Settings;

namespace CulturedStartReloaded.Patches
{
    /// <summary>
    ///     Skips Stats Mod's own new campaign start on every route but Vanilla Start. Applied by hand
    ///     from <see cref="StatsModBridge"/>, since the target exists only with Stats Mod.
    /// </summary>
    public static class StatsModStartPatch
    {
        public static bool KeepOwnStart()
        {
            if (!CSSettings.IsModEnabled || !AdvancedStartBridge.ModOwnsTheStart()) return true;

            CSLogger.Info("StatsModBridge: Stats Mod's own new campaign start skipped for this campaign.");
            return false;
        }
    }
}
