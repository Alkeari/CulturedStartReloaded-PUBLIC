using System.Collections.Generic;
using CulturedStartReloaded.Helpers;
using FluentAssertions;
using Xunit;

namespace CulturedStartReloaded.Tests
{
    public class PointBudgetTests
    {
        private static PointBudget Budget(int cap = 20) => new(new Dictionary<PointBuyItem, int>
        {
            [PointBuyItem.Gold] = cap, [PointBuyItem.Troops] = cap, [PointBuyItem.GearTier] = 2,
            [PointBuyItem.Companion] = 3, [PointBuyItem.Influence] = cap, [PointBuyItem.Workshop] = 0,
        });

        [Fact]
        public void A_new_budget_holds_the_starting_points()
        {
            Budget().Left.Should().Be(PointBudget.StartingPoints);
        }

        [Fact]
        public void Buying_spends_the_items_cost_and_selling_returns_it()
        {
            var b = Budget();
            b.Buy(PointBuyItem.GearTier).Should().BeTrue();
            b.Left.Should().Be(PointBudget.StartingPoints - 3);
            b.Sell(PointBuyItem.GearTier).Should().BeTrue();
            b.Left.Should().Be(PointBudget.StartingPoints);
        }

        [Fact]
        public void Nothing_is_bought_past_the_points_left()
        {
            var b = Budget();
            while (b.Buy(PointBuyItem.Gold)) { }
            b.Left.Should().Be(0);
            b.CanBuy(PointBuyItem.Troops).Should().BeFalse();
        }

        [Fact]
        public void Nothing_is_bought_past_the_games_cap()
        {
            var b = Budget();
            b.Buy(PointBuyItem.GearTier).Should().BeTrue();
            b.Buy(PointBuyItem.GearTier).Should().BeTrue();
            b.Buy(PointBuyItem.GearTier).Should().BeFalse();
            b.CanBuy(PointBuyItem.Workshop).Should().BeFalse("a cap of 0 means not for sale");
        }

        [Fact]
        public void A_drawback_pays_points_back()
        {
            var b = Budget();
            b.Toggle(PointBuyDrawback.BloodFeud).Should().BeTrue();
            b.Left.Should().Be(PointBudget.StartingPoints + 3);
        }

        [Fact]
        public void A_drawback_cannot_be_dropped_while_its_points_are_spent()
        {
            var b = Budget();
            b.Toggle(PointBuyDrawback.WornGear);
            while (b.Buy(PointBuyItem.Gold)) { }
            b.Toggle(PointBuyDrawback.WornGear).Should().BeFalse();
            b.Has(PointBuyDrawback.WornGear).Should().BeTrue();
            b.Left.Should().BeGreaterOrEqualTo(0);
        }

        [Fact]
        public void A_cap_that_shrinks_gives_the_points_back()
        {
            var caps = new System.Collections.Generic.Dictionary<PointBuyItem, int> { [PointBuyItem.Troops] = 4 };
            var b = new PointBudget(caps);
            while (b.Buy(PointBuyItem.Troops)) { }
            b.TrimToCaps().Should().BeFalse("nothing is over its cap yet");

            caps[PointBuyItem.Troops] = 1;
            b.TrimToCaps().Should().BeTrue();
            b.Steps(PointBuyItem.Troops).Should().Be(1);
            b.Left.Should().Be(PointBudget.StartingPoints - 1);
        }

        [Fact]
        public void A_start_without_point_buy_reports_no_problem()
        {
            // A non-null answer here shows every other route's player a yellow failure message
            System.IO.File.ReadAllText(ModSource.Path("Services", "Application", "Steps", "PointBuyStep.cs"))
                .Should().Contain("Validate(StartContext context) => null;");
        }

        [Fact]
        public void Changing_the_route_keeps_point_buy_and_the_other_routes_apart()
        {
            var session = System.IO.File.ReadAllText(
                ModSource.Path("CharacterCreation", "Session", "CharacterCreationSession.cs"));
            session.Should().Contain("if (_mode == SetupMode.Narrative) Services.Application.PointBuyService.Leave(this);");
            session.Should().Contain("if (value == SetupMode.Narrative) Services.Application.PointBuyService.Enter(this);");
        }

        [Fact]
        public void Selling_nothing_does_nothing()
        {
            Budget().Sell(PointBuyItem.Troops).Should().BeFalse();
        }
    }
}
