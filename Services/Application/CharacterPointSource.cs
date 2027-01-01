using System;
using System.Collections.Generic;
using System.Linq;
using CulturedStartReloaded.Helpers;
using HarmonyLib;
using TaleWorlds.CampaignSystem.CharacterCreationContent;
using TaleWorlds.Core;

namespace CulturedStartReloaded.Services.Application
{
    /// <summary>
    ///     Reads the Point-Buy Start's three character pools off the running game: what each option
    ///     of the game's own narrative menus grants, so an overhaul that changes those menus
    ///     rescales the pools. Falls back to the vanilla figures, with a log line, when they cannot
    ///     be read.
    /// </summary>
    public static class CharacterPointSource
    {
        // The game's own life menus and its age menu, in the order the player walks them
        private static readonly string[] MenuIds =
        {
            "narrative_parent_menu", "narrative_childhood_menu", "narrative_education_menu",
            "narrative_youth_menu", "narrative_adulthood_menu", AgeMenuId
        };

        private const string AgeMenuId = "narrative_age_selection_menu";

        public static CharacterPoints Read()
        {
            try
            {
                var manager = (GameStateManager.Current?.ActiveState as CharacterCreationState)?.CharacterCreationManager;
                return Read(manager);
            }
            catch (Exception ex)
            {
                return Fallback($"the creation state would not answer ({ex.GetType().Name})");
            }
        }

        public static CharacterPoints Read(CharacterCreationManager? manager)
        {
            if (manager == null) return Fallback("no character creation is running");

            var getter = AccessTools.Field(typeof(NarrativeMenuOption), "_getNarrativeMenuOptionArgs");
            if (getter == null) return Fallback("the menu options no longer keep their args delegate");

            var menus = new List<IReadOnlyList<OptionGrant>>();
            foreach (var id in MenuIds)
            {
                var menu = manager.GetNarrativeMenuWithId(id);
                if (menu == null && id == AgeMenuId)
                {
                    // Story Mode deletes this menu; the pools stay as large as a sandbox start's
                    menus.Add(new[] { CharacterPoints.VanillaAge });
                    continue;
                }

                if (menu == null) return Fallback($"the menu {id} is not there");

                var grants = new List<OptionGrant>();
                foreach (var option in menu.CharacterCreationMenuOptions)
                {
                    var grant = GrantOf(getter, option);
                    if (grant != null) grants.Add(grant.Value);
                }

                if (grants.Count == 0) return Fallback($"no option of {id} could be read");
                menus.Add(grants);
            }

            var pools = CharacterPoints.FromMenus(menus);
            CSLogger.Info($"CharacterPointSource: the game's menus give {pools.Attributes} attribute points, " +
                          $"{pools.Focus} focus points and {pools.SkillLevels} skill levels.");
            return pools;
        }

        private static OptionGrant? GrantOf(System.Reflection.FieldInfo getter, NarrativeMenuOption option)
        {
            try
            {
                var args = new NarrativeMenuOptionArgs();
                (getter.GetValue(option) as Delegate)?.DynamicInvoke(args);

                int skills = args.AffectedSkills?.Count ?? 0;
                int attributes = Int(args, "AttributeLevelToAdd") + Int(args, "UnspentAttributeToAdd");
                int focus = Int(args, "FocusToAdd") * skills + Int(args, "UnspentFocusToAdd");
                return new OptionGrant(attributes, focus, args.SkillLevelToAdd * skills);
            }
            catch (Exception ex)
            {
                CSLogger.Warn($"CharacterPointSource: option {option.StringId} would not read ({ex.GetType().Name}).");
                return null;
            }
        }

        private static int Int(object target, string property)
        {
            var info = AccessTools.Property(target.GetType(), property);
            return info?.GetValue(target) is int value ? value : 0;
        }

        private static CharacterPoints Fallback(string why)
        {
            CSLogger.Warn($"CharacterPointSource: {why}; the pools use the vanilla figures.");
            return CharacterPoints.VanillaFallback;
        }
    }
}
