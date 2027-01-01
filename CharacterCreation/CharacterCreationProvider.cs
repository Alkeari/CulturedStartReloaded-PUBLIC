using System;
using System.Collections.Generic;
using System.Linq;
using CulturedStartReloaded.CharacterCreation.Flow;
using CulturedStartReloaded.CharacterCreation.Menus;
using CulturedStartReloaded.CharacterCreation.Session;
using CulturedStartReloaded.Helpers;
using CulturedStartReloaded.Models;
using CulturedStartReloaded.Services;
using HarmonyLib;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.CharacterCreationContent;
using TaleWorlds.Library;
using TaleWorlds.Localization;

namespace CulturedStartReloaded.CharacterCreation
{
    public class CharacterCreationProvider : ICharacterCreationContentHandler
    {
        private EquipmentPreviewService? _previewService;

        public void InitializeContent(CharacterCreationManager characterCreationManager)
        {
            CSLogger.Info(">>> START: InitializeContent");
            try
            {
                // Initialize equipment preview service
                _previewService = new EquipmentPreviewService();
                _previewService.Initialize();
                CharacterPreviewHelper.SetPreviewService(_previewService);
                MeansMenu.SetPreviewService(_previewService);
                ArmsMenu.SetPreviewService(_previewService);
                GearCustomizationMenu.SetPreviewService(_previewService);
                CulturedStart.CulturedStartMenus.SetPreviewService(_previewService);

                CSLogger.Info("  Adding ModeMenu and CustomHubMenu...");
                ModeMenu.AddModeMenu(characterCreationManager);
                CustomHubMenu.AddCustomHubMenu(characterCreationManager);
                PointBuyMenu.AddPointBuyMenu(characterCreationManager);
                StoryMenus.AddStoryMenus(characterCreationManager);
                AlternateStartMenus.AddMenus(characterCreationManager);

                CSLogger.Info("  Adding the life scenes (13 menus)...");
                SceneMenus.Reset();
                SceneMenus.AddSceneMenus(characterCreationManager);

                if (CSGameModeService.IsStoryMode())
                {
                    CSLogger.Info("  Adding StoryProgressMenu (Story Mode detected)...");
                    StoryProgressMenu.AddStoryProgressMenu(characterCreationManager);
                }
                else
                {
                    CSLogger.Info("  Skipping StoryProgressMenu (Sandbox mode).");
                }

                CSLogger.Info("  Adding StandingMenu...");
                StandingMenu.AddStandingMenu(characterCreationManager);
                AgeAdjustMenu.AddAgeAdjustMenu(characterCreationManager);

                CSLogger.Info("  Adding MeansMenu...");
                MeansMenu.AddMeansMenu(characterCreationManager);

                CSLogger.Info("  Adding CompanionSelectMenu...");
                CompanionSelectMenu.AddCompanionMenu(characterCreationManager);

                CSLogger.Info("  Adding HouseholdMenu...");
                HouseholdMenu.AddHouseholdMenu(characterCreationManager);

                CSLogger.Info("  Adding WarbandMenu...");
                WarbandMenu.AddWarbandMenu(characterCreationManager);

                CSLogger.Info("  Adding ContextualMenus (Kingdom, Settlement)...");
                ContextualMenus.AddContextualMenus(characterCreationManager);

                CSLogger.Info("  Adding FoundingMenu...");
                FoundingMenu.AddFoundingMenu(characterCreationManager);

                CSLogger.Info("  Adding StartLocationMenu...");
                StartLocationMenu.AddStartLocationMenu(characterCreationManager);

                CSLogger.Info("  Adding ScenarioChapterMenus...");
                ScenarioChapterMenus.AddChapterMenus(characterCreationManager);

                if (Services.TaomBridge.IsLoaded)
            {
                CSLogger.Info("  Adding CareerMenu (the conversion offers careers)...");
                CareerMenu.AddCareerMenu(characterCreationManager);
            }

            CsoStartMenu.AddMenu(characterCreationManager);

            CSLogger.Info("  Adding GearCustomizationMenu...");
                GearCustomizationMenu.AddGearCustomizationMenu(characterCreationManager);

                CSLogger.Info("  Adding ProvisionsMenu...");
                ProvisionsMenu.AddProvisionsMenu(characterCreationManager);

                AsoxMenu.AddAsoxMenu(characterCreationManager);

                CSLogger.Info("  Adding FleetMenu...");
                FleetMenu.AddFleetMenu(characterCreationManager);
                YoungerSiblingsMenu.AddYoungerSiblingsMenu(characterCreationManager);

                CSLogger.Info("  Adding ArmsMenu...");
                ArmsMenu.AddArmsMenu(characterCreationManager);

                CSLogger.Info("  Adding NameMenu and EpilogueMenu...");
                NameMenu.AddNameMenus(characterCreationManager);
                EpilogueMenu.AddEpilogueMenu(characterCreationManager);

                CSLogger.Info("  Adding Cultured Start's own menus...");
                CulturedStart.CulturedStartMenus.Register(characterCreationManager);

                CSLogger.Info("<<< END: InitializeContent [SUCCESS]");
            }
            catch (Exception ex)
            {
                CSLogger.Error("<<< END: InitializeContent [FAILED]", ex);
                throw;
            }
        }

