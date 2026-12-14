using System;
using System.Collections.Generic;
using CulturedStartReloaded.CharacterCreation.Flow;
using CulturedStartReloaded.CharacterCreation.Session;
using CulturedStartReloaded.Models;
using CulturedStartReloaded.Services;
using TaleWorlds.Localization;

namespace CulturedStartReloaded.CharacterCreation.Menus
{
    /// <summary>
    ///     What the Point-Buy Start's effect panel says beside the menus it shares with
    ///     Cultured Start. That route carries no panel and its menu files stay as they were
    ///     published, so the lines are declared here rather than beside the options.
    /// </summary>
    public static class PointBuyPanel
    {
        private static readonly (string Id, StartType Station)[] Stations =
        {
            ("cs_start_commoner", StartType.Commoner),
            ("cs_start_monarch", StartType.Monarch),
            ("cs_start_landed_vassal", StartType.LandedVassal),
            ("cs_start_landless_vassal", StartType.LandlessVassal),
            ("cs_start_mercenary", StartType.Mercenary),
            ("cs_start_outlaw", StartType.Outlaw),
            ("cs_start_caravan", StartType.CaravanMaster),
            ("cs_start_rebel", StartType.RebelClan)
        };

        public static void Declare()
        {
            foreach (var (id, station) in Stations)
                ChoiceEffects.Declare(id, () => Effect(station));

            ChoiceEffects.Declare("cs_settlement_auto", ContextualMenus.StewardsEffect);
            // One option id, two routes: Cultured Start Revamped places the player by the life told
            ChoiceEffects.Declare("cs_location_auto", () => CreationSession.Current?.Mode == SetupMode.Revamped
                ? new TextObject(
                    "{=CSR_Panel_Location_Auto_Life}Begins: the kind of place your life left you in, which is a village of your own people where it was lived out of doors, and a town of your own people where the life says nothing").ToString()
                : new TextObject("{=CSR_Panel_Location_Auto}Begins: a random town of your own culture").ToString());
        }

        /// <summary>
        ///     What one station begins as and what it will ask for, for the effect panel.
        /// </summary>
        private static string Effect(StartType station)
        {
            var type = new TextObject("{=CSR_Panel_Standing_Station}Type: {STATION}");
            type.SetTextVariable("STATION", ChoiceEffects.StationText(station));

            var age = new TextObject("{=CSR_Panel_Standing_Age}Age: {AGE} years when the campaign opens");
            age.SetTextVariable("AGE", CreationSession.Current.EffectiveAge);

            return ChoiceEffects.Stated(type.ToString(), age.ToString(), Opens(station));
        }

        /// <summary>
        ///     The menus this beginning opens, asked of the flow table rather than restated:
        ///     the station is put on the session for the length of the question and put back,
        ///     so the answer is the one the route will really give, the player's own
        ///     switched-off menus included.
        /// </summary>
        private static string? Opens(StartType station)
        {
            var session = CreationSession.Current;
            var was = session.SelectedStartType;
            var asked = new List<string>();

            try
            {
                session.SelectedStartType = station;
                foreach (var (id, label) in Asks)
                    if (CreationFlow.Includes(session, id))
                        asked.Add(new TextObject(label).ToString());
            }
            catch (Exception ex)
            {
                CSLogger.Warn($"PointBuyPanel: reading what {station} asks for failed: {ex.Message}");
                return null;
            }
            finally
            {
                session.SelectedStartType = was;
            }

            if (asked.Count == 0)
                return new TextObject(
                    "{=CSR_Panel_Standing_AsksNothing}Asks: nothing the other beginnings are not asked").ToString();

            // No station is asked more than two of the three: a holding and a road are never both put
            var listed = asked[0];
            if (asked.Count > 1)
                listed = new TextObject("{=CSR_Panel_Standing_ListTwo}{FIRST} and {LAST}")
                    .SetTextVariable("FIRST", asked[0]).SetTextVariable("LAST", asked[1]).ToString();

            var opens = new TextObject("{=CSR_Panel_Standing_Opens}Asks: {CHAPTERS}");
            opens.SetTextVariable("CHAPTERS", listed);
            return opens.ToString();
        }

        /// <summary>The Point-Buy Start's menus that one beginning is asked and another is not.</summary>
        private static readonly (string Id, string LabelKey)[] Asks =
        {
            // Whose banner, rather than whose service: this one menu serves the
            // vassal who swears to a realm and the outlaw the same realm is hunting
            ("cs_kingdom_select", "{=CSR_Panel_Chapter_Realm}the realm your story hangs from"),
            ("cs_settlement_select", "{=CSR_Panel_Chapter_Holding}the hall you hold"),
            ("cs_location_menu", "{=CSR_Panel_Chapter_Location}where you begin")
        };
    }
}
