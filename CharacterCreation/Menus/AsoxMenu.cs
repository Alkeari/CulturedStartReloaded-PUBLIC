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
    /// <summary>
    ///     One extra boost from Advanced Starting Options Expanded, shown only where that mod is
    ///     loaded and the game's start options exist. Every total is raised to the figure and
    ///     never lowered, and the panel says so.
    /// </summary>
    public static class AsoxMenu
    {
        public const string MenuId = "cs_asox_menu";

        public const string NoneId = "cs_asox_none";

        public static void AddAsoxMenu(CharacterCreationManager manager)
        {
            var menu = new NarrativeMenu(
                MenuId,
                CreationFlow.DeclaredPrevious(MenuId),
                CreationFlow.DeclaredNext(MenuId),
                new TextObject("{=CSR_Asox_Title}Advanced Starting Options Expanded"),
                new TextObject("{=CSR_Asox_Desc}Take one extra boost from Advanced Starting Options Expanded when you start."),
                CharacterPreviewHelper.CreatePlayerCharacter(),
                (culture, occupation, m) => CharacterPreviewHelper.GetPlayerCharacterArgs(culture, occupation, m));

            Add(menu, NoneId, AsoxBundle.None,
                "{=CSR_Asox_None}Nothing Extra",
                "{=CSR_Asox_None_Desc}Start as your route made you.", null);
            Add(menu, "cs_asox_household", AsoxBundle.Household,
                "{=CSR_Asox_Household}A Grown Household",
                "{=CSR_Asox_Household_Desc}Grown sons and daughters already stand beside you.",
                () => MenuText.Count(AsoxOffer.Children,
                    "{=CSR_Panel_Asox_Child}Family: {COUNT} adult child joins your clan",
                    "{=CSR_Panel_Asox_Children}Family: {COUNT} adult children join your clan"));
            Add(menu, "cs_asox_trained", AsoxBundle.Trained,
                "{=CSR_Asox_Trained}A Trained Hand",
                "{=CSR_Asox_Trained_Desc}You come to the road already practiced at everything.",
                () => Number("{=CSR_Panel_Asox_Skills}Skill: every skill below level {NUMBER} rises to it", AsoxOffer.SkillLevel));
            Add(menu, "cs_asox_purse", AsoxBundle.Purse,
                "{=CSR_Asox_Purse}A Full Purse",
                "{=CSR_Asox_Purse_Desc}More coin than most start with.",
                () => Number("{=CSR_Panel_Asox_Gold}Coin: raised to {NUMBER} gold, or left as it is if your start gives more", AsoxOffer.Gold));
            Add(menu, "cs_asox_standing", AsoxBundle.Standing,
                "{=CSR_Asox_Standing}A Name That Counts",
                "{=CSR_Asox_Standing_Desc}Your clan is known, and its word carries.",
                () => ChoiceEffects.Stated(
                    Number("{=CSR_Panel_Asox_Tier}Clan: raised to tier {NUMBER}, or left as it is if your start gives more", AsoxOffer.ClanTier),
                    Number("{=CSR_Panel_Asox_Influence}Influence: raised to {NUMBER}, or left as it is if your start gives more", AsoxOffer.Influence)));
            Add(menu, "cs_asox_muster", AsoxBundle.Muster,
                "{=CSR_Asox_Muster}A Mustered Band",
                "{=CSR_Asox_Muster_Desc}Soldiers wait at your back.",
                () => Number("{=CSR_Panel_Asox_Troops}Troops: your ordinary soldiers become {NUMBER}, or stay as they are if your start gives more; heroes stay", AsoxOffer.Troops));

            manager.AddNewMenu(menu);
        }

        private static string Number(string key, int value)
        {
            var text = new TextObject(key);
            text.SetTextVariable("NUMBER", value);
            return text.ToString();
        }

        private static void Add(NarrativeMenu menu, string id, AsoxBundle bundle, string titleKey, string descKey,
            System.Func<string>? effect)
        {
            if (effect != null) ChoiceEffects.Declare(id, effect);

            menu.AddNarrativeMenuOption(new NarrativeMenuOption(
                id,
                new TextObject(titleKey),
                new TextObject(descKey),
                args => { },
                m => true,
                m =>
                {
                    CreationSession.Current.AsoxPick = bundle;
                    MenuText.Remember(MenuId, titleKey);
                },
                m => { }));
        }
    }
}
