using System;
using System.Collections.Generic;
using System.Linq;
using CulturedStartReloaded.CharacterCreation.Catalog;
using CulturedStartReloaded.CharacterCreation.Flow;
using CulturedStartReloaded.CharacterCreation.Session;
using CulturedStartReloaded.Services;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.CharacterDevelopment;
using TaleWorlds.CampaignSystem.Extensions;
using TaleWorlds.CampaignSystem.CharacterCreationContent;
using TaleWorlds.Core;
using TaleWorlds.Localization;

namespace CulturedStartReloaded.CharacterCreation.Menus
{
    /// <summary>
    ///     Story Start's scenes. The start is already chosen when these open, so menu
    ///     <c>cs_story_N</c> shows the Nth scene of that start's story, and each answer
    ///     states on the panel exactly what it gives before it is picked.
    /// </summary>
    public static class StoryMenus
    {
        public const int MaxScenes = 8;

        public static void AddStoryMenus(CharacterCreationManager manager)
        {
            for (int index = 0; index < MaxScenes; index++)
                manager.AddNewMenu(Build(index));
        }

        /// <summary>The scene this run shows at <paramref name="index"/>, or null.</summary>
        public static StoryScene? SceneAt(int index)
        {
            var session = CreationSession.Current;
            if (session == null) return null;
            var scenes = StoryCatalog.For((int)session.SelectedStartType, NavalDLCService.IsNavalDLCLoaded());
            return index < scenes.Count ? scenes[index] : null;
        }

        private static NarrativeMenu Build(int index)
        {
            string id = "cs_story_" + index;
            var title = new TextObject("{=!}{TITLE}");
            var prompt = new TextObject("{=!}{PROMPT}");
            title.SetTextVariable("TITLE", string.Empty);
            prompt.SetTextVariable("PROMPT", string.Empty);

            var menu = new NarrativeMenu(id, CreationFlow.DeclaredPrevious(id), CreationFlow.DeclaredNext(id),
                title, prompt, CharacterPreviewHelper.CreatePlayerCharacter(), GetPlayerCharacterArgs);

            // Every answer any start can meet at this index; each shows only where it is this run's scene
            var answers = StoryCatalog.All
                .SelectMany(s => s.Answers)
                .GroupBy(a => a.Id)
                .Select(g => g.First());

            foreach (var answer in answers)
            {
                var captured = answer;
                var prose = new TextObject(captured.Prose);
                menu.AddNarrativeMenuOption(new NarrativeMenuOption(
                    captured.Id,
                    new TextObject(captured.Title),
                    prose,
                    // Grants are applied once, by the pipeline, from the recorded answers
                    args => { },
                    MenuText.Live(prose, _ =>
                    {
                        var scene = SceneAt(index);
                        title.SetTextVariable("TITLE", scene == null ? string.Empty : new TextObject(scene.Title).ToString());
                        prompt.SetTextVariable("PROMPT", scene == null ? string.Empty : new TextObject(scene.Prompt).ToString());
                    }, () => SceneAt(index)?.Answers.Any(a => a.Id == captured.Id) == true),
                    m => CreationSession.Current.StoryAnswers[index] = captured.Id,
                    m => { }
                ));
                ChoiceEffects.Declare(captured.Id, () => Lines(captured));
            }

            return menu;
        }

        /// <summary>One panel line per grant, in the order the answer lists them.</summary>
        public static string Lines(StoryAnswer answer) =>
            ChoiceEffects.Stated(answer.Grants.Select(Line).ToArray());

        private static string Line(StoryGrant grant)
        {
            var text = new TextObject(grant.Kind switch
            {
                GrantKind.Skill => "{=CSR_Story_Skill}+{AMOUNT} {NAME} skill",
                GrantKind.Attribute => "{=CSR_Story_Attribute}+{AMOUNT} {NAME}",
                GrantKind.Focus => "{=CSR_Story_Focus}+{AMOUNT} focus in {NAME}",
                GrantKind.Trait => grant.Amount < 0 ? "{=CSR_Story_TraitDown}{AMOUNT} {NAME}" : "{=CSR_Story_Trait}+{AMOUNT} {NAME}",
                GrantKind.Gold => "{=CSR_Story_Gold}+{AMOUNT} denars",
                GrantKind.Troops => "{=CSR_Story_Troops}+{AMOUNT} troops",
                GrantKind.Relation => "{=CSR_Story_Relation}+{AMOUNT} relation with your realm's ruler",
                _ => "{=!}"
            });
            text.SetTextVariable("AMOUNT", grant.Amount);
            text.SetTextVariable("NAME", NameOf(grant));
            return text.ToString();
        }

        private static string NameOf(StoryGrant grant)
        {
            try
            {
                switch (grant.Kind)
                {
                    case GrantKind.Skill:
                    case GrantKind.Focus:
                        return Skill(grant.Target)?.Name.ToString() ?? grant.Target ?? string.Empty;
                    case GrantKind.Attribute:
                        return Attribute(grant.Target)?.Name.ToString() ?? grant.Target ?? string.Empty;
                    case GrantKind.Trait:
                        return Trait(grant.Target)?.Name.ToString() ?? grant.Target ?? string.Empty;
                }
            }
            catch (Exception ex)
            {
                CSLogger.Error("StoryMenus: naming a grant failed.", ex);
            }

            return grant.Target ?? string.Empty;
        }

        public static SkillObject? Skill(string? id) =>
            Skills.All.FirstOrDefault(s => string.Equals(s.StringId, id, StringComparison.OrdinalIgnoreCase));

        public static CharacterAttribute? Attribute(string? id) =>
            Attributes.All.FirstOrDefault(a => string.Equals(a.StringId, id, StringComparison.OrdinalIgnoreCase));

        public static TraitObject? Trait(string? id) =>
            TraitObject.All.FirstOrDefault(t => string.Equals(t.StringId, id, StringComparison.OrdinalIgnoreCase));

        private static List<NarrativeMenuCharacterArgs> GetPlayerCharacterArgs(
            CultureObject? culture, string occupationType, CharacterCreationManager manager) =>
            CharacterPreviewHelper.GetPlayerCharacterArgs(culture, occupationType, manager);
    }
}
