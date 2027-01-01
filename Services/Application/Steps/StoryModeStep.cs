using System;
using System.Linq;
using CulturedStartReloaded.CharacterCreation.Session;
using CulturedStartReloaded.Helpers;
using CulturedStartReloaded.Models;
using HarmonyLib;
using StoryMode;
using StoryMode.GameComponents.CampaignBehaviors;
using StoryMode.Quests.TutorialPhase;
using StoryMode.StoryModeObjects;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.CampaignBehaviors;
using TaleWorlds.CampaignSystem.Settlements;

namespace CulturedStartReloaded.Services.Application.Steps
{
    /// <summary>
    ///     Story mode initialization after the tutorial skip: encyclopedia
    ///     visibility, sibling placement for Phase 2+ starts, phase advancement,
    ///     popup suppression, and the War Sails quest bootstrap. A quiet no-op in
    ///     sandbox mode.
    /// </summary>
    public sealed class StoryModeStep : IStartStep
    {
        public string Name => "Story Mode";

        public string? Validate(StartContext context) => null;

        public void Apply(StartContext context)
        {
            if (!CSGameModeService.IsStoryMode())
            {
                CSLogger.Info("StoryModeStep: sandbox mode; nothing to do.");
                return;
            }

            var hero = context.Hero;
            var session = context.Session;
            var progress = session.SelectedQuestProgress;

            // Mark all story mode family heroes as met so they appear in the encyclopedia.
            MarkStoryHeroesAsMet();

            // Tutorial skip is handled by TutorialSkipPatch and FinalizeTutorialPhasePatch.
            // FirstPhaseStart is the default: tutorial done, Dragon Banner quests begin
            // naturally, and the siblings remain to be rescued through the quests.
            if (progress > StoryQuestProgress.FirstPhaseStart)
            {
                var mainStoryLine = StoryModeManager.Current?.MainStoryLine;
                if (mainStoryLine != null && !mainStoryLine.FamilyRescued)
                {
                    mainStoryLine.FamilyRescued = true;
                    CSLogger.Info("StoryModeStep: FamilyRescued set (skipping past Phase 1).");
                }

                AddElderBrotherToParty(hero);
                TeleportYoungerSiblingsToNearestTown(hero, session);

                StoryProgressAdvancer.AdvanceToSelectedProgress(progress);
            }

            ApplyYoungerSiblingAge(StoryModeHeroes.LittleBrother, session.YoungerBrotherAge);
            ApplyYoungerSiblingAge(StoryModeHeroes.LittleSister, session.YoungerSisterAge);

            SuppressTrainingFieldPopup();

            // The story's own first quest, which the game starts only when the player walks out
            // of the training field. This mod never sends anyone there, so without this the main
            // story never begins: a player reported reaching the map with no Gunnar and no lost
            // sister, and found that visiting the training field by hand set it all going.
            StartTheFirstStoryQuest();

            // Fire the stealth tutorial event so the Naval DLC (War Sails) can trigger its
            // "Troubled Waters" popup and start the InquireAtOstican quest. In vanilla, this
            // event fires when VillagersInNeed starts late in the tutorial chain; since we
            // skip the entire tutorial, the Naval DLC never gets its trigger without this.
            if (NavalDLCService.IsNavalDLCLoaded())
                FireStealthTutorialEvent();
        }

        /// <summary>
        ///     Sets a younger sibling's age. The game's rescue quest makes a sibling of age an active
        ///     clan member by itself, but the aging behavior's list of minors must lose a grown one, or
        ///     it counts them toward a coming of age they have passed. A start past the rescue has no
        ///     quest left to do that, so it joins them here. With War Sails the rescue quest skips the
        ///     sister and NavalDLCHelpers.AddSisterToClan joins her at the end of its story.
        /// </summary>
        private static void ApplyYoungerSiblingAge(Hero? sibling, int? age)
        {
            if (sibling == null || age == null) return;

            try
            {
                sibling.SetBirthDay(BirthDates.ForAge(age.Value));
                bool grown = age.Value >= Campaign.Current.Models.AgeModel.HeroComesOfAge;

                var aging = Campaign.Current.GetCampaignBehavior<AgingCampaignBehavior>();
                var minors = AccessTools.Field(typeof(AgingCampaignBehavior), "_heroesYoungerThanHeroComesOfAge")
                    ?.GetValue(aging) as System.Collections.Generic.Dictionary<Hero, int>;
                if (minors != null)
                {
                    if (grown) minors.Remove(sibling);
                    else if (minors.ContainsKey(sibling)) minors[sibling] = age.Value;
                }

                // War Sails adds the sister to the clan itself when its story ends, and needs her until then.
                bool warSailsKeepsHer = sibling == StoryModeHeroes.LittleSister && NavalDLCService.IsNavalDLCLoaded();
                if (grown && !warSailsKeepsHer && StoryModeManager.Current?.MainStoryLine?.FamilyRescued == true)
                {
                    sibling.Clan = Clan.PlayerClan;
                    sibling.ChangeState(Hero.CharacterStates.Active);
                    // Absent from the oldest supported game, so it is resolved by name
                    typeof(StoryModeManager).Assembly.GetType("StoryMode.StoryModeHelpers")?.GetMethod("SetPlayerSiblingsSkillsIfNeeded")
                        ?.Invoke(null, new object[] { sibling });
                }

                CSLogger.Info($"StoryModeStep: {sibling.Name} set to age {age.Value}.");
            }
            catch (System.Exception ex)
            {
                CSLogger.Warn($"StoryModeStep: setting {sibling.Name}'s age failed: {ex.Message}");
            }
        }

