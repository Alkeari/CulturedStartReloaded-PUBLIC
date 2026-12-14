using System;
using System.Collections.Generic;
using System.Linq;

namespace CulturedStartReloaded.Helpers
{
    public enum PointPool { Attribute, Focus, SkillLevel }

    /// <summary>What one option of a narrative menu grants, as the game's own menu declares it.</summary>
    public readonly struct OptionGrant
    {
        public OptionGrant(int attributePoints, int focusPoints, int skillLevels)
        {
            AttributePoints = attributePoints;
            FocusPoints = focusPoints;
            SkillLevels = skillLevels;
        }

        /// <summary>Attribute ranks, spent or unspent.</summary>
        public int AttributePoints { get; }

        /// <summary>Focus points in all, across every skill the option names, spent or unspent.</summary>
        public int FocusPoints { get; }

        /// <summary>Skill levels in all, across every skill the option names.</summary>
        public int SkillLevels { get; }
    }

    /// <summary>
    ///     The Point-Buy Start's three character pools: attribute points, focus points and skill
    ///     levels, each as large as the most a base game start reaches for that stat, one point a
    ///     rank or level. Pure: the grants are read from the running game's menus elsewhere, and
    ///     the tests hold the vanilla figures against them.
    /// </summary>
    public sealed class CharacterPoints
    {
        /// <summary>Only for when the game's menus cannot be read, and logged when used.</summary>
        public static readonly CharacterPoints VanillaFallback = new(9, 18, 100);

        /// <summary>The age menu's largest grant, for a story campaign, which has no age menu.</summary>
        public static readonly OptionGrant VanillaAge = new(4, 8, 0);

        public CharacterPoints(int attributes, int focus, int skillLevels)
        {
            Attributes = Math.Max(0, attributes);
            Focus = Math.Max(0, focus);
            SkillLevels = Math.Max(0, skillLevels);
        }

        public int Attributes { get; }
        public int Focus { get; }
        public int SkillLevels { get; }

        public int Total(PointPool pool) => pool switch
        {
            PointPool.Attribute => Attributes,
            PointPool.Focus => Focus,
            _ => SkillLevels
        };

        /// <summary>
        ///     Each menu adds the largest grant any one of its options gives, for each pool on its
        ///     own; a menu with no options adds nothing.
        /// </summary>
        public static CharacterPoints FromMenus(IEnumerable<IReadOnlyList<OptionGrant>> menus)
        {
            int attributes = 0, focus = 0, levels = 0;
            foreach (var options in menus)
            {
                if (options == null || options.Count == 0) continue;
                attributes += options.Max(o => o.AttributePoints);
                focus += options.Max(o => o.FocusPoints);
                levels += options.Max(o => o.SkillLevels);
            }

            return new CharacterPoints(attributes, focus, levels);
        }

        /// <summary>Ranks, levels or focus held above the floor, summed over every stat of a pool.</summary>
        public static int Spent(IEnumerable<(int floor, int value)> stats) =>
            stats.Sum(s => Math.Max(0, s.value - s.floor));

        public static int Left(int total, int spent) => Math.Max(0, total - spent);

        /// <summary>
        ///     The highest a stat can be set to: where it stands now plus what is left in its pool,
        ///     never past the game's cap for it and never below its floor.
        /// </summary>
        public static int MaxFor(int floor, int current, int cap, int left) =>
            Math.Max(floor, Math.Min(cap, Math.Max(floor, current) + Math.Max(0, left)));

        /// <summary>A wanted value held between the stat's floor and what its pool lets it reach.</summary>
        public static int Clamp(int wanted, int floor, int current, int cap, int left) =>
            Math.Max(floor, Math.Min(wanted, MaxFor(floor, current, cap, left)));
    }
}
