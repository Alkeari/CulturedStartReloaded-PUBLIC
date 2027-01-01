using CulturedStartReloaded.Helpers;
using FluentAssertions;
using Xunit;

namespace CulturedStartReloaded.Tests
{
    public class AlternateStartPlanTests
    {
        [Fact]
        public void A_start_that_needs_a_realm_gets_the_one_picked() =>
            AlternateStartPlan.RealmToQueue(true, "empire").Should().Be("empire");

        [Theory]
        [InlineData(true, null)]
        [InlineData(true, "")]
        [InlineData(false, "empire")]
        public void Homeland_or_a_start_without_a_realm_queues_none(bool needs, string? picked) =>
            AlternateStartPlan.RealmToQueue(needs, picked).Should().BeNull();

        [Fact]
        public void Option_ids_share_the_prefix_the_panel_skips() =>
            AlternateStartPlan.StartOptionId("duke").Should().StartWith(AlternateStartPlan.OptionPrefix)
                .And.Be("cs_alt_start_duke");
    }
}
