using System.Collections.Generic;
using CulturedStartReloaded.Helpers;
using FluentAssertions;
using Xunit;

namespace CulturedStartReloaded.Tests
{
    public class CharacterPointsTests
    {
        // Vanilla v1.5.7: five menus, each option 1 attribute rank and 10 levels and 1 focus on two skills;
        // the age menu's best option leaves 4 attribute and 8 focus points unspent
        private static List<IReadOnlyList<OptionGrant>> VanillaMenus()
        {
            var menus = new List<IReadOnlyList<OptionGrant>>();
            for (int i = 0; i < 5; i++)
                menus.Add(new[] { new OptionGrant(1, 2, 20), new OptionGrant(1, 2, 20) });
            menus.Add(new[] { new OptionGrant(1, 2, 0), new OptionGrant(2, 4, 0), new OptionGrant(3, 6, 0), new OptionGrant(4, 8, 0) });
            return menus;
        }

        [Fact]
        public void Vanillas_menus_give_nine_attribute_points_eighteen_focus_and_a_hundred_levels()
        {
            var pools = CharacterPoints.FromMenus(VanillaMenus());
            pools.Attributes.Should().Be(9);
            pools.Focus.Should().Be(18);
            pools.SkillLevels.Should().Be(100);
        }

        [Fact]
        public void A_menu_adds_the_best_option_never_the_sum()
        {
            var pools = CharacterPoints.FromMenus(new[]
            {
                (IReadOnlyList<OptionGrant>)new[] { new OptionGrant(1, 0, 0), new OptionGrant(3, 0, 0) }
            });
            pools.Attributes.Should().Be(3);
        }

        [Fact]
        public void A_changed_menu_rescales_the_pools()
        {
            var menus = VanillaMenus();
            menus.Add(new[] { new OptionGrant(2, 4, 30) });
            var pools = CharacterPoints.FromMenus(menus);
            pools.Attributes.Should().Be(11);
            pools.Focus.Should().Be(22);
            pools.SkillLevels.Should().Be(130);
        }

        [Fact]
        public void The_fallback_is_the_vanilla_figures()
        {
            CharacterPoints.VanillaFallback.Attributes.Should().Be(9);
            CharacterPoints.VanillaFallback.Focus.Should().Be(18);
            CharacterPoints.VanillaFallback.SkillLevels.Should().Be(100);
        }

        [Fact]
        public void A_story_campaign_without_the_age_menu_gives_the_same_pools()
        {
            var menus = VanillaMenus();
            menus[menus.Count - 1] = new[] { CharacterPoints.VanillaAge };
            var pools = CharacterPoints.FromMenus(menus);
            pools.Attributes.Should().Be(9);
            pools.Focus.Should().Be(18);
            pools.SkillLevels.Should().Be(100);
        }

        [Fact]
        public void Only_what_stands_above_the_floor_is_spent()
        {
            CharacterPoints.Spent(new[] { (2, 5), (2, 2), (2, 1) }).Should().Be(3);
        }

        [Fact]
        public void A_stat_reaches_its_pool_cap_or_floor_and_no_further()
        {
            CharacterPoints.MaxFor(2, 2, 10, 3).Should().Be(5);
            CharacterPoints.MaxFor(2, 4, 10, 0).Should().Be(4);
            CharacterPoints.MaxFor(2, 4, 5, 9).Should().Be(5);
            CharacterPoints.Clamp(0, 2, 4, 10, 3).Should().Be(2);
            CharacterPoints.Clamp(9, 2, 4, 10, 3).Should().Be(7);
        }

        [Fact]
        public void Nothing_left_is_never_negative()
        {
            CharacterPoints.Left(9, 12).Should().Be(0);
        }
    }
}
