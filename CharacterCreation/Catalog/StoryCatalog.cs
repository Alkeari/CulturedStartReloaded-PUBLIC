using System.Collections.Generic;
using System.Linq;

namespace CulturedStartReloaded.CharacterCreation.Catalog
{
    /// <summary>
    ///     The Story Start's scenes. The start is picked first, so a scene only offers answers
    ///     that fit it, and every answer in a scene is worth the same, so a player steers by the
    ///     kind of character, never by how strong. Pure data: tests walk every path.
    /// </summary>
    public static class StoryCatalog
    {
        // StartType values, kept as ints so this file binds no game type.
        private const int Commoner = 0, Monarch = 1, LandedVassal = 2, LandlessVassal = 3,
            Mercenary = 4, Outlaw = 5, CaravanMaster = 6, RebelClan = 7;

        private static readonly int[] Everyone = new int[0];

        public static IReadOnlyList<StoryScene> All { get; } = Build();

        public static IReadOnlyList<StoryScene> For(int startType, bool warSails) =>
            All.Where(s => (s.ForStartTypes.Count == 0 || s.ForStartTypes.Contains(startType)) && (warSails || !s.Sea)).ToList();

        // Every answer below is worth 6 (see StoryGrant.Worth).
        private static StoryAnswer Practice(string id, string title, string prose, string main, string second) =>
            new(id, title, prose, new[] { new StoryGrant(GrantKind.Skill, main, 15), new StoryGrant(GrantKind.Skill, second, 10), new StoryGrant(GrantKind.Focus, main, 1) });

        private static StoryAnswer Grow(string id, string title, string prose, string attribute, string skill) =>
            new(id, title, prose, new[] { new StoryGrant(GrantKind.Attribute, attribute, 1), new StoryGrant(GrantKind.Skill, skill, 10), new StoryGrant(GrantKind.Focus, skill, 2) });

        private static StoryAnswer Coin(string id, string title, string prose, string skill) =>
            new(id, title, prose, new[] { new StoryGrant(GrantKind.Gold, null, 1500), new StoryGrant(GrantKind.Skill, skill, 15) });

        private static StoryAnswer Trait(string id, string title, string prose, string trait, string skill) =>
            new(id, title, prose, new[] { new StoryGrant(GrantKind.Trait, trait, 1), new StoryGrant(GrantKind.Skill, skill, 10), new StoryGrant(GrantKind.Focus, skill, 2) });

        private static StoryAnswer Men(string id, string title, string prose, string skill) =>
            new(id, title, prose, new[] { new StoryGrant(GrantKind.Troops, null, 15), new StoryGrant(GrantKind.Skill, skill, 15) });

        private static StoryScene Scene(string id, string title, string prompt, int[] who, params StoryAnswer[] answers) =>
            new(id, title, prompt, answers, who);

