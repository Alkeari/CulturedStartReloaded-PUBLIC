using System;
using FluentAssertions;
using CulturedStartReloaded.Helpers;
using Xunit;

namespace CulturedStartReloaded.Tests
{
    public class UpdateCheckTests
    {
        private static string File(params string[] versions) =>
            "{\"name\":\"Cultured Start Reloaded\",\"lines\":[" +
            string.Join(",", Array.ConvertAll(versions, v => "{\"gameVersion\":\"v1.2.12 to v1.5.2\",\"version\":\"" + v + "\"}")) +
            "]}";

        [Fact]
        public void A_newer_published_version_is_returned()
        {
            UpdateCheck.NewerVersion(new Version(1, 0, 0), File("1.1.0")).Should().Be(new Version(1, 1, 0));
        }

        [Fact]
        public void The_same_version_gives_no_notice()
        {
            UpdateCheck.NewerVersion(new Version(1, 0, 0, 0), File("1.0.0")).Should().BeNull();
        }

        [Fact]
        public void An_older_published_version_gives_no_notice()
        {
            UpdateCheck.NewerVersion(new Version(2, 0, 0), File("1.9.9")).Should().BeNull();
        }

        [Fact]
        public void The_newest_of_several_lines_is_compared()
        {
            UpdateCheck.NewerVersion(new Version(4, 0, 2), File("4.0.2", "4.0.3", "3.9.0")).Should().Be(new Version(4, 0, 3));
        }

        [Fact]
        public void A_v_prefix_and_a_two_part_version_are_read()
        {
            UpdateCheck.NewerVersion(new Version(1, 0, 0), File("v1.2")).Should().Be(new Version(1, 2, 0));
        }

        [Theory]
        [InlineData("")]
        [InlineData("not json")]
        [InlineData("{}")]
        [InlineData("{\"lines\":[{\"version\":\"soon\"}]}")]
        public void Unreadable_data_gives_no_notice(string json)
        {
            UpdateCheck.NewerVersion(new Version(1, 0, 0), json).Should().BeNull();
        }

        [Fact]
        public void The_live_index_shape_is_read()
        {
            var json = "{\"name\":\"Cultured Start Reloaded\",\"page\":\"https://alkeari.com/projects/cultured-start-reloaded/\",\"lines\":[{\"gameVersion\":\"v1.3.4 to v1.5.2\",\"loaders\":[],\"version\":\"4.0.2\",\"released\":\"2026-09-23\",\"stores\":[{\"store\":\"Nexus Mods\",\"url\":\"https://www.nexusmods.com/mountandblade2bannerlord/mods/10050\",\"version\":\"4.0.2\"}]}]}";
            UpdateCheck.NewerVersion(new Version(4, 0, 1), json).Should().Be(new Version(4, 0, 2));
        }
    }
}
