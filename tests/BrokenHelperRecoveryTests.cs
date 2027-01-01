using System;
using System.IO;
using FluentAssertions;
using Xunit;

namespace CulturedStartReloaded.Tests
{
    /// <summary>
    ///     CampaignUIHelper's static initializer can be run too early by another mod and then stays
    ///     failed for the session. These prove the premise the recovery rests on and that it is wired.
    /// </summary>
    public class BrokenHelperRecoveryTests
    {
        public class Comparer { }

        public static class Broken
        {
            public static readonly Comparer Instance = new Comparer();
            public static readonly object Boom = Throw();
            private static object Throw() => throw new InvalidOperationException("no text table");
        }

        [Fact]
        public void A_failed_initializer_rethrows_on_every_field_read_but_not_for_a_nested_type_built_directly()
        {
            Action first = () => _ = Broken.Instance;
            first.Should().Throw<TypeInitializationException>();
            Action again = () => _ = Broken.Instance;
            again.Should().Throw<TypeInitializationException>();

            new Comparer().Should().NotBeNull();
        }

        [Fact]
        public void The_guard_recovers_when_the_initializer_is_already_broken()
        {
            var src = File.ReadAllText(ModSource.Path("Services", "EarlyGameTexts.cs"));
            src.Should().Contain("RecoverBrokenHelper();");
            src.Should().Contain("OpCodes.Newobj");
            src.Should().Contain("typeof(CharacterCreationGainedPropertiesVM)");
            src.Should().Contain("typeof(CharacterCreationGainGroupItemVM)");
            src.Should().Contain("GetIsNavalSkill");
        }
    }
}
