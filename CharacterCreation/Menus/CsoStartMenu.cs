using System.Collections.Generic;
using CulturedStartReloaded.CharacterCreation.Flow;
using CulturedStartReloaded.CharacterCreation.Session;
using CulturedStartReloaded.Helpers;
using CulturedStartReloaded.Services;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.CharacterCreationContent;
using TaleWorlds.Core;
using TaleWorlds.Localization;

namespace CulturedStartReloaded.CharacterCreation.Menus
{
    /// <summary>The starts of Custom Startup Options, asked only where that mod is loaded. The first answer leaves its own settings alone.</summary>
    public static class CsoStartMenu
    {
        public const string MenuId = "cs_cso_menu";

        public static void AddMenu(CharacterCreationManager manager)
        {
            if (!CustomStartupOptionsBridge.IsLoaded) return;

            var menu = new NarrativeMenu(
                MenuId,
                CreationFlow.DeclaredPrevious(MenuId),
                CreationFlow.DeclaredNext(MenuId),
                new TextObject("{=CSR_Cso_Title}Custom Startup Options"),
                new TextObject("{=CSR_Cso_Desc}Which of its starts do you take?"),
                CharacterPreviewHelper.CreatePlayerCharacter(),
                CharacterPreviewHelper.GetPlayerCharacterArgs);

            Add(menu, "cs_cso_own", null,
                new TextObject("{=CSR_Cso_Own}Its own settings"),
                new TextObject("{=CSR_Cso_OwnDesc}Leave Custom Startup Options as its settings in the mod menu have it."),
                null);
            Add(menu, "cs_cso_gladiator", CsoStart.Gladiator,
                new TextObject("{=CSR_Cso_Gladiator}Gladiator"),
                new TextObject("{=CSR_Cso_GladiatorDesc}Begin as an arena champion. Custom Startup Options gives the victories, gold and prizes its Gladiator settings name."),
                new TextObject("{=CSR_Panel_CsoGladiator}Custom Startup Options: Gladiator start on, Caravan King start off").ToString());
            Add(menu, "cs_cso_caravan", CsoStart.CaravanKing,
                new TextObject("{=CSR_Cso_Caravan}Caravan King"),
                new TextObject("{=CSR_Cso_CaravanDesc}Begin as a caravan king. Custom Startup Options gives the troops, mounts, gear and goods its Caravan King settings name."),
                new TextObject("{=CSR_Panel_CsoCaravan}Custom Startup Options: Caravan King start on, Gladiator start off").ToString());

            manager.AddNewMenu(menu);
        }

        private static void Add(NarrativeMenu menu, string optionId, string? pick, TextObject name, TextObject desc, string? effect)
        {
            if (effect != null) ChoiceEffects.Declare(optionId, () => ChoiceEffects.Stated(effect));
            menu.AddNarrativeMenuOption(new NarrativeMenuOption(
                optionId, name, desc,
                args => { },
                m => true,
                m =>
                {
                    CreationSession.Current.CsoStart = pick;
                    CustomStartupOptionsBridge.Choose(pick);
                    MenuText.Remember(MenuId, "{=!}" + name);
                },
                m => { }));
        }
    }
}