        private static void MarkStoryHeroesAsMet()
        {
            var heroes = new[]
            {
                StoryModeHeroes.ElderBrother,
                StoryModeHeroes.LittleBrother,
                StoryModeHeroes.LittleSister
            };

            foreach (var h in heroes)
                if (h != null && !h.HasMet)
                    h.SetHasMet();
        }

        private static void AddElderBrotherToParty(Hero hero)
        {
            var brother = StoryModeHeroes.ElderBrother;
            if (brother == null)
            {
                CSLogger.Warn("StoryModeStep: ElderBrother is null; cannot add to party.");
                return;
            }

            var mainParty = hero.PartyBelongedTo;
            if (mainParty == null)
            {
                CSLogger.Warn("StoryModeStep: MainParty is null; cannot add ElderBrother.");
                return;
            }

            AddHeroToPartyAction.Apply(brother, mainParty, false);
            CSLogger.Info($"StoryModeStep: ElderBrother ({brother.Name}) added to the party.");
        }

        /// <summary>
        ///     Teleports the younger siblings (LittleBrother, LittleSister) to the town
        ///     nearest the player's start location.
        /// </summary>
        private static void TeleportYoungerSiblingsToNearestTown(Hero hero, CharacterCreation.Session.CharacterCreationSession session)
        {
            var startSettlement = session.SelectedSettlement
                                  ?? session.SelectedLocation
                                  ?? SettlementFinder.RandomCultureTown(hero.Culture);

            Settlement? nearestTown = null;
            if (startSettlement != null)
            {
                nearestTown = startSettlement.IsTown
                    ? startSettlement
                    : Settlement.All
                        .Where(s => s.IsTown)
                        .OrderBy(s => s.GatePosition.DistanceSquared(startSettlement.GatePosition))
                        .FirstOrDefault();
            }

            nearestTown ??= SettlementFinder.RandomCultureTown(hero.Culture);
            if (nearestTown == null)
            {
                CSLogger.Warn("StoryModeStep: no town found for younger siblings.");
                return;
            }

            // War Sails keeps the sister out of the world until its own story hands her over, and
            // places her itself then, so she is not put in a town here
            var siblings = NavalDLCService.IsNavalDLCLoaded()
                ? new[] { StoryModeHeroes.LittleBrother }
                : new[] { StoryModeHeroes.LittleBrother, StoryModeHeroes.LittleSister };
            foreach (var sibling in siblings)
                if (sibling != null)
                {
                    TeleportHeroAction.ApplyImmediateTeleportToSettlement(sibling, nearestTown);
                    CSLogger.Info($"StoryModeStep: {sibling.Name} teleported to {nearestTown.Name}.");
                }
        }

        /// <summary>
        ///     Sets _popUpShowed = true on FirstPhaseCampaignBehavior via reflection.
        ///     In vanilla, when the tutorial is skipped, leaving the training field triggers
        ///     a chain: banner notification, clan name, banner editor, stealth tutorial,
        ///     VillagersInNeed quest. We never teleport to the training field, but if the
        ///     player visits it later the chain would fire unexpectedly without this.
        /// </summary>
        private static void SuppressTrainingFieldPopup()
        {
            try
            {
                var behavior = Campaign.Current?.GetCampaignBehavior<FirstPhaseCampaignBehavior>();
                if (behavior == null)
                {
                    CSLogger.Info("StoryModeStep: FirstPhaseCampaignBehavior not found; popup suppression skipped.");
                    return;
                }

                var field = AccessTools.Field(typeof(FirstPhaseCampaignBehavior), "_popUpShowed");
                if (field != null)
                {
                    field.SetValue(behavior, true);
                    CSLogger.Info("StoryModeStep: training field popup suppressed.");
                }
                else
                {
                    CSLogger.Warn("StoryModeStep: _popUpShowed field not found on FirstPhaseCampaignBehavior.");
                }
            }
            catch (Exception ex)
            {
                // Non-fatal: worst case the player gets an extra popup at the training field
                CSLogger.Warn($"StoryModeStep: failed to suppress training field popup: {ex.Message}");
            }
        }

        /// <summary>
        ///     Starts the quest the game starts on the way out of the training field, which is the
        ///     head of the whole first phase: the villagers, then the banner pieces, then the
        ///     brother and the sister. Vanilla reaches it through a chain of scene notifications
        ///     this mod deliberately skips, so the quest is started directly and only where the
        ///     story has not moved past it already.
        /// </summary>
        private static void StartTheFirstStoryQuest()
        {
            try
            {
                var storyLine = StoryModeManager.Current?.MainStoryLine;
                if (storyLine != null && storyLine.FamilyRescued)
                {
                    CSLogger.Info("StoryModeStep: the family is already rescued; the first quest is behind this start.");
                    return;
                }

                if (Campaign.Current?.QuestManager?.Quests?.Any(q => q is VillagersInNeed) == true)
                {
                    CSLogger.Info("StoryModeStep: the villagers' quest is already running.");
                    return;
                }

                new VillagersInNeed().StartQuest();
                CSLogger.Info("StoryModeStep: the villagers' quest started, so the main story begins.");
            }
            catch (Exception ex)
            {
                CSLogger.Warn($"StoryModeStep: the first story quest could not be started: {ex.Message}");
            }
        }

        private static void FireStealthTutorialEvent()
        {
            try
            {
                VersionedGameApi.ActivateStealthTutorial();
                CSLogger.Info("StoryModeStep: OnStealthTutorialActivated fired (Naval DLC trigger).");
            }
            catch (Exception ex)
            {
                CSLogger.Warn($"StoryModeStep: failed to fire OnStealthTutorialActivated: {ex.Message}");
            }
        }
    }
}
