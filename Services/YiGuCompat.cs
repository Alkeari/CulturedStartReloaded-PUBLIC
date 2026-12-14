using System;
using HarmonyLib;

namespace CulturedStartReloaded.Services
{
    /// <summary>
    ///     The seams with YiGu: Three Kingdoms. Its types are named as strings and never referenced,
    ///     so the assembly binds nothing of YiGu and every download keeps one shape; without YiGu each
    ///     lookup finds nothing and this stands down.
    ///
    ///     YiGu's backstory options answer only the game's own narrative menus, which this mod's
    ///     routes never open, so the one seam left is its start-of-campaign teleport.
    /// </summary>
    public static class YiGuCompat
    {
        private const string MapFixPatchType = "YiGu.ThreeKingdoms.Patches.MapFixPatch";

        public static void PatchStartPosition(Harmony harmony, Type patchHost)
        {
#pragma warning disable BHA0003
            var outer = AccessTools.TypeByName(MapFixPatchType);
#pragma warning restore BHA0003
            if (outer == null) return;

            var target = AccessTools.Method(AccessTools.Inner(outer, "GameIntroCampaignBehavior"), "Intro");
            if (target == null)
            {
                CSLogger.Warn("YiGuCompat: YiGu's GameIntroCampaignBehavior.Intro is missing; its spawn point may move this mod's start.");
                return;
            }

            try
            {
                harmony.Patch(target, prefix: new HarmonyMethod(AccessTools.Method(patchHost, "KeepModStart")));
                CSLogger.Info("YiGuCompat: YiGu's spawn point now yields to this mod's start location.");
            }
            catch (Exception ex)
            {
                CSLogger.Error("YiGuCompat: patching YiGu's start position failed.", ex);
            }
        }
    }
}
