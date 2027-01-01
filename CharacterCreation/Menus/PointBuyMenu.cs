using System.Collections.Generic;
using CulturedStartReloaded.CharacterCreation.Flow;
using CulturedStartReloaded.CharacterCreation.Session;
using CulturedStartReloaded.Helpers;
using CulturedStartReloaded.Services.Application;
using CulturedStartReloaded.Settings;
using MCM.Abstractions.Base.Global;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.CharacterCreationContent;
using TaleWorlds.Localization;

namespace CulturedStartReloaded.CharacterCreation.Menus
{
    /// <summary>
    ///     The Point-Buy Start's one stop: the Start Editor scoped to its Budget tab. The player
    ///     can open it as often as they like, since what they bought stays on the session, and
    ///     continue without opening it, which keeps the scenario's own package.
    /// </summary>
    public static class PointBuyMenu
    {
        public const string MenuId = "cs_pointbuy_menu";

        public static void AddPointBuyMenu(CharacterCreationManager manager)
        {
            var menu = new NarrativeMenu(
                MenuId,
                CreationFlow.DeclaredPrevious(MenuId),
                CreationFlow.DeclaredNext(MenuId),
                new TextObject("{=CSR_PointBuy_MenuTitle}Your Points"),
                new TextObject(
                    "{=CSR_PointBuy_MenuDesc}Your start comes as it is. Spend points on top of it, or take drawbacks to earn more."),
                CharacterPreviewHelper.CreatePlayerCharacter(),
                GetPlayerCharacterArgs
            );

            var description = new TextObject("{=CSR_PointBuy_OpenDesc}{LEFT}");
            menu.AddNarrativeMenuOption(new NarrativeMenuOption(
                "cs_pointbuy_open",
                new TextObject("{=CSR_PointBuy_Open}Spend Your Points"),
                description,
                args => { },
                CulturedStart.MenuText.Live(description, d => d.SetTextVariable("LEFT", Left())),
                m => Editor.StartEditorScreen.Open(
                    Editor.EditorScope.For("{=CSR_PointBuy_Title}Point-Buy Start", Editor.StartEditorVM.BudgetTab,
                        "attributes", "focus", "levels"), false),
                m => { }
            ));

            manager.AddNewMenu(menu);
            PointBuyPanel.Declare();
        }

        private static string Left()
        {
            var session = CreationSession.Current;
            int left = session.PointBuy?.Budget.Left ?? PointBudget.StartingPoints;
            return CulturedStart.MenuText.Count(left,
                "{=CSR_PointBuy_LeftOne}{COUNT} point left to spend.",
                "{=CSR_PointBuy_LeftMany}{COUNT} points left to spend.");
        }

        private static List<NarrativeMenuCharacterArgs> GetPlayerCharacterArgs(
            CultureObject? culture, string occupationType, CharacterCreationManager manager)
        {
            return CharacterPreviewHelper.GetPlayerCharacterArgs(culture, occupationType, manager);
        }
    }
}