        public void AfterInitializeContent(CharacterCreationManager characterCreationManager)
        {
            CSLogger.Info(">>> START: AfterInitializeContent");
            try
            {
                ReorderMenusToFront(characterCreationManager);
                CSLogger.Info("<<< END: AfterInitializeContent [SUCCESS]");
            }
            catch (Exception ex)
            {
                // Everything that can fail in the reorder fails before the menu list is
                // touched, so the cost of failing is that this mod's menus sit behind the
                // game's own rather than in front: messy, and playable. Rethrowing here
                // took character creation down over an ordering problem instead.
                CSLogger.Error(
                    "<<< END: AfterInitializeContent [FAILED] - the menus keep the game's own order.", ex);
            }
        }

        public void OnStageCompleted(CharacterCreationStageBase stage)
        {
            if (stage is CharacterCreationNarrativeStage)
            {
                var narrativeManager = (TaleWorlds.Core.GameStateManager.Current?.ActiveState
                    as CharacterCreationState)?.CharacterCreationManager;
                if (narrativeManager != null)
                {
                    CreationSession.Current.ResumeMenuId = narrativeManager.CurrentMenu?.StringId;
                    CulturedStart.CulturedStartMenus.DropAnswersOfOtherRoutes(narrativeManager);
                }

                EnsureBannerEditorStage();
                EnsureClanNamingStage();
                RestoreGameNamesForVanilla(narrativeManager);
                ShowEditorNamesOnTheGameScreens(narrativeManager);
                Services.Application.Steps.EquipmentStep.DressForTheRemainingScreens(CreationSession.Current);
            }

            KeepTypedName(stage);

            if (stage is CharacterCreationCultureStage)
            {
                CSLogger.Info(">>> START: OnStageCompleted (CultureStage)");
                try
                {
                    var state = TaleWorlds.Core.GameStateManager.Current?.ActiveState as CharacterCreationState;
                    var manager = state?.CharacterCreationManager;
                    if (manager != null)
                    {
                        CreationSession.Current.SelectedCulture =
                            manager.CharacterCreationContent.SelectedCulture;
                        // Walking forward again from the culture screen is a new walk of the
                        // narrative stage, which starts at its beginning
                        CreationSession.Current.ResumeMenuId = null;
                        RememberGameNames(manager);
                        CSLogger.Info($"  Culture captured: {CreationSession.Current.SelectedCulture?.StringId ?? "null"}");
                    }
                    else
                    {
                        CSLogger.Warn("  Could not capture culture: manager was null.");
                    }
                    CSLogger.Info("<<< END: OnStageCompleted (CultureStage) [SUCCESS]");
                }
                catch (Exception ex)
                {
                    CSLogger.Error("<<< END: OnStageCompleted (CultureStage) [FAILED]", ex);
                }
            }
        }

        /// <summary>
        ///     The Start Editor takes both names on its Identity tab, and the game asks for them
        ///     again on its clan naming and review screens, which every route but a Vanilla Start
        ///     shows. Those two screens open on the names the editor showed, so the player confirms
        ///     or changes their own choice instead of meeting a name they never picked.
        /// </summary>
        private static void ShowEditorNamesOnTheGameScreens(CharacterCreationManager? manager)
        {
            try
            {
                var session = CreationSession.Current;
                // Cultured Start Revamped asks both names on its own menus, so its screens open on them too
                if (manager == null || session.Mode is not (SetupMode.Custom or SetupMode.Revamped)) return;

                var content = manager.CharacterCreationContent;
                var editor = HeroNameGenerator.FirstNamePreview(session);
                var first = ReviewName.Choose(content.MainCharacterName, _shownFirstName, editor);
                if (first != editor) session.PlayerFirstName = first;
                if (first != null) content.SetMainCharacterName(first);
                _shownFirstName = first;

                var clan = HeroNameGenerator.ClanNamePreview(session);
                if (clan != null && Clan.PlayerClan != null)
                {
                    var name = HeroNameGenerator.AsText(clan);
                    Clan.PlayerClan.ChangeClanName(name, name);
                }

                CSLogger.Info($"Naming screens open on the editor's names: {first ?? "none"}, {clan ?? "none"}.");
            }
            catch (Exception ex)
            {
                CSLogger.Error("Showing the editor's names on the naming screens failed.", ex);
            }
        }

