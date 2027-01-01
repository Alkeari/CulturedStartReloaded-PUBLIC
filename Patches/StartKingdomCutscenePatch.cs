using System;
using CulturedStartReloaded.Services;
using CulturedStartReloaded.Services.Application;
using HarmonyLib;
using TaleWorlds.CampaignSystem.SceneInformationPopupTypes;
using TaleWorlds.Core;

namespace CulturedStartReloaded.Patches
{
    /// <summary>
    ///     A start that founds a realm (Monarch, and the Start Editor set to Monarch) raises the
    ///     game's kingdom-created cutscene while the start is still being applied, before the
    ///     campaign map has opened. The game crashed loading that scene right after the first
    ///     save on two Monarch starts in a row. The realm is part of the start, not something
    ///     founded in play, so the cutscene is skipped for it; a realm founded later shows it.
    /// </summary>
    [HarmonyPatch(typeof(MBInformationManager), nameof(MBInformationManager.ShowSceneNotification))]
    public static class StartKingdomCutscenePatch
    {
        [HarmonyPrefix]
        public static bool Prefix(SceneNotificationData data)
        {
            try
            {
                if (!StartOrchestrator.Applying || !(data is KingdomCreatedSceneNotificationItem)) return true;
                CSLogger.Info("StartKingdomCutscene: the realm founded by the start shows no cutscene.");
                return false;
            }
            catch (Exception ex)
            {
                CSLogger.Error("StartKingdomCutscene: the check failed; the cutscene is left to the game.", ex);
                return true;
            }
        }
    }
}
