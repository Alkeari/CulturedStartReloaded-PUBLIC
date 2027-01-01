using CulturedStartReloaded.Helpers;
using FluentAssertions;
using Xunit;

namespace CulturedStartReloaded.Tests
{
    public class ReviewNameTests
    {
        [Theory]
        [InlineData("Random", null, "Editor", "Editor")]
        [InlineData("Editor", "Editor", "Editor", "Editor")]
        [InlineData("Typed", "Editor", "Editor", "Typed")]
        [InlineData("Typed", "Editor", "Changed", "Changed")]
        [InlineData("", "Editor", "Editor", "Editor")]
        public void The_name_typed_last_is_shown(string onScreen, string? lastShown, string editor, string expected)
        {
            ReviewName.Choose(onScreen, lastShown, editor).Should().Be(expected);
        }
    }
}
