using System;
using HarmonyLib;

namespace CulturedStartReloaded.Services
{
    /// <summary>
    ///     The seam with Stats Mod. Its own start (CampaignStart.Give, run on the first tick of a new
    ///     campaign when StatsSettings.NewStart is on) moves the player to a realm, hands out towns,
    ///     troops, gold and companions, and would sit on top of our start. Matching it to ours is not
    ///     possible (it has no place for our scenarios), so the call is skipped for a start made here.
    ///     Its settings are never touched, so they hold for the next campaign.
    /// </summary>
    public static class StatsModBridge
    {
        public static void PatchStart(Harmony harmony, Type patchHost)
        {
#pragma warning disable BHA0003
            if (AccessTools.TypeByName("StatsMod.Settings.StatsSettings") == null) return;
            var start = AccessTools.TypeByName("StatsMod.Start.CampaignStart");
#pragma warning restore BHA0003
            try
            {
                var give = start == null ? null : AccessTools.Method(start, "Give");
                if (give == null)
                {
                    CSLogger.Warn("StatsModBridge: Stats Mod is loaded but its CampaignStart.Give is missing; its own start may still run.");
                    return;
                }

                harmony.Patch(give, prefix: new HarmonyMethod(AccessTools.Method(patchHost, "KeepOwnStart")));
                CSLogger.Info("StatsModBridge: Stats Mod's own new campaign start is guarded.");
            }
            catch (Exception ex)
            {
                CSLogger.Error("StatsModBridge: patching Stats Mod's start failed; its own start may still run.", ex);
            }
        }
    }
}
