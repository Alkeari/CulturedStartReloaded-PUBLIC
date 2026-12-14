using System.Linq;
using CulturedStartReloaded.Helpers;
using FluentAssertions;
using Xunit;

namespace CulturedStartReloaded.Tests
{
    public class RoleSplitTests
    {
        private static readonly int[] Targets = { 40, 35, 15, 10 };

        [Fact]
        public void The_shares_never_pass_the_total()
        {
            for (var n = 1; n <= 200; n++)
                RoleSplit.Counts(n, Targets).Sum().Should().BeLessOrEqualTo(n, $"for {n} troops");
        }

        [Fact]
        public void Seventeen_troops_split_without_an_extra()
        {
            RoleSplit.Counts(17, Targets).Sum().Should().BeLessOrEqualTo(17);
        }
    }
}
