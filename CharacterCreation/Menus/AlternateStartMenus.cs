using System;
using System.Collections.Generic;
using System.Linq;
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
    ///     The two menus of the Alternate Start route: its starts, then the realm. They only navigate
    ///     (the pick is applied by Alternate Start itself on the map), so their options take no panel.
    ///     Nothing is added while Alternate Start is not loaded.
    /// </summary>
    public static class AlternateStartMenus
    {
        public const string StartMenuId = "cs_alt_start_menu";
        public const string RealmMenuId = "cs_alt_realm_menu";

        public static void AddMenus(CharacterCreationManager manager)
        {
            try
            {
                if (!AlternateStartBridge.IsLoaded) return;
                var offers = AlternateStartBridge.Offers();
                if (offers.Count == 0)
                {
                    CSLogger.Warn("AlternateStartMenus: Alternate Start offers no starts; its route has nothing to show.");
                    return;
                }

                manager.AddNewMenu(BuildStarts(offers));
                manager.AddNewMenu(BuildRealms());
            }
            catch (Exception ex)
            {
                CSLogger.Error("AlternateStartMenus: adding the Alternate Start menus failed.", ex);
            }
        }

        private static NarrativeMenu BuildStarts(IReadOnlyList<AlternateStartBridge.Offer> offers)
        {
            var menu = new NarrativeMenu(StartMenuId, CreationFlow.DeclaredPrevious(StartMenuId), CreationFlow.DeclaredNext(StartMenuId),
                new TextObject("{=CSR_Alt_Title}Alternate Start"),
                new TextObject("{=CSR_Alt_Desc}Choose how your life stands on the day the campaign begins."),
                CharacterPreviewHelper.CreatePlayerCharacter(), GetPlayerCharacterArgs);

            foreach (var offer in offers)
            {
                var captured = offer;
                menu.AddNarrativeMenuOption(new NarrativeMenuOption(
                    AlternateStartPlan.StartOptionId(captured.Id),
                    new TextObject("{=!}" + captured.Title),
                    new TextObject("{=!}" + captured.Description),
                    args => { },
                    m => true,
                    m =>
                    {
                        var session = CreationSession.Current;
                        session.AlternateStartId = captured.Id;
                        session.AlternateStartNeedsRealm = captured.NeedsRealm;
                        session.AlternateRealmId = null;
                    },
                    m => { }));
            }
            return menu;
        }

        private static NarrativeMenu BuildRealms()
        {
            var menu = new NarrativeMenu(RealmMenuId, CreationFlow.DeclaredPrevious(RealmMenuId), CreationFlow.DeclaredNext(RealmMenuId),
                new TextObject("{=CSR_AltRealm_Title}Where Your Story Begins"),
                new TextObject("{=CSR_AltRealm_Desc}Choose a realm. You start in its lands, and for starts that serve, hold land in or seize a crown, this is that crown."),
                CharacterPreviewHelper.CreatePlayerCharacter(), GetPlayerCharacterArgs);

            menu.AddNarrativeMenuOption(new NarrativeMenuOption(
                AlternateStartPlan.RealmOptionId("home"),
                new TextObject("{=CSR_AltRealm_Home}Your Homeland"),
                new TextObject("{=CSR_AltRealm_Home_Desc}Begin among your own people, where the game normally starts you. Starts that need a realm pick the one that shares your culture."),
                args => { },
                m => CreationSession.Current?.AlternateStartNeedsRealm != true,
                m => CreationSession.Current.AlternateRealmId = null,
                m => CreationSession.Current.AlternateRealmId = null));

            foreach (var kingdom in Kingdom.All
                         .Where(k => !k.IsEliminated && !k.IsMinorFaction && k.Settlements.Any(s => s.IsFortification))
                         .OrderBy(k => k.Name.ToString()))
            {
                var captured = kingdom;
                menu.AddNarrativeMenuOption(new NarrativeMenuOption(
                    AlternateStartPlan.RealmOptionId(captured.StringId),
                    captured.Name,
                    new TextObject("{=!}" + captured.Name),
                    args => { },
                    m => CreationSession.Current?.AlternateStartId is { } id && AlternateStartBridge.RealmSuits(captured, id),
                    m => CreationSession.Current.AlternateRealmId = captured.StringId,
                    m => CreationSession.Current.AlternateRealmId = captured.StringId));
            }
            return menu;
        }

        private static List<NarrativeMenuCharacterArgs> GetPlayerCharacterArgs(
            CultureObject? culture, string occupationType, CharacterCreationManager manager) =>
            CharacterPreviewHelper.GetPlayerCharacterArgs(culture, occupationType, manager);
    }
}