        /// <summary>
        ///     The game names the character and the clan when the culture is chosen. Those names
        ///     are kept, so a player who goes back from another route and chooses a Vanilla Start
        ///     gets them again instead of the names that route put on the game's screens.
        /// </summary>
        private static void RememberGameNames(CharacterCreationManager manager)
        {
            _shownFirstName = null;
            _namesChanged = false;
            _gameFirstName = manager.CharacterCreationContent.MainCharacterName;
            _gameClanName = Clan.PlayerClan?.Name;
            _gameClanInformalName = Clan.PlayerClan?.InformalName;
        }

        private static void RestoreGameNamesForVanilla(CharacterCreationManager? manager)
        {
            try
            {
                if (CreationSession.Current.Mode != SetupMode.Vanilla)
                {
                    _namesChanged = true;
                    return;
                }

                // Once per switch: a name typed on a Vanilla Start's own screens is the player's
                if (manager == null || !_namesChanged) return;
                _namesChanged = false;
                _shownFirstName = null;

                if (_gameFirstName != null) manager.CharacterCreationContent.SetMainCharacterName(_gameFirstName);
                if (_gameClanName != null) Clan.PlayerClan?.ChangeClanName(_gameClanName, _gameClanInformalName ?? _gameClanName);
                CSLogger.Info($"Vanilla Start: the game's own names are back: {_gameFirstName}, {_gameClanName}.");
            }
            catch (Exception ex)
            {
                CSLogger.Error("Putting the game's own names back for a Vanilla Start failed.", ex);
            }
        }

        private static string? _shownFirstName;
        private static string? _gameFirstName;
        private static TextObject? _gameClanName;
        private static TextObject? _gameClanInformalName;
        private static bool _namesChanged;

        /// <summary>
        ///     The name typed last is the one the campaign starts with: what the game's screens
        ///     took replaces the editor's answer, which NarrativeStep would otherwise write over it.
        /// </summary>
        private static void KeepTypedName(CharacterCreationStageBase stage)
        {
            try
            {
                var session = CreationSession.Current;
                if (session.Mode == SetupMode.Vanilla) return;

                if (stage is CharacterCreationClanNamingStage && Clan.PlayerClan?.Name != null)
                {
                    session.PlayerClanName = Clan.PlayerClan.Name.ToString();
                    CSLogger.Info($"Clan naming screen: {session.PlayerClanName}.");
                }
                else if (stage is CharacterCreationReviewStage && Hero.MainHero?.FirstName != null)
                {
                    session.PlayerFirstName = Hero.MainHero.FirstName.ToString();
                    CSLogger.Info($"Review screen: {session.PlayerFirstName}.");
                }
            }
            catch (Exception ex)
            {
                CSLogger.Error("Keeping the name typed on the game's screen failed.", ex);
            }
        }

        /// <summary>
        ///     The story campaign removes the clan naming stage along with the banner editor. It is
        ///     put back right after the banner editor, where a sandbox start has it, and taken out
        ///     again if the player goes back and chooses a Vanilla Start.
        /// </summary>
        private static void EnsureClanNamingStage()
        {
            try
            {
                var manager = (TaleWorlds.Core.GameStateManager.Current?.ActiveState
                    as CharacterCreationState)?.CharacterCreationManager;
                if (manager == null) return;

                var stages = AccessTools.Field(typeof(CharacterCreationManager), "_stages")
                    ?.GetValue(manager) as MBList<CharacterCreationStageBase>;
                if (stages == null)
                {
                    CSLogger.Warn("Clan naming stage: the stage list could not be read; left as is.");
                    return;
                }

                int existing = stages.FindIndex(s => s is CharacterCreationClanNamingStage);
                if (CreationSession.Current.Mode == SetupMode.Vanilla)
                {
                    if (existing >= 0 && ReferenceEquals(stages[existing], _addedClanNamingStage))
                    {
                        stages.RemoveAt(existing);
                        _addedClanNamingStage = null;
                        CSLogger.Info("Clan naming stage: removed for a Vanilla Start.");
                    }
                    return;
                }

                if (existing >= 0) return;

                // Never before the index NextStage has already moved to, or it would be skipped
                int at = Math.Min(stages.Count,
                    Math.Max(manager.GetIndexOfCurrentStage(), stages.FindIndex(IsBannerEditorStage) + 1));
                _addedClanNamingStage = new CharacterCreationClanNamingStage();
                stages.Insert(at, _addedClanNamingStage);
                CSLogger.Info($"Clan naming stage: added at {at} for {CreationSession.Current.Mode}.");
            }
            catch (Exception ex)
            {
                CSLogger.Error("Clan naming stage: adding it failed; creation goes on without it.", ex);
            }
        }

