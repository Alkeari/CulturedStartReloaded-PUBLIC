using System.Collections.Generic;
using CulturedStartReloaded.CharacterCreation.Flow;
using CulturedStartReloaded.CharacterCreation.Session;
using CulturedStartReloaded.Services;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.CharacterCreationContent;
using TaleWorlds.Core;
using TaleWorlds.Localization;

namespace CulturedStartReloaded.CharacterCreation.Menus
{
    /// <summary>
    ///     Whether Story Mode's younger brother and sister are still children. With the game's Aging
    ///     and Death option off a child never grows up, so a grown sibling is the only one who can
    ///     ever serve in the clan. The figure is the game's own age of majority, never a typed one.
    /// </summary>
    public static class YoungerSiblingsMenu
    {
        private const string MenuId = "cs_younger_siblings_menu";

        public static void AddYoungerSiblingsMenu(CharacterCreationManager manager)
        {
            var menu = new NarrativeMenu(
                MenuId,
                CreationFlow.DeclaredPrevious(MenuId),
                CreationFlow.DeclaredNext(MenuId),
                new TextObject("{=CSR_YoungerSiblings_Title}Your Younger Brother and Sister"),
                new TextObject("{=CSR_YoungerSiblings_Desc}Are your younger brother and sister still children when you start?"),
                CharacterPreviewHelper.CreatePlayerCharacter(),
                GetPlayerCharacterArgs);

            Option(menu, "cs_siblings_both_children", false, false,
                "{=CSR_YoungerSiblings_Children}Both Still Children",
                "{=CSR_YoungerSiblings_Children_Desc}They are still children, young enough to need you.");
            Option(menu, "cs_siblings_brother_grown", true, false,
                "{=CSR_YoungerSiblings_Brother}Your Brother Is Grown",
                "{=CSR_YoungerSiblings_Brother_Desc}Your brother has grown up, and your sister is still a child.");
            Option(menu, "cs_siblings_sister_grown", false, true,
                "{=CSR_YoungerSiblings_Sister}Your Sister Is Grown",
                "{=CSR_YoungerSiblings_Sister_Desc}Your sister has grown up, and your brother is still a child.");
            Option(menu, "cs_siblings_both_grown", true, true,
                "{=CSR_YoungerSiblings_Both}Both Are Grown",
                "{=CSR_YoungerSiblings_Both_Desc}Both of them have grown up.");

            manager.AddNewMenu(menu);
        }

        private static void Option(NarrativeMenu menu, string id, bool brotherGrown, bool sisterGrown,
            string titleKey, string descKey)
        {
            ChoiceEffects.Declare(id, () => ChoiceEffects.Stated(
                Line("{=CSR_Panel_YoungerBrother_Grown}Family: your younger brother is {AGE}, and joins your clan once rescued",
                    "{=CSR_Panel_YoungerBrother_Child}Family: your younger brother is a child", brotherGrown),
                // War Sails holds her back from the family rescue until its own story ends
                Line(Services.NavalDLCService.IsNavalDLCLoaded()
                        ? "{=CSR_Panel_YoungerSister_Grown_WarSails}Family: your younger sister is {AGE}, and joins your clan when the War Sails story ends"
                        : "{=CSR_Panel_YoungerSister_Grown}Family: your younger sister is {AGE}, and joins your clan once rescued",
                    "{=CSR_Panel_YoungerSister_Child}Family: your younger sister is a child", sisterGrown)));

            menu.AddNarrativeMenuOption(new NarrativeMenuOption(
                id,
                new TextObject(titleKey),
                new TextObject(descKey),
                args => { },
                m => true,
                m =>
                {
                    var session = CreationSession.Current;
                    session.YoungerBrotherAge = brotherGrown ? GameCaps.MinAdultAge() : (int?)null;
                    session.YoungerSisterAge = sisterGrown ? GameCaps.MinAdultAge() : (int?)null;
                    MenuText.Remember(MenuId, titleKey);
                },
                m => { }));
        }

        private static string Line(string grownKey, string childKey, bool grown)
        {
            if (!grown) return new TextObject(childKey).ToString();
            var line = new TextObject(grownKey);
            line.SetTextVariable("AGE", GameCaps.MinAdultAge());
            return line.ToString();
        }

        private static List<NarrativeMenuCharacterArgs> GetPlayerCharacterArgs(
            CultureObject? culture, string occupationType, CharacterCreationManager manager)
        {
            return CharacterPreviewHelper.GetPlayerCharacterArgs(culture, occupationType, manager);
        }
    }
}
