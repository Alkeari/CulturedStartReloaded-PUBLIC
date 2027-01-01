using CulturedStartReloaded.Helpers;
using FluentAssertions;
using Xunit;

namespace CulturedStartReloaded.Tests
{
    public class MercenaryHireTests
    {
        [Fact]
        public void HiresCheapestFirstWithinHalfTheGold() =>
            MercenaryHire.Pick(new[] { ("c", 3000), ("a", 1000), ("b", 2000) }, 6000).Should().Equal("a", "b");

        [Fact]
        public void HiresAtMostThree() =>
            MercenaryHire.Pick(new[] { ("a", 1), ("b", 1), ("c", 1), ("d", 1) }, 100).Should().HaveCount(3);

        [Fact]
        public void HiresNoneWhenPoorOrWageless() =>
            MercenaryHire.Pick(new[] { ("a", 0), ("b", 600) }, 1000).Should().BeEmpty();
    }
}
