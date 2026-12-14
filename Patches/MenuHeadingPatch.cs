using System;
using System.Reflection;
using CulturedStartReloaded.Services;
using HarmonyLib;
using TaleWorlds.CampaignSystem.CharacterCreationContent;
using TaleWorlds.CampaignSystem.ViewModelCollection.CharacterCreation;
using TaleWorlds.Core;

namespace CulturedStartReloaded.Patches
{
    /// <summary>
    ///     The stage heads every narrative menu with the game's "Choose your {SELECTION}", built for
    ///     its own one-word titles ("Family"). The mod's menus carry whole headings ("Your Path",
    ///     "Select Companions"), which read "Choose your Your Path" under that template, so a menu
    ///     of this mod is headed by its own title alone. Resolved by name, so a game without the
    ///     method or the property is left as it is.
    /// </summary>
    [HarmonyPatch]
    public static class MenuHeadingPatch
    {
        private static readonly PropertyInfo? SelectionText =
            AccessTools.Property(typeof(CharacterCreationNarrativeStageVM), "SelectionText");

        private static MethodBase? TargetMethod() =>
            AccessTools.Method(typeof(CharacterCreationNarrativeStageVM), "RefreshMenu");

        private static bool Prepare() => TargetMethod() != null && SelectionText?.CanWrite == true;

        [HarmonyPostfix]
        public static void Postfix(CharacterCreationNarrativeStageVM __instance)
        {
            try
            {
                var state = GameStateManager.Current?.ActiveState as CharacterCreationState;
                var menu = state?.CharacterCreationManager?.CurrentMenu;
                if (menu?.StringId == null || !menu.StringId.StartsWith("cs_", StringComparison.Ordinal)) return;
                SelectionText!.SetValue(__instance, menu.Title.ToString());
            }
            catch (Exception ex)
            {
                CSLogger.Error("MenuHeadingPatch: heading the mod's menu failed.", ex);
            }
        }
    }
}