        /// <summary>
        ///     The story campaign removes the game's banner editor stage from character creation
        ///     and only offers it later, at the end of the training field chain this mod skips,
        ///     so a campaign start on a route of this mod never painted a banner. On Cultured
        ///     Start, Cultured Start Revamped and the Start Editor the stage is put back right
        ///     after the narrative stage, as a sandbox start has it. A Vanilla Start is left as
        ///     the game made it. Any stage already present whose type is a banner editor (the
        ///     game's own, or one an overhaul such as Banner Editor or Heraldry Studio puts in)
        ///     is kept and nothing is added, so an overhaul's editor is the one that opens; an
        ///     overhaul that redraws the game's stage draws the one put back here as well.
        /// </summary>
        private static void EnsureBannerEditorStage()
        {
            try
            {
                var manager = (TaleWorlds.Core.GameStateManager.Current?.ActiveState
                    as CharacterCreationState)?.CharacterCreationManager;
                if (manager == null) return;

                var stages = AccessTools.Field(typeof(CharacterCreationManager), "_stages")
                    ?.GetValue(manager) as MBList<CharacterCreationStageBase>;
                if (stages == null)
                {
                    CSLogger.Warn("Banner editor stage: the stage list could not be read; left as is.");
                    return;
                }

                // A stage put in during an earlier character creation belongs to another manager
                if (!ReferenceEquals(_addedBannerFor, manager))
                {
                    _addedBannerStage = null;
                    _addedBannerFor = manager;
                }

                int existing = stages.FindIndex(IsBannerEditorStage);
                bool vanilla = CreationSession.Current.Mode == SetupMode.Vanilla;

                if (vanilla)
                {
                    // A player who went back and chose a Vanilla Start gets the game's own
                    // stages again, so a stage this mod put in comes out
                    if (existing >= 0 && ReferenceEquals(stages[existing], _addedBannerStage))
                    {
                        stages.RemoveAt(existing);
                        _addedBannerStage = null;
                        CSLogger.Info("Banner editor stage: removed for a Vanilla Start.");
                    }
                    return;
                }

                if (existing >= 0) return;

                // NextStage has already moved the index past the narrative stage when this runs,
                // so the stage inserted at it is the one that opens next
                int at = Math.Max(0, Math.Min(manager.GetIndexOfCurrentStage(), stages.Count));
                _addedBannerStage = new CharacterCreationBannerEditorStage();
                stages.Insert(at, _addedBannerStage);
                CSLogger.Info($"Banner editor stage: added at {at} for {CreationSession.Current.Mode}.");
            }
            catch (Exception ex)
            {
                CSLogger.Error("Banner editor stage: adding it failed; creation goes on without it.", ex);
            }
        }

        private static bool IsBannerEditorStage(CharacterCreationStageBase stage)
        {
            if (stage is CharacterCreationBannerEditorStage) return true;
            var name = stage.GetType().Name;
            return name.IndexOf("BannerEditor", StringComparison.Ordinal) >= 0
                || name.IndexOf("Heraldry", StringComparison.Ordinal) >= 0;
        }

        // The stage this mod put in, if any. It is the game's own type, since the creation
        // screen finds a stage's view by its exact type, so the game's view, or an overhaul's
        // replacement of that view, draws it.
        private static CharacterCreationStageBase? _addedBannerStage;
        private static CharacterCreationStageBase? _addedClanNamingStage;
        private static CharacterCreationManager? _addedBannerFor;