        private static List<StoryScene> Build() => new()
        {
            Scene("birth", "{=CSR_StoryS_birth}Your Family", "{=CSR_StoryQ_birth}What did your family do?", Everyone,
                Grow("birth_smiths", "{=CSR_StoryA_birth_smiths}Smiths", "{=CSR_StoryP_birth_smiths}You grew up beside the forge.", "Endurance", "Crafting"),
                Grow("birth_hunters", "{=CSR_StoryA_birth_hunters}Hunters", "{=CSR_StoryP_birth_hunters}You grew up in the woods with a bow.", "Control", "Bow"),
                Grow("birth_traders", "{=CSR_StoryA_birth_traders}Traders", "{=CSR_StoryP_birth_traders}You grew up counting coin at the market.", "Social", "Trade")),
            Scene("childhood", "{=CSR_StoryS_childhood}Childhood", "{=CSR_StoryQ_childhood}How did you spend your days as a child?", Everyone,
                Practice("child_horses", "{=CSR_StoryA_child_horses}With the horses", "{=CSR_StoryP_child_horses}You rode before you could run.", "Riding", "Athletics"),
                Practice("child_fights", "{=CSR_StoryA_child_fights}Fighting other children", "{=CSR_StoryP_child_fights}You settled every quarrel with your fists.", "OneHanded", "Athletics"),
                Practice("child_books", "{=CSR_StoryA_child_books}With a scholar", "{=CSR_StoryP_child_books}A scholar taught you letters and numbers.", "Steward", "Medicine")),
            Scene("youth", "{=CSR_StoryS_youth}Youth", "{=CSR_StoryQ_youth}What did you learn as you grew?", Everyone,
                Practice("youth_spear", "{=CSR_StoryA_youth_spear}The spear", "{=CSR_StoryP_youth_spear}You drilled with the village levy.", "Polearm", "Athletics"),
                Practice("youth_scout", "{=CSR_StoryA_youth_scout}The roads", "{=CSR_StoryP_youth_scout}You guided travelers through the hills.", "Scouting", "Riding"),
                Practice("youth_streets", "{=CSR_StoryA_youth_streets}The streets", "{=CSR_StoryP_youth_streets}You learned which doors open for a bribe.", "Roguery", "Charm")),
            Scene("coming_of_age", "{=CSR_StoryS_coming_of_age}Coming of Age", "{=CSR_StoryQ_coming_of_age}What did you do when you came of age?", Everyone,
                Coin("age_trade", "{=CSR_StoryA_age_trade}Ran a trade", "{=CSR_StoryP_age_trade}You saved what your work earned.", "Trade"),
                Grow("age_tourney", "{=CSR_StoryA_age_tourney}Fought in tourneys", "{=CSR_StoryP_age_tourney}You won a name in the arena.", "Vigor", "TwoHanded"),
                Grow("age_court", "{=CSR_StoryA_age_court}Served at court", "{=CSR_StoryP_age_court}You learned how lords speak.", "Social", "Charm")),
            Scene("turning_point", "{=CSR_StoryS_turning_point}The Turning Point", "{=CSR_StoryQ_turning_point}What set you on your path?", Everyone,
                Trait("turn_oath", "{=CSR_StoryA_turn_oath}An oath kept", "{=CSR_StoryP_turn_oath}You kept your word when it cost you.", "Honor", "Leadership"),
                Trait("turn_mercy", "{=CSR_StoryA_turn_mercy}A life spared", "{=CSR_StoryP_turn_mercy}You spared a foe who begged for mercy.", "Mercy", "Charm"),
                Trait("turn_battle", "{=CSR_StoryA_turn_battle}A battle stood", "{=CSR_StoryP_turn_battle}You held the line when others ran.", "Valor", "Tactics")),
            Scene("sea", "{=CSR_StoryS_sea}The Sea", "{=CSR_StoryQ_sea}What did the sea teach you?", Everyone,
                Practice("sea_crew", "{=CSR_StoryA_sea_crew}Crewing a ship", "{=CSR_StoryP_sea_crew}You worked the oars and the rigging.", "Mariner", "Athletics"),
                Practice("sea_bosun", "{=CSR_StoryA_sea_bosun}Keeping a crew", "{=CSR_StoryP_sea_bosun}You kept sailors in line.", "Boatswain", "Leadership"),
                Practice("sea_helm", "{=CSR_StoryA_sea_helm}Taking the helm", "{=CSR_StoryP_sea_helm}You learned to steer through a storm.", "Shipmaster", "Tactics")) with { Sea = true },

            Scene("commoner", "{=CSR_StoryS_commoner}Your Living", "{=CSR_StoryQ_commoner}How do you make your living now?", new[] { Commoner },
                Coin("com_farm", "{=CSR_StoryA_com_farm}Farming", "{=CSR_StoryP_com_farm}Your fields feed your village.", "Steward"),
                Practice("com_craft", "{=CSR_StoryA_com_craft}A craft", "{=CSR_StoryP_com_craft}You sell what you make.", "Crafting", "Trade"),
                Practice("com_hire", "{=CSR_StoryA_com_hire}Hired work", "{=CSR_StoryP_com_hire}You hire out as a guard.", "OneHanded", "Athletics")),
            Scene("monarch", "{=CSR_StoryS_monarch}Your Throne", "{=CSR_StoryQ_monarch}How did you take your throne?", new[] { Monarch },
                Men("mon_war", "{=CSR_StoryA_mon_war}By war", "{=CSR_StoryP_mon_war}Your warriors put you there.", "Leadership"),
                Coin("mon_wealth", "{=CSR_StoryA_mon_wealth}By wealth", "{=CSR_StoryP_mon_wealth}You bought the loyalty you needed.", "Steward"),
                Trait("mon_name", "{=CSR_StoryA_mon_name}By your name", "{=CSR_StoryP_mon_name}The people cheered your name.", "Generosity", "Charm")),
            Scene("landed", "{=CSR_StoryS_landed}Your Fief", "{=CSR_StoryQ_landed}How did you earn your fief?", new[] { LandedVassal },
                Men("land_war", "{=CSR_StoryA_land_war}In war", "{=CSR_StoryP_land_war}You won it in your liege's war.", "Tactics"),
                Coin("land_steward", "{=CSR_StoryA_land_steward}By good rule", "{=CSR_StoryP_land_steward}You ran a lord's lands well.", "Steward"),
                Trait("land_loyal", "{=CSR_StoryA_land_loyal}By loyalty", "{=CSR_StoryP_land_loyal}You never left your liege's side.", "Honor", "Leadership")),
            Scene("landless", "{=CSR_StoryS_landless}Your Service", "{=CSR_StoryQ_landless}How do you serve your liege?", new[] { LandlessVassal },
                Men("lless_sword", "{=CSR_StoryA_lless_sword}As a sword", "{=CSR_StoryP_lless_sword}You lead your liege's men.", "Leadership"),
                Practice("lless_envoy", "{=CSR_StoryA_lless_envoy}As an envoy", "{=CSR_StoryP_lless_envoy}You carry your liege's word.", "Charm", "Riding"),
                Coin("lless_purse", "{=CSR_StoryA_lless_purse}As a purse", "{=CSR_StoryP_lless_purse}You keep your liege's accounts.", "Trade")),
            Scene("mercenary", "{=CSR_StoryS_mercenary}Your First Contract", "{=CSR_StoryQ_mercenary}What was your first contract?", new[] { Mercenary },
                Men("merc_band", "{=CSR_StoryA_merc_band}Leading a band", "{=CSR_StoryP_merc_band}You hired men of your own.", "Leadership"),
                Coin("merc_pay", "{=CSR_StoryA_merc_pay}Good pay", "{=CSR_StoryP_merc_pay}You took the job that paid best.", "Trade"),
                Practice("merc_hunt", "{=CSR_StoryA_merc_hunt}Hunting bandits", "{=CSR_StoryP_merc_hunt}You cleared the roads for a lord.", "Bow", "Scouting")),
            Scene("outlaw", "{=CSR_StoryS_outlaw}Your Crime", "{=CSR_StoryQ_outlaw}What made you an outlaw?", new[] { Outlaw },
                Men("out_gang", "{=CSR_StoryA_out_gang}A gang", "{=CSR_StoryP_out_gang}You lead a gang of your own.", "Roguery"),
                Coin("out_theft", "{=CSR_StoryA_out_theft}A theft", "{=CSR_StoryP_out_theft}You stole a rich man's purse.", "Roguery"),
                Practice("out_flight", "{=CSR_StoryA_out_flight}A flight", "{=CSR_StoryP_out_flight}You ran from a lord's justice.", "Scouting", "Riding")),
            Scene("caravan", "{=CSR_StoryS_caravan}Your Caravan", "{=CSR_StoryQ_caravan}How did you build your caravan?", new[] { CaravanMaster },
                Coin("car_coin", "{=CSR_StoryA_car_coin}With savings", "{=CSR_StoryP_car_coin}Your savings bought the mules.", "Trade"),
                Men("car_guard", "{=CSR_StoryA_car_guard}With guards", "{=CSR_StoryP_car_guard}You hired guards before goods.", "Leadership"),
                Practice("car_route", "{=CSR_StoryA_car_route}With a route", "{=CSR_StoryP_car_route}You found a road no one else used.", "Scouting", "Trade")),
            Scene("rebel", "{=CSR_StoryS_rebel}Your Rebellion", "{=CSR_StoryQ_rebel}Why did you rebel?", new[] { RebelClan },
                Men("reb_army", "{=CSR_StoryA_reb_army}To lead the angry", "{=CSR_StoryP_reb_army}The angry followed you.", "Leadership"),
                Trait("reb_just", "{=CSR_StoryA_reb_just}For justice", "{=CSR_StoryP_reb_just}Your liege broke the law.", "Honor", "Charm"),
                Coin("reb_gold", "{=CSR_StoryA_reb_gold}For gold", "{=CSR_StoryP_reb_gold}A rival paid you to rise.", "Roguery")),
        };
    }
}
