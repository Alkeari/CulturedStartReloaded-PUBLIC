using System;
using System.Collections.Generic;
using System.Reflection;
using CulturedStartReloaded.CharacterCreation.Scenes;
using CulturedStartReloaded.Models;

namespace CulturedStartReloaded.CharacterCreation.Catalog
{
    /// <summary>
    ///     The guided route's scenes, transcribed from <c>SceneScript.md</c>.
    ///     Nothing here is asked of the player: every scene puts a situation, and
    ///     what the answer says about the character is inferred from the
    ///     consequences the option carries.
    ///
    ///     All thirteen of the script's scenes are carried, in the order it puts
    ///     them and under the ids it gives them, and every scene is put to every
    ///     player. What the script calls a reveal is not transcribed: the line the
    ///     player reads beside an option is derived from that option's own
    ///     consequences, so a second hand-written declaration of the same fact
    ///     would drift from the first.
    /// </summary>
    public static class SceneCatalog
    {
        /// <summary>Every scene, in the order the run puts them.</summary>
        public static IReadOnlyList<Scene> All { get; } = Build(NavalLoaded());

        /// <summary>
        ///     The run, as the installed game gives it. Thirteen scenes either
        ///     way: War Sails does not lengthen the route, it changes what the
        ///     ninth situation is. The waterfront scene stands in the town
        ///     scene's place and under the same id, so the flow table and the
        ///     stage direction that name that id keep naming the scene the player
        ///     is actually put in front of. Its heading is the one thing it does
        ///     not take from the scene it replaces: a title is carried on the
        ///     scene itself, so standing in another's place never means wearing
        ///     that scene's name.
        ///
        ///     Taken as an argument rather than asked for inside, so both runs can
        ///     be built and weighed against each other without a game to load.
        /// </summary>
        internal static IReadOnlyList<Scene> Build(bool warSails)
        {
            return new[]
            {
                BuildWhatTheHouseHad(),
                BuildTheOneAlwaysInTheWrong(),
                BuildTheStoreBurned(),
                BuildWhatTheyCalledYouThen(),
                BuildTheManWhoTaughtYou(),
                BuildWhatYouCouldDo(),
                BuildWhatTheYardSaid(),
                BuildTheVerdict(),
                warSails ? BuildWhatThePortSaid() : BuildWhatTheTownSaid(),
                BuildTheSeat(),
                BuildThePurse(),
                BuildTheWinterBetween(),
                BuildTheNameTheyUse()
            };
        }