        public void OnCharacterCreationFinalize(CharacterCreationManager characterCreationManager)
        {
            CSLogger.Info(">>> START: OnCharacterCreationFinalize");
            try
            {
                CreationSession.Current.SelectedCulture =
                    characterCreationManager.CharacterCreationContent.SelectedCulture;
                CSLogger.Info($"  Final culture: {CreationSession.Current.SelectedCulture?.StringId ?? "null"}");

                // Cleanup preview roster and clear every static holder so no menu
                // keeps a reference to the torn-down service
                _previewService?.Cleanup();
                _previewService = null;
                CharacterPreviewHelper.SetPreviewService(null);
                MeansMenu.SetPreviewService(null);
                ArmsMenu.SetPreviewService(null);
                GearCustomizationMenu.SetPreviewService(null);
                CulturedStart.CulturedStartMenus.SetPreviewService(null);

                CSLogger.Info("<<< END: OnCharacterCreationFinalize [SUCCESS]");
            }
            catch (Exception ex)
            {
                CSLogger.Error("<<< END: OnCharacterCreationFinalize [FAILED]", ex);
            }
        }

        private void ReorderMenusToFront(CharacterCreationManager manager)
        {
            CSLogger.Info(">>> START: ReorderMenusToFront");
            try
            {
                var narrativeMenusField = AccessTools.Field(typeof(CharacterCreationManager), "_narrativeMenus");
                if (narrativeMenusField == null)
                {
                    CSLogger.Error("  Could not find _narrativeMenus field via reflection.");
                    throw new InvalidOperationException("_narrativeMenus field not found.");
                }

                var narrativeMenus = narrativeMenusField.GetValue(manager) as MBList<NarrativeMenu>;
                if (narrativeMenus == null)
                {
                    CSLogger.Error("  _narrativeMenus value is null.");
                    throw new InvalidOperationException("_narrativeMenus is null.");
                }

                CSLogger.Info($"  Total menus before reorder: {narrativeMenus.Count}");

                var session = CreationSession.Current;
                CulturedStart.CulturedStartMenus.Activate(manager, session.Mode);

                // A vanilla start named on the game's own screen is exactly the promise
                // that this mod stays out of the way: leave the game's menus in front and
                // the stage runs as if the mod were not installed.
                if (session.RouteDecidedExternally && session.Mode == SetupMode.Vanilla)
                {
                    CSLogger.Info("  Advanced Starting Options chose a vanilla start; menus left untouched.");
                    CSLogger.Info("<<< END: ReorderMenusToFront [SKIPPED]");
                    return;
                }

                var ourMenus = new List<NarrativeMenu>();
                var otherMenus = new List<NarrativeMenu>();

                foreach (var menu in narrativeMenus)
                {
                    if (menu.StringId.StartsWith("cs_"))
                        ourMenus.Add(menu);
                    else
                        otherMenus.Add(menu);
                }

                // The route is already known, so the stage must open on that route's own
                // first menu rather than on the mode menu. The stage opens whatever sits
                // at index 0, which the flow's include predicates do not govern.
                if (session.RouteDecidedExternally)
                {
                    var firstId = CreationFlow.GetFirst(session);
                    var firstMenu = ourMenus.FirstOrDefault(m => m.StringId == firstId);
                    if (firstMenu != null)
                    {
                        ourMenus.Remove(firstMenu);
                        ourMenus.Insert(0, firstMenu);
                        CSLogger.Info($"  Route decided as {session.Mode}; the stage opens on {firstId}.");
                    }
                    else
                    {
                        CSLogger.Warn($"  Route decided as {session.Mode} but no menu matched '{firstId}'; " +
                                      "the mode menu still leads.");
                    }
                }

                CSLogger.Info($"  Our menus: {ourMenus.Count}, Vanilla menus: {otherMenus.Count}");

                narrativeMenus.Clear();
                foreach (var menu in ourMenus) narrativeMenus.Add(menu);
                foreach (var menu in otherMenus) narrativeMenus.Add(menu);

                CSLogger.Info($"  Reordered. Menu order:");
                for (int i = 0; i < Math.Min(narrativeMenus.Count, 30); i++)
                {
                    CSLogger.Debug($"    [{i}] {narrativeMenus[i].StringId}");
                }

                CSLogger.Info("<<< END: ReorderMenusToFront [SUCCESS]");
            }
            catch (Exception ex)
            {
                CSLogger.Error("<<< END: ReorderMenusToFront [FAILED]", ex);
                throw;
            }
        }
    }
}