        /// <summary>
        ///     Whether War Sails is loaded, asked of
        ///     <c>Services/NavalDLCService</c> by name rather than by reference.
        ///
        ///     That service reads the game's own module list, so naming it here
        ///     would pull TaleWorlds types into this file, and this catalog and
        ///     the whole of <c>CharacterCreation/Scenes</c> are deliberately free
        ///     of them: it is the tier the tests and the measuring harnesses
        ///     compile on their own, with no game anywhere. An assembly that does
        ///     not carry the service is an assembly with no game in it, which is
        ///     the same answer as no DLC, so the lookup coming back empty is not a
        ///     fault to report. The name is pinned by a test that reads the
        ///     service's own file, because a rename here would otherwise be
        ///     silent and would take the sea out of the run without a word.
        ///
        ///     Asked once. Which modules are loaded is settled before the game
        ///     window opens and cannot change while a character is being made.
        /// </summary>
        private static bool NavalLoaded()
        {
            try
            {
                var service = typeof(SceneCatalog).Assembly
                    .GetType("CulturedStartReloaded.Services.NavalDLCService", throwOnError: false);

                var ask = service?.GetMethod("IsNavalDLCLoaded",
                    BindingFlags.Public | BindingFlags.Static, null, Type.EmptyTypes, null);

                return ask?.Invoke(null, null) is true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        #region Construction helpers

        private static SceneOption Option(string id, string title, string prose,
            params ChoiceConsequence[] consequences) =>
            new SceneOption(id, title, prose, consequences);

        /// <summary>An answer whose writing changes with the life reading it.</summary>
        private static SceneOption Option(string id, string title, string prose,
            TextVariant[] written, params ChoiceConsequence[] consequences) =>
            new SceneOption(id, title, prose, consequences, written);

        private static TextVariant[] Written(params TextVariant[] variants) => variants;

        private static TextVariant Instead(string when, Func<ISceneAnswers, bool> holds, string text) =>
            new TextVariant(when, holds, text);

        #endregion

        #region The states the writing is varied for

        /// <summary>
        ///     The one answer that leaves this character with no house at all. Two
        ///     later scenes put a situation that assumes one, so both read this.
        /// </summary>
        private const string TheRoadAndNoRoof = "cs_opt_a_road_and_no_roof";

        private static bool NoHouseToSpeakOf(ISceneAnswers life) => life.Chose(TheRoadAndNoRoof);

        /// <summary>
        ///     The life has said in so many words that both parents are living,
        ///     which is the one reading under which the last scene's answer puts
        ///     neither of them in the ground.
        /// </summary>
        private static bool BothParentsLiving(ISceneAnswers life) => StoryGraves.Of(life) == null;

        private static bool BuriedTheFather(ISceneAnswers life)
        {
            var (father, mother) = StoryHome.Standing(life);
            return !father && mother;
        }

        private static bool BuriedTheMother(ISceneAnswers life)
        {
            var (father, mother) = StoryHome.Standing(life);
            return father && !mother;
        }

        private static bool BuriedThemBoth(ISceneAnswers life)
        {
            var (father, mother) = StoryHome.Standing(life);
            return !father && !mother;
        }

        #endregion

        #region Construction helpers, continued

        private static ChoiceConsequence Goodwill(string target, int amount) =>
            new ChoiceConsequence(ConsequenceKind.Goodwill, target, amount);

        private static ChoiceConsequence Enmity(string target, int amount) =>
            new ChoiceConsequence(ConsequenceKind.Enmity, target, amount);

        private static ChoiceConsequence Trait(string target, int amount) =>
            new ChoiceConsequence(ConsequenceKind.Trait, target, amount);

        private static ChoiceConsequence Item(string target, int amount) =>
            new ChoiceConsequence(ConsequenceKind.Item, target, amount);

        private static ChoiceConsequence Place(string target) =>
            new ChoiceConsequence(ConsequenceKind.Place, target);

        /// <summary>
        ///     A place with how much of the life went into it. Only the water
        ///     takes one. Every other place in the script is somewhere a life was
        ///     tied to, which is a yes or a no, where the difference between a man
        ///     who was out every season and a man who went out when nothing else
        ///     was hiring is the whole of what that answer is worth.
        /// </summary>
        private static ChoiceConsequence Place(string target, int amount) =>
            new ChoiceConsequence(ConsequenceKind.Place, target, amount);

        private static ChoiceConsequence Ally(string target) =>
            new ChoiceConsequence(ConsequenceKind.Ally, target);

        private static ChoiceConsequence Title(string target) =>
            new ChoiceConsequence(ConsequenceKind.Title, target);

        private static ChoiceConsequence Debt(int amount) =>
            new ChoiceConsequence(ConsequenceKind.Debt, null, amount);

        private static ChoiceConsequence Honed(int amount) =>
            new ChoiceConsequence(ConsequenceKind.Honed, null, amount);

        private static ChoiceConsequence LostYears(int years) =>
            new ChoiceConsequence(ConsequenceKind.LostYears, null, years);

        /// <summary>
        ///     Who this answer settles in the character's own house. The three
        ///     household chapters compose the house out of these, and the panel
        ///     states each one, so a scene that leaves somebody at that table says
        ///     it once and both halves read the same declaration.
        /// </summary>
        private static ChoiceConsequence Household(string target) =>
            new ChoiceConsequence(ConsequenceKind.Household, target);

        /// <summary>
        ///     One gate edge, carrying the sentence the shut option shows to a life
        ///     that came by this edge.
        ///
        ///     A target shut from several places writes its reason per edge
        ///     wherever the edges shut it for different reasons, because
        ///     <see cref="ChoiceGates.ClosedBecause"/> hands back the note of a
        ///     gate this life actually set, so an edge's sentence is only ever read
        ///     by somebody who gave that answer. One sentence naming both causes is
        ///     half false for everybody who gave one of the two answers and not the
        ///     other. Where the reason holds whatever shut the door, the same
        ///     sentence goes on every edge and names no cause at all.
        /// </summary>
        private static ChoiceConsequence Gate(string optionId, string note) =>
            new ChoiceConsequence(ConsequenceKind.Gate, optionId, 0, note);

        private const string ClosedTheStewardWhoTookYouIn =
            "{=CSR_Scene_Closed_TheStewardWhoTookYouIn}The steward asked about you in the village first, and nobody takes in a child their own family has given up on.";

        private const string ClosedTheCrewThatAskedNoNames =
            "{=CSR_Scene_Closed_TheCrewThatAskedNoNames}A crew that asks no names will not take someone everybody in town can recognize.";

        private const string ClosedYouTookItUpward =
            "{=CSR_Scene_Closed_YouTookItUpward}Nobody in that hall listens to you, and the reason is in their records.";

        private const string ClosedYouCouldRideAtAMan =
            "{=CSR_Scene_Closed_YouCouldRideAtAMan}Nobody learns this alone, and you never had a horse to learn it on.";

        private const string ClosedYouCouldRideAtAManWithAnAnimal =
            "{=CSR_Scene_Closed_YouCouldRideAtAManWithAnAnimal}Nobody learns this alone, and having a horse was never the part you were missing.";

        private const string ClosedTookItAndKeptItLeftAWall =
            "{=CSR_Scene_Closed_TookItAndKeptItLeftAWall}Nobody makes this offer to someone who deserted a wall.";

        private const string ClosedTookItAndKeptItWrittenDown =
            "{=CSR_Scene_Closed_TookItAndKeptItWrittenDown}Nobody makes this offer to someone a great family already has on record for the wrong reasons.";

        private const string ClosedNobodyTaughtYou =
            "{=CSR_Scene_Closed_NobodyTaughtYou}Your family found money it did not have to pay for your training, so somebody did teach you.";

        private const string ClosedTheNameOfAHouse =
            "{=CSR_Scene_Closed_TheNameOfAHouse}No great family is going to put its name in front of yours.";

        /// <summary>The animals a scene can leave in the character's hands.</summary>
        private static readonly string[] Animals = { "riding_horse", "pack_mule", "war_horse" };

        /// <summary>
        ///     The sentence a shut door shows, for the life standing in front of it.
        ///
        ///     An edge's own note is what most lives read, and the one gate whose
        ///     reason turns on what the character is already holding says the other
        ///     thing instead. the no-contradiction rule: the door stays shut either way and only
        ///     the reason moves, because two earlier answers hand over an animal
        ///     and state that they do, so telling that player he never had one
        ///     contradicts a panel he read scenes ago.
        ///
        ///     The life is passed in rather than read here, so the reason is
        ///     composed from what has been answered by the time the note goes up
        ///     and never from a scene still ahead of it.
        /// </summary>
        public static string? NoteFor(ChoiceConsequence gate, IReadOnlyList<ChoiceConsequence>? lifeSoFar)
        {
            if (gate == null) return null;

            if (string.Equals(gate.Target, "cs_opt_you_could_ride_at_a_man", StringComparison.Ordinal) &&
                HoldsAnAnimal(lifeSoFar))
                return ClosedYouCouldRideAtAManWithAnAnimal;

            return gate.Note;
        }

        private static bool HoldsAnAnimal(IReadOnlyList<ChoiceConsequence>? lifeSoFar)
        {
            if (lifeSoFar == null) return false;

            foreach (var consequence in lifeSoFar)
                if (consequence != null && consequence.Kind == ConsequenceKind.Item &&
                    Array.IndexOf(Animals, consequence.Target ?? string.Empty) >= 0)
                    return true;

            return false;
        }

        #endregion

        #region Scene 1: What the House Had

        /// <summary>Targets: Origins. Severity: Formative.</summary>
        private static Scene BuildWhatTheHouseHad()
        {
            return new Scene("cs_scene_what_the_house_had",
                "{=CSR_Scene_WhatTheHouseHad_Title}Your Family's Means",
                "{=CSR_Scene_WhatTheHouseHad_Prompt}When you were small, what did your family have?",
                new[]
                {
                    Option("cs_opt_a_name_people_knew",
                        "{=CSR_Scene_ANamePeopleKnew_Title}A Respected Name",
                        "{=CSR_Scene_ANamePeopleKnew_Prose}There was no money, and there had not been for two generations. Your grandparents were buried, but people in the valley still respected their name, and later you learned what they had given up to keep it that way.",
                        Goodwill("culture_lords", 2),
                        Place("family_seat"),
                        Household("forebears_buried")),
                    Option("cs_opt_land_and_no_coin",
                        "{=CSR_Scene_LandAndNoCoin_Title}Land but No Money",
                        "{=CSR_Scene_LandAndNoCoin_Prose}Your family owned its land and had no money. You ate what you grew and wore what you made.",
                        Place("home_village"),
                        Goodwill("village_headmen", 1)),
                    Option("cs_opt_a_bench_and_a_trade",
                        "{=CSR_Scene_ABenchAndATrade_Title}A Workshop and a Trade",
                        "{=CSR_Scene_ABenchAndATrade_Prose}The family lived off one workshop and one craft. You could tell good work from bad long before you could do either.",
                        Goodwill("village_headmen", 2),
                        Place("home_workshop"),
                        Goodwill("town_merchants", 1)),
                    Option("cs_opt_debts_in_other_peoples_books",
                        "{=CSR_Scene_DebtsInOtherPeoplesBooks_Title}Debts",
                        "{=CSR_Scene_DebtsInOtherPeoplesBooks_Prose}Your family owed money to three people, and had since before you were born. Which of them got paid decided how each year went.",
                        Debt(600),
                        Goodwill("town_merchants", 2)),
                    Option("cs_opt_arms_over_the_door",
                        "{=CSR_Scene_ArmsOverTheDoor_Title}Weapons Over the Door",
                        "{=CSR_Scene_ArmsOverTheDoor_Prose}There were weapons on the wall, and they were used twice while you were a child. Nobody in your family would have sold them, even to eat.",
                        Goodwill("town_gang_leaders", 2),
                        Goodwill("culture_lords", 1)),
                    Option("cs_opt_a_road_and_no_roof",
                        "{=CSR_Scene_ARoadAndNoRoof_Title}No Home, Only the Road",
                        "{=CSR_Scene_ARoadAndNoRoof_Prose}Your family had no house, only a cart and a trade route. Your parents were buried beside that road while you were small, and the rest of the caravan raised you.",
                        Place("open_country"),
                        Item("pack_mule", 1),
                        Goodwill("town_merchants", 1),
                        Household("both_parents_buried"))
                }, age: 7, severity: Severity.Formative);
        }

        #endregion

        #region Scene 2: The One Always in the Wrong

        /// <summary>Targets: Origins, Inclination. Severity: Formative. Carries a gate.</summary>
        private static Scene BuildTheOneAlwaysInTheWrong()
        {
            return new Scene("cs_scene_the_one_always_in_the_wrong",
                "{=CSR_Scene_TheOneAlwaysInTheWrong_Title}Who Got the Blame",
                "{=CSR_Scene_TheOneAlwaysInTheWrong_Prompt}Who in your family was always blamed when you were a child, and did they deserve it?",
                new[]
                {
                    Option("cs_opt_your_brother_and_he_was",
                        "{=CSR_Scene_YourBrotherAndHeWas_Title}My Brother, Who Deserved It",
                        "{=CSR_Scene_YourBrotherAndHeWas_Prose}Your brother took what he wanted and the family let him. You kept count when nobody else would.",
                        Trait("Calculating", 1),
                        Trait("Generosity", -1),
                        Household("a_brother")),
                    Option("cs_opt_your_aunt_and_she_was_not",
                        "{=CSR_Scene_YourAuntAndSheWasNot_Title}My Aunt, Who Did Not",
                        "{=CSR_Scene_YourAuntAndSheWasNot_Prose}Everyone blamed your aunt, and you were the only one who sat with her afterward. She taught you things nobody else in the family knew.",
                        Written(
                            Instead("the-life-had-no-house", NoHouseToSpeakOf,
                                "{=CSR_Scene_YourAuntAndSheWasNot_Prose_Road}Everyone blamed the woman you called your aunt, and you were the only one who sat with her afterward. She taught you things nobody else on that road knew.")),
                        Ally("the_one_nobody_sat_with"),
                        Goodwill("village_headmen", 1)),
                    Option("cs_opt_your_father_and_he_was",
                        "{=CSR_Scene_YourFatherAndHeWas_Title}My Father, Who Deserved It",
                        "{=CSR_Scene_YourFatherAndHeWas_Prose}Your father made bad decisions and lost most of what his parents left him. He is buried now, and so are they.",
                        Debt(400),
                        Place("family_seat"),
                        Household("father_buried"),
                        Household("forebears_buried")),
                    Option("cs_opt_your_mother_and_she_was_not",
                        "{=CSR_Scene_YourMotherAndSheWasNot_Title}My Mother, Who Did Not",
                        "{=CSR_Scene_YourMotherAndSheWasNot_Prose}Your mother made a hard decision nobody else would make, and it was the right one. She was buried years ago, still blamed for it, and you still defend her.",
                        Trait("Honor", 1),
                        Goodwill("village_headmen", 2),
                        Household("mother_buried")),
                    Option("cs_opt_it_was_you_and_they_were_right",
                        "{=CSR_Scene_ItWasYouAndTheyWereRight_Title}Me, and I Deserved It",
                        "{=CSR_Scene_ItWasYouAndTheyWereRight_Prose}It was you, and they were right. Twice you cost the family money it did not have.",
                        Debt(500),
                        Goodwill("town_gang_leaders", 1),
                        Trait("Honor", -1),
                        Gate("cs_opt_the_steward_who_took_you_in",
                            ClosedTheStewardWhoTookYouIn),
                        Gate("cs_opt_you_took_it_upward",
                            ClosedYouTookItUpward)),
                    Option("cs_opt_it_was_you_and_they_were_not",
                        "{=CSR_Scene_ItWasYouAndTheyWereNot_Title}Me, and I Did Not",
                        "{=CSR_Scene_ItWasYouAndTheyWereNot_Prose}You were blamed for things you had not done, and by nine you had stopped arguing. You learned to stay out of sight when decisions were being made.",
                        Trait("Valor", -1),
                        Place("home_woodland"))
                }, age: 10, severity: Severity.Formative,
                promptVariants: Written(
                    Instead("the-life-had-no-house", NoHouseToSpeakOf,
                        "{=CSR_Scene_TheOneAlwaysInTheWrong_Prompt_Road}Who among the travelers who raised you was always blamed, and did they deserve it?")));
        }

        #endregion

        #region Scene 3: The Store Burned

        /// <summary>Targets: Origins (starting means), Inclination. Severity: Formative.</summary>
        private static Scene BuildTheStoreBurned()
        {
            return new Scene("cs_scene_the_store_burned",
                "{=CSR_Scene_TheStoreBurned_Title}The Fire",
                "{=CSR_Scene_TheStoreBurned_Prompt}When fire took your family's storehouse, what one thing did you save and still have?",
                new[]
                {
                    Option("cs_opt_the_sword_off_the_hooks",
                        "{=CSR_Scene_TheSwordOffTheHooks_Title}The Family Sword",
                        "{=CSR_Scene_TheSwordOffTheHooks_Prose}You grabbed the sword hanging over the door. It was the oldest thing your family owned, and nobody had ever suggested selling it.",
                        Item("family_sword", 1),
                        Place("family_seat")),
                    Option("cs_opt_the_box_of_papers",
                        "{=CSR_Scene_TheBoxOfPapers_Title}The Money and the Records",
                        "{=CSR_Scene_TheBoxOfPapers_Prose}You knew where the money was hidden. You saved it along with the papers that showed who owed what, and the papers were worth more.",
                        Item("coin_pouch", 1),
                        Goodwill("town_merchants", 1)),
                    Option("cs_opt_the_bench_chest",
                        "{=CSR_Scene_TheBenchChest_Title}The Tool Chest",
                        "{=CSR_Scene_TheBenchChest_Prose}You dragged out the tool chest. Everything else could be bought again, but good tools could not.",
                        Item("craft_tools", 1),
                        Place("home_workshop")),
                    Option("cs_opt_the_halter_and_what_was_on_it",
                        "{=CSR_Scene_TheHalterAndWhatWasOnIt_Title}The Horse",
                        "{=CSR_Scene_TheHalterAndWhatWasOnIt_Prose}You cut the animals loose and led out the one horse that would not leave. You still keep its rope on your saddle.",
                        Item("riding_horse", 1),
                        Goodwill("village_headmen", 2)),
                    Option("cs_opt_the_stores_off_the_back_wall",
                        "{=CSR_Scene_TheStoresOffTheBackWall_Title}The Winter Food",
                        "{=CSR_Scene_TheStoresOffTheBackWall_Prose}You saved the winter food and nothing else, and people laughed at you that night. That food fed four families until spring.",
                        Item("trade_goods", 1),
                        Goodwill("village_headmen", 1)),
                    Option("cs_opt_nothing_your_hands_were_full",
                        "{=CSR_Scene_NothingYourHandsWereFull_Title}My Sister",
                        "{=CSR_Scene_NothingYourHandsWereFull_Prose}Your sister had run back inside, and you carried her out instead of anything else. The family lost everything it owned, and you have never regretted it.",
                        Trait("Mercy", 1),
                        Goodwill("village_headmen", 1),
                        Place("home_village"),
                        Household("a_sister"))
                }, age: 13, severity: Severity.Formative,
                promptVariants: Written(
                    Instead("the-life-had-no-house", NoHouseToSpeakOf,
                        "{=CSR_Scene_TheStoreBurned_Prompt_Road}When fire took the storehouse your caravan was using, what one thing did you save and still have?")));
        }

        #endregion

        #region Scene 4: What They Called You Then

        /// <summary>Targets: Inclination, Schooling. Severity: Formative. Carries a gate.</summary>
        private static Scene BuildWhatTheyCalledYouThen()
        {
            return new Scene("cs_scene_what_they_called_you_then",
                "{=CSR_Scene_WhatTheyCalledYouThen_Title}What your family said about you",
                "{=CSR_Scene_WhatTheyCalledYouThen_Prompt}What did you overhear your family say about you as a child?",
                new[]
                {
                    Option("cs_opt_they_said_you_were_your_fathers_son",
                        "{=CSR_Scene_TheySaidYouWereYourFathersSon_Title}That I was just like my father",
                        "{=CSR_Scene_TheySaidYouWereYourFathersSon_Prose}They meant it partly as praise and partly as a warning. People in the valley said the same thing about you for years.",
                        Goodwill("village_headmen", 2),
                        Place("home_village"),
                        Gate("cs_opt_the_crew_that_asked_no_names",
                            ClosedTheCrewThatAskedNoNames)),
                    Option("cs_opt_they_said_you_would_not_stay",
                        "{=CSR_Scene_TheySaidYouWouldNotStay_Title}That I Would Not Stay",
                        "{=CSR_Scene_TheySaidYouWouldNotStay_Prose}They were not angry. They said you would leave as if it were already decided, and you realized they were right.",
                        LostYears(1),
                        Place("open_country"),
                        Goodwill("town_merchants", 1)),
                    Option("cs_opt_they_said_you_were_soft",
                        "{=CSR_Scene_TheySaidYouWereSoft_Title}That I Was Too Soft",
                        "{=CSR_Scene_TheySaidYouWereSoft_Prose}One defended you and one did not, and the one who did not won the argument. You have been trying to prove them wrong ever since.",
                        Trait("Valor", 1),
                        LostYears(2),
                        Enmity("village_headmen", 1)),
                    Option("cs_opt_they_said_you_never_forgot_anything",
                        "{=CSR_Scene_TheySaidYouNeverForgotAnything_Title}That I Held Grudges",
                        "{=CSR_Scene_TheySaidYouNeverForgotAnything_Prose}They listed three grudges you still held, and they were right about all three.",
                        Goodwill("town_merchants", 2),
                        Enmity("village_headmen", 1)),
                    Option("cs_opt_they_said_you_should_be_taught",
                        "{=CSR_Scene_TheySaidYouShouldBeTaught_Title}That I should be sent away to learn",
                        "{=CSR_Scene_TheySaidYouShouldBeTaught_Prose}They agreed you should be trained, though it cost more than the family had. They found the money anyway, and you never asked how.",
                        Debt(400),
                        Goodwill("culture_lords", 1),
                        Gate("cs_opt_nobody_taught_you",
                            ClosedNobodyTaughtYou)),
                    Option("cs_opt_they_said_nothing_about_you",
                        "{=CSR_Scene_TheySaidNothingAboutYou_Title}Nothing. They were not talking about me",
                        "{=CSR_Scene_TheySaidNothingAboutYou_Prose}You waited to hear your name, but they were talking about someone else. You went inside and never mentioned it.",
                        Trait("Calculating", -1),
                        Goodwill("town_gang_leaders", 1),
                        LostYears(1),
                        Household("a_sibling"))
                }, age: 15, severity: Severity.Formative);
        }

        #endregion

        #region Scene 5: The Man Who Taught You

        /// <summary>Targets: Schooling. Severity: Defining. Carries gates.</summary>
        private static Scene BuildTheManWhoTaughtYou()
        {
            return new Scene("cs_scene_the_man_who_taught_you",
                "{=CSR_Scene_TheManWhoTaughtYou_Title}Who Trained You",
                "{=CSR_Scene_TheManWhoTaughtYou_Prompt}Who trained you when you were young, and were people right about him?",
                new[]
                {
                    Option("cs_opt_the_steward_who_took_you_in",
                        "{=CSR_Scene_TheStewardWhoTookYouIn_Title}A great household's steward, and people were right that he helped me",
                        "{=CSR_Scene_TheStewardWhoTookYouIn_Prose}A steward picked you out of a crowd in the town square and took you into a great household. People said he did you the biggest favor of your life, and they were right.",
                        Goodwill("culture_lords", 2),
                        Place("nearest_castle"),
                        LostYears(1)),
                    Option("cs_opt_the_caravan_master",
                        "{=CSR_Scene_TheCaravanMaster_Title}A caravan master, and people were wrong to doubt him",
                        "{=CSR_Scene_TheCaravanMaster_Prose}People said he was working you for nothing but food. In fact he showed you four towns and taught you how prices change between them.",
                        Goodwill("town_merchants", 2),
                        Place("nearest_town"),
                        Item("pack_mule", 1)),
                    Option("cs_opt_the_sergeant",
                        "{=CSR_Scene_TheSergeant_Title}A sergeant, and people were right that he was dangerous",
                        "{=CSR_Scene_TheSergeant_Prose}People said he would get you killed. He drilled you hard anyway, and most of the recruits he trained with you are dead. You are not.",
                        Goodwill("culture_lords", 2),
                        Goodwill("town_gang_leaders", 1)),
                    Option("cs_opt_the_craftsman",
                        "{=CSR_Scene_TheCraftsman_Title}A craftsman, and people were wrong that he used me",
                        "{=CSR_Scene_TheCraftsman_Prose}People said he kept you working too long for too little. He did, but he also made sure your work was good before he let you call it finished.",
                        Goodwill("town_merchants", 2),
                        Place("home_workshop"),
                        LostYears(2)),
                    Option("cs_opt_the_crew_that_asked_no_names",
                        "{=CSR_Scene_TheCrewThatAskedNoNames_Title}A stranger with a crew, and people were right to warn me",
                        "{=CSR_Scene_TheCrewThatAskedNoNames_Prose}A man who never gave his name picked you for his crew and never told you what the work was for. Everyone who warned you about him was right, but none of them offered you anything better.",
                        Goodwill("town_gang_leaders", 2),
                        Debt(400),
                        Gate("cs_opt_you_took_it_upward",
                            ClosedYouTookItUpward)),
                    Option("cs_opt_nobody_taught_you",
                        "{=CSR_Scene_NobodyTaughtYou_Title}Nobody. I Taught Myself",
                        "{=CSR_Scene_NobodyTaughtYou_Prose}Nobody took you on, and people said you would come to nothing. You learned everything yourself, slowly, with nobody to correct you.",
                        Place("home_woodland"),
                        LostYears(3),
                        Gate("cs_opt_you_could_ride_at_a_man",
                            ClosedYouCouldRideAtAMan))
                }, age: 17, severity: Severity.Defining);
        }

        #endregion

        #region Scene 6: What You Could Do

        /// <summary>Targets: Mastery. Severity: Formative.</summary>
        private static Scene BuildWhatYouCouldDo()
        {
            return new Scene("cs_scene_what_you_could_do",
                "{=CSR_Scene_WhatYouCouldDo_Title}Your Best Skill",
                "{=CSR_Scene_WhatYouCouldDo_Prompt}By the time you were grown, what could you do better than anyone around you?",
                new[]
                {
                    Option("cs_opt_you_could_shoot",
                        "{=CSR_Scene_YouCouldShoot_Title}Shoot",
                        "{=CSR_Scene_YouCouldShoot_Prose}You hit what you aimed at, and you could never explain how. It got you work in places that had nothing else to offer.",
                        Item("hunting_bow", 1),
                        Goodwill("village_headmen", 2)),
                    Option("cs_opt_you_could_hold_a_doorway",
                        "{=CSR_Scene_YouCouldHoldADoorway_Title}Hold a Line",
                        "{=CSR_Scene_YouCouldHoldADoorway_Prose}You could hold a narrow spot long after it made sense to retreat, and other fighters would hold it with you.",
                        Item("spear", 1),
                        Goodwill("village_headmen", 1)),
                    Option("cs_opt_you_could_ride_at_a_man",
                        "{=CSR_Scene_YouCouldRideAtAMan_Title}Charge on Horseback",
                        "{=CSR_Scene_YouCouldRideAtAMan_Prose}You could ride straight at an enemy without flinching. People talked about it, and it is the one thing you are vain about.",
                        Item("lance", 1),
                        Goodwill("culture_lords", 2)),
                    Option("cs_opt_you_could_price_a_load",
                        "{=CSR_Scene_YouCouldPriceALoad_Title}Judge the Value of Goods",
                        "{=CSR_Scene_YouCouldPriceALoad_Prose}You could look at a cart and know what its load would sell for two towns away. Merchants started asking you to look at theirs.",
                        Goodwill("town_merchants", 2),
                        Place("nearest_town")),
                    Option("cs_opt_you_could_get_into_a_shut_room",
                        "{=CSR_Scene_YouCouldGetIntoAShutRoom_Title}Get Into Locked Places",
                        "{=CSR_Scene_YouCouldGetIntoAShutRoom_Prose}You learned locks, walls and when the guard changes, and then you learned what people would pay for that. You have never been short of work.",
                        Goodwill("town_gang_leaders", 2),
                        Place("nearest_hideout")),
                    Option("cs_opt_you_could_keep_a_hurt_man_alive",
                        "{=CSR_Scene_YouCouldKeepAHurtManAlive_Title}Treat the Wounded",
                        "{=CSR_Scene_YouCouldKeepAHurtManAlive_Prose}People sent for you when someone was badly hurt. You stayed calm, and many of the people you treated are still alive.",
                        Goodwill("village_headmen", 2),
                        Trait("Mercy", 1))
                }, age: 22, severity: Severity.Formative);
        }

        #endregion

        #region Scene 7: What the Yard Said

        /// <summary>
        ///     Targets: Mastery. Severity: Defining. Carries a gate.
        ///
        ///     A yard describing you the morning after settles your standing, your
        ///     nerve and who thinks they owe you; it does not settle what you carry.
        ///     It used to hand out a weapon in five answers of six, and because the
        ///     life profile keeps the last weapon reached for, that made this scene
        ///     rather than scene 6 decide what the character's hands knew. The one
        ///     object left here is the thing off the bench, which is what that
        ///     answer is about rather than a weapon anybody chose.
        /// </summary>
        private static Scene BuildWhatTheYardSaid()
        {
            return new Scene("cs_scene_what_the_yard_said",
                "{=CSR_Scene_WhatTheYardSaid_Title}Your First Real Fight",
                "{=CSR_Scene_WhatTheYardSaid_Prompt}After your first real fight, what did the people who fought beside you say about you?",
                new[]
                {
                    Option("cs_opt_he_does_not_stop",
                        "{=CSR_Scene_HeDoesNotStop_Title}That I Did Not Stop",
                        "{=CSR_Scene_HeDoesNotStop_Prose}They said you kept pushing forward after everyone else had stopped. You had not noticed you were doing it.",
                        Trait("Valor", 1),
                        Trait("Mercy", -1),
                        Goodwill("town_gang_leaders", 2)),
                    Option("cs_opt_he_held_the_passage",
                        "{=CSR_Scene_HeHeldThePassage_Title}That Nobody Got Past Me",
                        "{=CSR_Scene_HeHeldThePassage_Prose}They talked about how long you held the doorway and who was behind you. Nobody has said anything better about you since.",
                        Goodwill("culture_lords", 2),
                        Goodwill("town_gang_leaders", 2)),
                    Option("cs_opt_he_was_up_where_it_was_safe",
                        "{=CSR_Scene_HeWasUpWhereItWasSafe_Title}That I Stayed Somewhere Safe",
                        "{=CSR_Scene_HeWasUpWhereItWasSafe_Prose}They were right about where you were, up high, and wrong about how little you did from there. You never corrected them.",
                        Trait("Calculating", 1),
                        Enmity("culture_lords", 1),
                        Place("nearest_castle")),
                    Option("cs_opt_he_came_round_the_outside_mounted",
                        "{=CSR_Scene_HeCameRoundTheOutsideMounted_Title}That My Charge Ended It",
                        "{=CSR_Scene_HeCameRoundTheOutsideMounted_Prose}They said your charge around the flank ended the fight, which was true. The story spread and did you good.",
                        Goodwill("culture_lords", 1),
                        Place("open_country"),
                        Goodwill("town_merchants", 2)),
                    Option("cs_opt_he_fought_with_what_was_on_the_bench",
                        "{=CSR_Scene_HeFoughtWithWhatWasOnTheBench_Title}That I fought with a tool",
                        "{=CSR_Scene_HeFoughtWithWhatWasOnTheBench_Prose}They laughed that you fought with the heaviest tool you could grab, until two of them admitted what it had done.",
                        Item("two_handed_axe", 1),
                        Goodwill("town_gang_leaders", 1)),
                    Option("cs_opt_he_was_not_in_the_yard",
                        "{=CSR_Scene_HeWasNotInTheYard_Title}Nothing. I was carrying the wounded",
                        "{=CSR_Scene_HeWasNotInTheYard_Prose}You spent the fight carrying wounded people to safety, and fighters do not count that. Some of those people are alive because of you.",
                        Ally("the_one_you_carried"),
                        Trait("Valor", -1),
                        Gate("cs_opt_took_it_and_kept_it",
                            ClosedTookItAndKeptItLeftAWall))
                }, age: 23, severity: Severity.Defining);
        }

        #endregion

        #region Scene 8: The Verdict

        /// <summary>Targets: Hinge. Severity: Defining. Carries gates.</summary>
        private static Scene BuildTheVerdict()
        {
            return new Scene("cs_scene_the_verdict",
                "{=CSR_Scene_TheVerdict_Title}The Execution",
                "{=CSR_Scene_TheVerdict_Prompt}When someone you knew was wrongly executed and a powerful man stayed silent, who did you blame, and what did you do?",
                new[]
                {
                    Option("cs_opt_you_took_it_upward",
                        "{=CSR_Scene_YouTookItUpward_Title}The judge, so I complained to his superiors",
                        "{=CSR_Scene_YouTookItUpward_Prose}You took the case to the judge's superiors, and then to theirs. It took most of a year and most of your money, and it helped a little, too late to matter.",
                        Trait("Honor", 1),
                        Goodwill("culture_lords", 1),
                        Debt(400),
                        LostYears(1)),
                    Option("cs_opt_the_silent_one_was_the_worst_of_them",
                        "{=CSR_Scene_TheSilentOneWasTheWorstOfThem_Title}The man who stayed silent, so I shamed him publicly",
                        "{=CSR_Scene_TheSilentOneWasTheWorstOfThem_Prose}You said in front of the people he depended on that his silence was worse than the sentence. You have not spoken to him since.",
                        Enmity("culture_lords", 1),
                        Goodwill("village_headmen", 2)),
                    Option("cs_opt_the_crowd_was_in_the_wrong",
                        "{=CSR_Scene_TheCrowdWasInTheWrong_Title}Everyone Who Watched, Myself Included",
                        "{=CSR_Scene_TheCrowdWasInTheWrong_Prose}You blame everyone who watched and did nothing, yourself included. You remember who was there.",
                        Enmity("town_merchants", 1),
                        Goodwill("town_gang_leaders", 1),
                        Place("nearest_town")),
                    Option("cs_opt_he_had_earned_something_and_not_this",
                        "{=CSR_Scene_HeHadEarnedSomethingAndNotThis_Title}Partly the Dead Man Himself",
                        "{=CSR_Scene_HeHadEarnedSomethingAndNotThis_Prose}He was innocent of that crime but guilty of others, and you say both. You still borrowed money to support his family for two winters.",
                        Goodwill("village_headmen", 1),
                        Debt(800),
                        Trait("Generosity", 1)),
                    Option("cs_opt_you_were_in_the_wrong_for_standing_there",
                        "{=CSR_Scene_YouWereInTheWrongForStandingThere_Title}Myself, so I took his body down",
                        "{=CSR_Scene_YouWereInTheWrongForStandingThere_Prose}You pushed through the crowd and took his body down, hours too late. You were not welcome anywhere for a long time afterward.",
                        Enmity("culture_lords", 2),
                        Place("nearest_hideout"),
                        Gate("cs_opt_took_it_and_kept_it",
                            ClosedTookItAndKeptItWrittenDown),
                        Gate("cs_opt_the_name_of_a_house",
                            ClosedTheNameOfAHouse)),
                    Option("cs_opt_nobody_was_that_is_how_it_works",
                        "{=CSR_Scene_NobodyWasThatIsHowItWorks_Title}Nobody, So I Left Town",
                        "{=CSR_Scene_NobodyWasThatIsHowItWorks_Prose}You decided that is simply how the world works. You left within the hour and have not stayed anywhere long since.",
                        LostYears(3),
                        Place("open_country"))
                }, age: 26, severity: Severity.Defining);
        }

        #endregion

        #region Scene 9: What the Town Said

        /// <summary>
        ///     Targets: Hinge, Intent. Severity: Defining.
        ///
        ///     Every answer here is a whole town's settled verdict on a man who
        ///     lived in it for years, so each carries a standing with somebody as
        ///     well as what it says about him. It used to weigh less than scene 1,
        ///     which asks what furniture a house had.
        /// </summary>
        private static Scene BuildWhatTheTownSaid()
        {
            return new Scene("cs_scene_what_the_town_said",
                "{=CSR_Scene_WhatTheTownSaid_Title}Your Reputation in Town",
                "{=CSR_Scene_WhatTheTownSaid_Prompt}When a stranger asked about you during your years looking for work in town, what did the other workers say?",
                new[]
                {
                    Option("cs_opt_they_said_you_were_the_one_they_sent",
                        "{=CSR_Scene_TheySaidYouWereTheOneTheySent_Title}That I Got Things Done",
                        "{=CSR_Scene_TheySaidYouWereTheOneTheySent_Prose}They listed the jobs you had handled for the town, and the stranger stopped them before they finished.",
                        Goodwill("town_merchants", 2),
                        Place("nearest_castle")),
                    Option("cs_opt_they_said_you_were_already_spoken_for",
                        "{=CSR_Scene_TheySaidYouWereAlreadySpokenFor_Title}That I already had a patron",
                        "{=CSR_Scene_TheySaidYouWereAlreadySpokenFor_Prose}They told him someone powerful was already keeping you. It was not true, but you had carried yourself as if it were.",
                        Goodwill("culture_lords", 2),
                        Place("nearest_castle")),
                    Option("cs_opt_they_said_you_were_not_to_be_pushed",
                        "{=CSR_Scene_TheySaidYouWereNotToBePushed_Title}That I Was Dangerous",
                        "{=CSR_Scene_TheySaidYouWereNotToBePushed_Prose}They warned him about you and told a story that never happened. You have let it spread because it keeps people from bothering you.",
                        Goodwill("town_gang_leaders", 1),
                        Trait("Mercy", -1),
                        Enmity("town_merchants", 1)),
                    Option("cs_opt_they_said_you_were_owed",
                        "{=CSR_Scene_TheySaidYouWereOwed_Title}That Someone Owed Me",
                        "{=CSR_Scene_TheySaidYouWereOwed_Prose}One person spoke up about what you had done for them one winter. They found you that evening and have stayed with you since.",
                        Ally("the_one_who_spoke_for_you"),
                        Goodwill("town_merchants", 1)),
                    Option("cs_opt_they_said_you_came_cheap",
                        "{=CSR_Scene_TheySaidYouCameCheap_Title}That I Came Cheap",
                        "{=CSR_Scene_TheySaidYouCameCheap_Prose}They named a price for your work, lower than you thought you were worth. The stranger paid it without arguing, which hurt more.",
                        Item("coin_pouch", 1),
                        Trait("Honor", -1),
                        Place("nearest_town")),
                    Option("cs_opt_they_said_it_had_come_in_with_you",
                        "{=CSR_Scene_TheySaidItHadComeInWithYou_Title}That I Brought Trouble",
                        "{=CSR_Scene_TheySaidItHadComeInWithYou_Prose}They said the town was quieter before you came, and blamed you for trouble other people caused. You left with the crowd and said nothing.",
                        Enmity("town_merchants", 2),
                        Place("nearest_hideout"),
                        Goodwill("town_gang_leaders", 2))
                }, age: 29, severity: Severity.Defining);
        }

        #endregion

        #region Scene 9, with War Sails: What the Port Said

        /// <summary>
        ///     Targets: Hinge, Intent. Severity: Defining.
        ///
        ///     The same slot, the same question and the same weight as the town
        ///     scene above, put in a world that has water in it. It is the one
        ///     place the guided route can spend years on the sea, and two of its
        ///     six answers do: <c>the_open_water</c> is the only target in the
        ///     whole catalog that scores <see cref="Services.LifeProfile.Lean.Sea"/>,
        ///     which is what keeps a life answered any other way exactly as far
        ///     from the three War Sails skills as it was before the DLC was
        ///     installed.
        ///
        ///     It replaces rather than joins. A fourteenth scene would have to be
        ///     named in the flow table to be reached at all, and every owner of
        ///     the DLC would walk one situation more than everybody else for the
        ///     sake of a question the ninth scene was already asking.
        /// </summary>
        private static Scene BuildWhatThePortSaid()
        {
            return new Scene("cs_scene_what_the_town_said",
                "{=CSR_Scene_WhatThePortSaid_Title}Your Reputation at the Port",
                "{=CSR_Scene_WhatThePortSaid_Prompt}When a ship's master asked about you during your years looking for work at the port, what did the other sailors say?",
                new[]
                {
                    Option("cs_opt_they_said_you_were_worth_keeping",
                        "{=CSR_Scene_TheySaidYouWereWorthKeeping_Title}That I Was Worth Hiring",
                        "{=CSR_Scene_TheySaidYouWereWorthKeeping_Prose}They listed your voyages and what you brought back from each, and the master had heard enough halfway through. You had never turned back from a crossing.",
                        Place("the_open_water", 5),
                        Trait("Mercy", -1),
                        Enmity("village_headmen", 1)),
                    Option("cs_opt_they_said_you_went_out_anyway",
                        "{=CSR_Scene_TheySaidYouWentOutAnyway_Title}That I sailed when nobody else would",
                        "{=CSR_Scene_TheySaidYouWentOutAnyway_Prose}They named two risky voyages that year and what was aboard. You never asked what the cargo was, and you were paid well not to.",
                        Place("the_open_water", 3),
                        Goodwill("town_gang_leaders", 2)),
                    Option("cs_opt_they_said_you_had_come_ashore",
                        "{=CSR_Scene_TheySaidYouHadComeAshore_Title}That I had quit the sea",
                        "{=CSR_Scene_TheySaidYouHadComeAshore_Prose}They said you stopped sailing years ago and gave the wrong reason. You let it stand, because what you came ashore with matters more to you.",
                        Item("coin_pouch", 2),
                        Trait("Honor", -1),
                        Goodwill("town_merchants", 1)),
                    Option("cs_opt_they_said_you_priced_everything",
                        "{=CSR_Scene_TheySaidYouPricedEverything_Title}That I could price any cargo",
                        "{=CSR_Scene_TheySaidYouPricedEverything_Prose}They said you could walk a deck and know what the cargo was worth without looking under the covers. Nobody argued.",
                        Goodwill("town_merchants", 2),
                        Item("trade_goods", 1),
                        Goodwill("culture_lords", 1)),
                    Option("cs_opt_they_said_somebody_there_owed_you",
                        "{=CSR_Scene_TheySaidSomebodyThereOwedYou_Title}That Someone There Owed Me",
                        "{=CSR_Scene_TheySaidSomebodyThereOwedYou_Prose}One sailor spoke up about a night you helped him three winters ago. He found you that evening and has stayed with you since, and the men who run the port remember he spoke for you.",
                        Ally("the_one_who_spoke_for_you"),
                        Enmity("town_gang_leaders", 1)),
                    Option("cs_opt_they_said_the_front_had_changed",
                        "{=CSR_Scene_TheySaidTheFrontHadChanged_Title}That I Brought Trouble",
                        "{=CSR_Scene_TheySaidTheFrontHadChanged_Prose}They said the port was quieter before you came, and blamed you for trouble other sailors caused. You stayed in line and went aboard with everyone else.",
                        Enmity("town_merchants", 2),
                        Place("nearest_hideout"),
                        Goodwill("town_gang_leaders", 1))
                }, age: 29, severity: Severity.Defining);
        }

        #endregion

        #region Scene 10: The Seat

        /// <summary>Targets: Intent. Severity: Defining.</summary>
        private static Scene BuildTheSeat()
        {
            return new Scene("cs_scene_the_seat",
                "{=CSR_Scene_TheSeat_Title}The Offer",
                "{=CSR_Scene_TheSeat_Prompt}When a powerful man offered you something valuable for your loyalty, what did you think of him, and what did you do?",
                new[]
                {
                    Option("cs_opt_took_it_and_kept_it",
                        "{=CSR_Scene_TookItAndKeptIt_Title}He was honest, so I swore to him and kept my word",
                        "{=CSR_Scene_TookItAndKeptIt_Prose}You accepted, swore loyalty, and have never broken your oath. It closed off every other path, and you have not regretted it.",
                        Title("sworn_of_the_house"),
                        Place("granted_holding")),
                    Option("cs_opt_he_was_buying_cheap",
                        "{=CSR_Scene_HeWasBuyingCheap_Title}He was using me, so I took it and betrayed him",
                        "{=CSR_Scene_HeWasBuyingCheap_Prose}You accepted, took what he gave, and then did what you wanted anyway. He found out, and now he tells the story his way.",
                        Title("oathbreaker"),
                        Enmity("culture_lords", 2),
                        Item("coin_pouch", 2),
                        Gate("cs_opt_the_name_of_a_house",
                            ClosedTheNameOfAHouse)),
                    Option("cs_opt_he_was_honest_and_you_said_the_part_he_had_not",
                        "{=CSR_Scene_HeWasHonestAndYouSaidThePartHeHadNot_Title}He was honest, so I refused him openly",
                        "{=CSR_Scene_HeWasHonestAndYouSaidThePartHeHadNot_Prose}You said out loud what he wanted in return, thanked him, and refused. He still tells that story, and not against you.",
                        Goodwill("culture_lords", 1),
                        Trait("Calculating", -1),
                        Goodwill("town_merchants", 1)),
                    Option("cs_opt_he_was_smaller_than_he_thought",
                        "{=CSR_Scene_HeWasSmallerThanHeThought_Title}He Offered Too Little",
                        "{=CSR_Scene_HeWasSmallerThanHeThought_Prose}You told him what you really wanted, which was far more than he had offered. He laughed, then stopped laughing and asked you to repeat it.",
                        Title("the_one_who_asked"),
                        Enmity("culture_lords", 1)),
                    Option("cs_opt_he_was_a_fool_and_you_took_the_portable_part",
                        "{=CSR_Scene_HeWasAFoolAndYouTookThePortablePart_Title}He was a fool, so I took something smaller",
                        "{=CSR_Scene_HeWasAFoolAndYouTookThePortablePart_Prose}You turned down his offer and asked for something you could take with you instead. He agreed, a little insulted, and you left the region before the season changed.",
                        Item("coin_pouch", 2)),
                    Option("cs_opt_he_was_nothing_to_you",
                        "{=CSR_Scene_HeWasNothingToYou_Title}He meant nothing. I ignored him",
                        "{=CSR_Scene_HeWasNothingToYou_Prose}You finished your drink and walked out without answering. He never asked again, and you never went back to that town.",
                        LostYears(1),
                        Place("open_country"))
                }, age: 32, severity: Severity.Defining);
        }

        #endregion

        #region Scene 11: The Purse

        /// <summary>Targets: Intent (starting means). Severity: Defining.</summary>
        private static Scene BuildThePurse()
        {
            return new Scene("cs_scene_the_purse",
                "{=CSR_Scene_ThePurse_Title}Your First Fortune",
                "{=CSR_Scene_ThePurse_Prompt}What did you buy with the most money you ever held that you still have today?",
                new[]
                {
                    Option("cs_opt_a_horse_and_a_harness",
                        "{=CSR_Scene_AHorseAndAHarness_Title}A Horse",
                        "{=CSR_Scene_AHorseAndAHarness_Prose}You spent it all on one good horse and its gear. Everyone said it was far too much for a horse. They were right, and you would do it again.",
                        Item("war_horse", 1),
                        Item("riding_tack", 1)),
                    Option("cs_opt_arms_and_mail",
                        "{=CSR_Scene_ArmsAndMail_Title}Weapons and Armor",
                        "{=CSR_Scene_ArmsAndMail_Prose}You bought good weapons and armor instead of a lot of cheap gear. You have never needed to replace any of it.",
                        Item("mail_hauberk", 1),
                        Item("one_handed_sword", 1)),
                    Option("cs_opt_a_wagon_and_a_load",
                        "{=CSR_Scene_AWagonAndALoad_Title}Trade Goods",
                        "{=CSR_Scene_AWagonAndALoad_Prose}You spent it all on goods and pack animals, which left you broke that night. By the end of the season you had made it back.",
                        Item("pack_mule", 2),
                        Item("trade_goods", 1),
                        Goodwill("town_merchants", 2)),
                    Option("cs_opt_men_who_would_come",
                        "{=CSR_Scene_MenWhoWouldCome_Title}Men to Follow Me",
                        "{=CSR_Scene_MenWhoWouldCome_Prose}You paid men a full season in advance, and they followed you. You still owe someone for that season, and they have not forgotten.",
                        Ally("the_paid_men"),
                        Debt(600),
                        Goodwill("town_gang_leaders", 1)),
                    Option("cs_opt_a_writ_and_a_name",
                        "{=CSR_Scene_AWritAndAName_Title}Official Papers",
                        "{=CSR_Scene_AWritAndAName_Prose}You spent it on an official document and the signatures that make it count. It opens doors that weapons cannot.",
                        Title("holder_of_the_writ"),
                        Goodwill("culture_lords", 2)),
                    Option("cs_opt_you_sent_it_home",
                        "{=CSR_Scene_YouSentItHome_Title}Nothing. I Sent It Home",
                        "{=CSR_Scene_YouSentItHome_Prose}You kept enough to eat and sent the rest to your parents, both still alive in the house you grew up in. They have never spent it.",
                        Written(
                            Instead("the-life-buried-the-father", BuriedTheFather,
                                "{=CSR_Scene_YouSentItHome_Prose_Mother}You kept enough to eat and sent the rest to your father, who has lived alone since your mother was buried. He has never spent it."),
                            Instead("the-life-buried-the-mother", BuriedTheMother,
                                "{=CSR_Scene_YouSentItHome_Prose_Father}You kept enough to eat and sent the rest to your mother, who has lived alone since your father was buried. She has never spent it."),
                            Instead("the-life-buried-them-both", BuriedThemBoth,
                                "{=CSR_Scene_YouSentItHome_Prose_Both}You kept enough to eat and sent the rest to the people who raised you after your parents were buried. They have never spent it.")),
                        Goodwill("village_headmen", 1),
                        Trait("Generosity", 1),
                        Place("home_village"),
                        Household("parents_still_standing"))
                }, age: 34, severity: Severity.Defining);
        }

        #endregion

        #region Scene 12: The Winter Between

        /// <summary>
        ///     Targets: Seasoning. Severity: Habit.
        ///
        ///     The lightest scene in the run and the only one that answers to that
        ///     label: what a man did with seasons nobody was paying for colors the
        ///     telling and costs him time, and settles less of him than any scene
        ///     around it. Light is not the same as flat, though, and it used to be
        ///     both: the narrow answer and the broad one were one trait point apart
        ///     in the scene whose whole job is to tell them apart.
        ///
        ///     One answer costs no years at all. Every one of the six used to, which
        ///     put a floor under how old a finished character could be and made
        ///     <see cref="Models.StartingAge.Young"/> unreachable however carefully a
        ///     player answered the rest: a scene charging the same kind on every
        ///     answer is not asking about that kind, it is levying it. A winter
        ///     somebody else paid for takes nothing out of a life, and pays instead
        ///     in an open account and in what a man is while he is being kept.
        ///
        ///     The marriage is here and nowhere else. Three household chapters ask
        ///     who raised this character, who was raised beside them and who is
        ///     theirs now, and every one of those questions the player leaves alone
        ///     is answered by the life: the first two the run could always answer
        ///     and the third it never could, so a spouse on this route only ever
        ///     came from a player overruling their own life.
        ///     <see cref="Menus.HouseholdMenu"/> reads this one answer for it. It
        ///     belongs to a scene rather than to a chapter because the chapters ask
        ///     and the scenes tell, and it belongs to THIS scene because these are
        ///     the only seasons in the run that are the character's own: everywhere
        ///     else they are being taught, judged, paid or named. One answer says
        ///     it, since a run where every life married would be as untrue as the
        ///     run where none of them could.
        /// </summary>
        private static Scene BuildTheWinterBetween()
        {
            return new Scene("cs_scene_the_winter_between",
                "{=CSR_Scene_TheWinterBetween_Title}Your Free Seasons",
                "{=CSR_Scene_TheWinterBetween_Prompt}What did you do in the seasons when you had no work, no war and nowhere to be?",
                new[]
                {
                    Option("cs_opt_one_thing_until_it_was_right",
                        "{=CSR_Scene_OneThingUntilItWasRight_Title}Practiced My Best Skill",
                        "{=CSR_Scene_OneThingUntilItWasRight_Prose}You practiced your best skill every day until you were better at it than the person who taught you. Everything else got worse.",
                        LostYears(2),
                        Honed(2),
                        Trait("Generosity", -1),
                        Goodwill("town_merchants", 1)),
                    Option("cs_opt_whatever_work_came",
                        "{=CSR_Scene_WhateverWorkCame_Title}Took Any Work Offered",
                        "{=CSR_Scene_WhateverWorkCame_Prose}You took every job that came along, none of them related. You can start most jobs well and finish none of them perfectly.",
                        LostYears(1),
                        Goodwill("village_headmen", 1)),
                    Option("cs_opt_you_taught_it",
                        "{=CSR_Scene_YouTaughtIt_Title}Taught Someone Younger",
                        "{=CSR_Scene_YouTaughtIt_Prose}You taught someone younger what you knew and found out how much you had never put into words. They are still with you.",
                        Ally("the_apprentice"),
                        LostYears(1)),
                    Option("cs_opt_you_married_that_winter",
                        "{=CSR_Scene_YouMarriedThatWinter_Title}Got Married",
                        "{=CSR_Scene_YouMarriedThatWinter_Prose}You married during one of those seasons, in an arrangement between two families. Your spouse is still waiting to hear from you.",
                        Goodwill("village_headmen", 2),
                        Debt(400),
                        Household("a_spouse")),
                    Option("cs_opt_you_drank_them",
                        "{=CSR_Scene_YouDrankThem_Title}Wasted Them",
                        "{=CSR_Scene_YouDrankThem_Prose}You wasted several of them and ended up owing money to people you would rather not owe.",
                        LostYears(3),
                        Debt(500),
                        Goodwill("town_gang_leaders", 1)),
                    Option("cs_opt_you_walked",
                        "{=CSR_Scene_YouWalked_Title}Traveled",
                        "{=CSR_Scene_YouWalked_Prose}You traveled with no destination and came back when the weather turned. You know the land between four towns better than the couriers do.",
                        LostYears(2),
                        Place("open_country")),
                    Option("cs_opt_you_wintered_at_another_mans_fire",
                        "{=CSR_Scene_YouWinteredAtAnotherMansFire_Title}Stayed with a Lord",
                        "{=CSR_Scene_YouWinteredAtAnotherMansFire_Prose}A lord's hall took you in every winter. Nobody ever said what you owed in return, and the invitation still stands.",
                        Goodwill("culture_lords", 1),
                        Debt(400)),
                    Option("cs_opt_you_healed",
                        "{=CSR_Scene_YouHealed_Title}Recovered From an Illness",
                        "{=CSR_Scene_YouHealed_Prose}An illness took most of a year, and for a while it looked like you would not recover. You did, slowly.",
                        LostYears(3),
                        Place("home_village"))
                }, age: 36, severity: Severity.Habit);
        }

        #endregion

        #region Scene 13: The Name They Use

        /// <summary>Targets: Seasoning. Severity: Defining. Final scene.</summary>
        private static Scene BuildTheNameTheyUse()
        {
            return new Scene("cs_scene_the_name_they_use",
                "{=CSR_Scene_TheNameTheyUse_Title}What People Call You",
                "{=CSR_Scene_TheNameTheyUse_Prompt}Today, when strangers talk about you, what do they call you?",
                new[]
                {
                    Option("cs_opt_the_name_of_a_trade",
                        "{=CSR_Scene_TheNameOfATrade_Title}By My Work",
                        "{=CSR_Scene_TheNameOfATrade_Prose}They call you by the work you do, not your family's name. Nobody knows where you were born.",
                        Title("by_the_trade"),
                        Goodwill("town_merchants", 2),
                        LostYears(1)),
                    Option("cs_opt_the_name_of_a_house",
                        "{=CSR_Scene_TheNameOfAHouse_Title}By a Great Family's Name",
                        "{=CSR_Scene_TheNameOfAHouse_Prose}They say the name of a great family and then yours, and nobody finds that strange.",
                        Title("of_the_house"),
                        Goodwill("culture_lords", 2)),
                    Option("cs_opt_the_name_with_a_price_on_it",
                        "{=CSR_Scene_TheNameWithAPriceOnIt_Title}By the price on my head",
                        "{=CSR_Scene_TheNameWithAPriceOnIt_Prose}There is a bounty on you, and it has gone up. Two of them wanted to go after you, and the third talked them out of it.",
                        Title("wanted"),
                        Enmity("culture_lords", 2),
                        Goodwill("town_gang_leaders", 2)),
                    Option("cs_opt_the_old_one",
                        "{=CSR_Scene_TheOldOne_Title}Old",
                        "{=CSR_Scene_TheOldOne_Prose}They meant it kindly, and they were right. Both your parents were already buried, and you still had not thought of yourself as old.",
                        Written(
                            Instead("the-life-says-both-parents-living", BothParentsLiving,
                                "{=CSR_Scene_TheOldOne_Prose_Living}They meant it kindly, and they were right. Both your parents were still alive, and you had gone gray before them.")),
                        Title("the_old"),
                        Goodwill("village_headmen", 2),
                        LostYears(4),
                        Household("parents_by_then")),
                    Option("cs_opt_the_name_of_a_place",
                        "{=CSR_Scene_TheNameOfAPlace_Title}By Where I Am From",
                        "{=CSR_Scene_TheNameOfAPlace_Prose}They call you by the valley you come from, though none of them has ever been there.",
                        Title("of_the_place"),
                        Place("home_village"),
                        Goodwill("village_headmen", 1)),
                    Option("cs_opt_no_name_at_all",
                        "{=CSR_Scene_NoNameAtAll_Title}Nothing Yet",
                        "{=CSR_Scene_NoNameAtAll_Prose}They described your coat and the road you came in on, then gave up. Nobody has a name for you yet.",
                        LostYears(2),
                        Goodwill("town_gang_leaders", 1),
                        Place("open_country"))
                }, age: null, severity: Severity.Defining);
        }

        #endregion
    }

    /// <summary>
    ///     The graves "They Called You Old" finds already dug, and the ones it
    ///     digs itself.
    ///
    ///     The answer is about being called old, which stands whatever the life
    ///     behind it says, so it is never taken off the table; what it SETTLES is
    ///     read off that life instead. A run that has already said both parents
    ///     are living is not corrected by it, a run that buried one of them has
    ///     the other settled, and a run that buried both or never spoke of them
    ///     has both settled, which is what the answer always did.
    ///
    ///     Pure, and asked rather than rolled, for the reason <c>StorySibling</c>
    ///     is: the effect panel states the fact this answer is about to settle,
    ///     the household composes that same fact, and the two cannot be allowed
    ///     to reach different readings of one life. It is also why the catalog
    ///     declares one target that stands for the three rather than three
    ///     answers the player would have to choose between.
    /// </summary>
    public static class StoryGraves
    {
        /// <summary>The one answer whose parent fact is read off the life that reached it.</summary>
        public const string DeclaredBy = "cs_opt_the_old_one";

        /// <summary>The household fact it declares, which stands for the three below and for none of them.</summary>
        public const string Declares = "parents_by_then";

        /// <summary>The same question asked of a whole run rather than of the facts it left.</summary>
        public static string? Of(ISceneAnswers? answers) => Settled(HouseOfTheLife.Said(answers));

        /// <summary>
        ///     What this answer settles, given everything the life has said about
        ///     the house, in the order it said it. Null where the life has already
        ///     said both parents are living, which is the one reading under which
        ///     this answer speaks to neither of them.
        /// </summary>
        public static string? Settled(IEnumerable<string>? said)
        {
            var (father, mother, spoken) = HouseOfTheLife.Parents(said, upToTheCoin: false);

            if (!spoken) return "both_parents_buried";
            if (father && mother) return null;
            if (!father && !mother) return "both_parents_buried";

            return father ? "father_buried" : "mother_buried";
        }
    }

    /// <summary>
    ///     The parents the coin was sent home to, which is the second fact read off
    ///     the life rather than carried by the answer that declares it.
    ///
    ///     "Nothing. It went where it was needed" used to declare a flat
    ///     <c>both_parents_living</c>, and the fold takes a later answer as
    ///     overruling an earlier one, so on any life that had already buried a
    ///     parent it stood them back up: the scene that put them in the ground went
    ///     quietly untrue and nothing on screen disagreed, which is the worse
    ///     direction of the failure the real-results rule names. Taking the answer off the
    ///     table is what the no-contradiction rule forbids, so what it settles moves instead. Where
    ///     nothing has been said about the parents it says both are living, which
    ///     is what the answer always did; where the life has already buried one of
    ///     them or both, it speaks to neither and the coin goes to whoever is left.
    ///
    ///     Its prose is written once per state beside this, because an answer that
    ///     no longer declares two living parents may not go on describing them.
    /// </summary>
    public static class StoryHome
    {
        /// <summary>The one answer whose parent fact is read off the life that reached it.</summary>
        public const string DeclaredBy = "cs_opt_you_sent_it_home";

        /// <summary>The household fact it declares, which stands for one fact and for none.</summary>
        public const string Declares = "parents_still_standing";

        /// <summary>The same question asked of a whole run rather than of the facts it left.</summary>
        public static string? Of(ISceneAnswers? answers) => Settled(HouseOfTheLife.Said(answers));

        /// <summary>
        ///     What this answer settles, given what the life said about the house
        ///     before it. Null where the life has already spoken about the parents,
        ///     which is the reading under which this answer speaks to neither.
        /// </summary>
        public static string? Settled(IEnumerable<string>? said)
        {
            var (_, _, spoken) = HouseOfTheLife.Parents(said, upToTheCoin: true);
            return spoken ? null : "both_parents_living";
        }

        /// <summary>Whether each parent was still above ground when the coin was sent.</summary>
        public static (bool Father, bool Mother) Standing(ISceneAnswers? answers) =>
            Standing(HouseOfTheLife.Said(answers));

        public static (bool Father, bool Mother) Standing(IEnumerable<string>? said)
        {
            var (father, mother, _) = HouseOfTheLife.Parents(said, upToTheCoin: true);
            return (father, mother);
        }
    }

    /// <summary>
    ///     One reading of what a life has said about its parents, so the two
    ///     answers that ask and the household that composes them cannot reach
    ///     different readings of one life.
    /// </summary>
    internal static class HouseOfTheLife
    {
        /// <summary>
        ///     Everything a run has said about the house, in the order it said it.
        /// </summary>
        public static IReadOnlyList<string> Said(ISceneAnswers? answers)
        {
            var said = new List<string>();
            if (answers == null) return said;

            foreach (var consequence in SceneReading.Consequences(SceneCatalog.All, answers))
                if (consequence.Kind == ConsequenceKind.Household && consequence.Target != null)
                    said.Add(consequence.Target);

            return said;
        }

        /// <summary>
        ///     Whether each parent is above ground and whether the life has spoken
        ///     about them at all, read in the order the facts were declared.
        ///
        ///     <paramref name="upToTheCoin"/> stops at the answer that sends the
        ///     coin home, which is the only reading that answer is entitled to: a
        ///     fact declared after it belongs to a scene the player had not reached
        ///     when the coin went, and resolving against it would be reading its own
        ///     future. The last scene's grave marker is not read here at all, since
        ///     it is the last thing any life declares and <see cref="StoryGraves"/>
        ///     is what works it out.
        /// </summary>
        public static (bool Father, bool Mother, bool Spoken) Parents(
            IEnumerable<string>? said, bool upToTheCoin)
        {
            bool father = true;
            bool mother = true;
            bool spoken = false;

            if (said == null) return (father, mother, spoken);

            foreach (string target in said)
                switch (target)
                {
                    case "both_parents_living":
                        father = true;
                        mother = true;
                        spoken = true;
                        break;

                    case "both_parents_buried":
                        father = false;
                        mother = false;
                        spoken = true;
                        break;

                    case "father_buried":
                        father = false;
                        spoken = true;
                        break;

                    case "mother_buried":
                        mother = false;
                        spoken = true;
                        break;

                    case StoryHome.Declares:
                        if (upToTheCoin) return (father, mother, spoken);
                        if (spoken) break;

                        father = true;
                        mother = true;
                        spoken = true;
                        break;
                }

            return (father, mother, spoken);
        }
    }
}
