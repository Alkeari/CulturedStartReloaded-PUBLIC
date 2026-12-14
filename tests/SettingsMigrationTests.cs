using System;
using System.IO;
using CulturedStartReloaded.Helpers;
using FluentAssertions;
using Xunit;

namespace CulturedStartReloaded.Tests
{
    public class SettingsMigrationTests : IDisposable
    {
        private readonly string _docs = Path.Combine(Path.GetTempPath(), "csr-mig-" + Guid.NewGuid().ToString("N"));
        private string Settings => Path.Combine(_docs, "Configs", "ModSettings");

        public void Dispose() { try { Directory.Delete(_docs, true); } catch { } }

        private string Put(string rel, string text)
        {
            var p = Path.Combine(Settings, rel);
            Directory.CreateDirectory(Path.GetDirectoryName(p)!);
            File.WriteAllText(p, text);
            return p;
        }

        [Fact]
        public void OldSettingsMoveToTheModFolder()
        {
            Put(@"Global\CulturedStartReloaded\CulturedStartReloaded.json", "old");
            SettingsMigration.Move(_docs);
            File.ReadAllText(Path.Combine(Settings, "Cultured Start Reloaded", "CulturedStartReloaded.json")).Should().Be("old");
            Directory.Exists(Path.Combine(Settings, "Global", "CulturedStartReloaded")).Should().BeFalse();
        }

        [Fact]
        public void OldStartEditorPresetsMoveAtStartWithoutTheEditorOpening()
        {
            var old = Path.Combine(_docs, "Configs", "CulturedStartReloaded", "Presets", "BLANK SLATE.json");
            Directory.CreateDirectory(Path.GetDirectoryName(old)!);
            File.WriteAllText(old, "e");
            SettingsMigration.Move(_docs);
            File.ReadAllText(Path.Combine(Settings, "Cultured Start Reloaded", "Presets", "BLANK SLATE.json")).Should().Be("e");
            Directory.Exists(Path.Combine(_docs, "Configs", "CulturedStartReloaded")).Should().BeFalse();
        }

        [Fact]
        public void AnOldPresetWhoseNameIsTakenIsKeptBesideTheNewOne()
        {
            var old = Path.Combine(_docs, "Configs", "CulturedStartReloaded", "Presets", "A.json");
            Directory.CreateDirectory(Path.GetDirectoryName(old)!);
            File.WriteAllText(old, "old");
            Put(@"Cultured Start Reloaded\Presets\A.json", "new");
            SettingsMigration.Move(_docs);
            var dir = Path.Combine(Settings, "Cultured Start Reloaded", "Presets");
            File.ReadAllText(Path.Combine(dir, "A.json")).Should().Be("new");
            File.ReadAllText(Path.Combine(dir, "A (old).json")).Should().Be("old");
        }

        [Fact]
        public void OldMcmPresetsMoveToTheMcmPresetsFolderNotTheEditorPresets()
        {
            Put(@"Presets\CulturedStartReloaded\mine.json", "p");
            SettingsMigration.Move(_docs);
            File.Exists(Path.Combine(Settings, "Cultured Start Reloaded", "MCM Presets", "mine.json")).Should().BeTrue();
            File.Exists(Path.Combine(Settings, "Cultured Start Reloaded", "Presets", "mine.json")).Should().BeFalse();
            Directory.Exists(Path.Combine(Settings, "Presets", "CulturedStartReloaded")).Should().BeFalse();
        }

        [Fact]
        public void AnExistingDestinationFileIsNeverOverwritten()
        {
            Put(@"Global\CulturedStartReloaded\a.json", "old");
            Put(@"Cultured Start Reloaded\a.json", "new");
            SettingsMigration.Move(_docs);
            File.ReadAllText(Path.Combine(Settings, "Cultured Start Reloaded", "a.json")).Should().Be("new");
        }

        [Fact]
        public void TheEditorsOwnPresetsAreLeftWhereTheyAre()
        {
            var own = Put(@"Cultured Start Reloaded\Presets\setup.json", "s");
            Put(@"Global\CulturedStartReloaded\a.json", "old");
            SettingsMigration.Move(_docs);
            File.ReadAllText(own).Should().Be("s");
        }

        [Fact]
        public void MissingOldFoldersAreNoOpAndNeverThrow()
        {
            var errors = 0;
            SettingsMigration.Move(_docs, (_, _) => errors++);
            SettingsMigration.Move(Path.Combine(_docs, "does", "not", "exist"), (_, _) => errors++);
            errors.Should().Be(0);
            Directory.Exists(Path.Combine(Settings, "Cultured Start Reloaded")).Should().BeFalse();
        }

        [Fact]
        public void SubfoldersOfTheOldFolderAreKept()
        {
            Put(@"Global\CulturedStartReloaded\Sub\a.json", "deep");
            SettingsMigration.Move(_docs);
            File.ReadAllText(Path.Combine(Settings, "Cultured Start Reloaded", "Sub", "a.json")).Should().Be("deep");
        }

        [Fact]
        public void OtherModsFoldersAreUntouched()
        {
            var other = Put(@"Global\OtherMod\x.json", "x");
            SettingsMigration.Move(_docs);
            File.Exists(other).Should().BeTrue();
        }

        [Fact]
        public void ASecondRunChangesNothing()
        {
            Put(@"Global\CulturedStartReloaded\a.json", "old");
            SettingsMigration.Move(_docs);
            SettingsMigration.Move(_docs);
            File.ReadAllText(Path.Combine(Settings, "Cultured Start Reloaded", "a.json")).Should().Be("old");
        }

        [Fact]
        public void StrayFilesMoveIntoTheRealConfigsWithoutOverwriting()
        {
            var stray = Path.Combine(_docs, "stray");
            var real = Path.Combine(_docs, "real");
            Directory.CreateDirectory(Path.Combine(stray, "ModSettings", "Cultured Start Reloaded", "Presets"));
            Directory.CreateDirectory(Path.Combine(stray, "ModLogs", "Cultured Start Reloaded"));
            Directory.CreateDirectory(Path.Combine(real, "ModSettings", "Cultured Start Reloaded"));
            File.WriteAllText(Path.Combine(stray, "ModSettings", "Cultured Start Reloaded", "a.json"), "stray");
            File.WriteAllText(Path.Combine(stray, "ModSettings", "Cultured Start Reloaded", "b.json"), "stray-b");
            File.WriteAllText(Path.Combine(stray, "ModSettings", "Cultured Start Reloaded", "Presets", "p.json"), "preset");
            File.WriteAllText(Path.Combine(stray, "ModLogs", "Cultured Start Reloaded", "x.log"), "log");
            File.WriteAllText(Path.Combine(real, "ModSettings", "Cultured Start Reloaded", "a.json"), "real");

            SettingsMigration.MoveStray(stray, real, "Cultured Start Reloaded");

            var s = Path.Combine(real, "ModSettings", "Cultured Start Reloaded");
            File.ReadAllText(Path.Combine(s, "a.json")).Should().Be("real");
            File.ReadAllText(Path.Combine(s, "b.json")).Should().Be("stray-b");
            File.ReadAllText(Path.Combine(s, "Presets", "p.json")).Should().Be("preset");
            File.ReadAllText(Path.Combine(real, "ModLogs", "Cultured Start Reloaded", "x.log")).Should().Be("log");
            File.Exists(Path.Combine(stray, "ModSettings", "Cultured Start Reloaded", "a.json")).Should().BeTrue("a differing stray file is kept");
            File.Exists(Path.Combine(stray, "ModSettings", "Cultured Start Reloaded", "b.json")).Should().BeFalse();
        }

        [Fact]
        public void AJunctionToTheSameFolderLosesNothing()
        {
            var real = Path.Combine(_docs, "real");
            var stray = Path.Combine(_docs, "stray");
            var file = Path.Combine(real, "ModSettings", "Cultured Start Reloaded", "a.json");
            Directory.CreateDirectory(Path.GetDirectoryName(file)!);
            File.WriteAllText(file, "keep");
            var p = System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo("cmd", $"/c mklink /J \"{stray}\" \"{real}\"") { CreateNoWindow = true, UseShellExecute = false });
            p!.WaitForExit();
            if (!Directory.Exists(stray)) return;
            SettingsMigration.MoveStray(stray, real, "Cultured Start Reloaded");
            File.ReadAllText(file).Should().Be("keep");
        }

        [Fact]
        public void SameFolderAndMissingStrayAreNoOps()
        {
            var real = Path.Combine(_docs, "real");
            Directory.CreateDirectory(Path.Combine(real, "ModSettings", "Cultured Start Reloaded"));
            File.WriteAllText(Path.Combine(real, "ModSettings", "Cultured Start Reloaded", "a.json"), "x");
            SettingsMigration.MoveStray(real, real, "Cultured Start Reloaded");
            SettingsMigration.MoveStray(Path.Combine(_docs, "nope"), real, "Cultured Start Reloaded");
            File.ReadAllText(Path.Combine(real, "ModSettings", "Cultured Start Reloaded", "a.json")).Should().Be("x");
        }
    }

    public class PresetPathTests
    {
        [Fact]
        public void OurPresetFolderMovesUnderTheModFolder() =>
            PresetPath.Rewrite(@"Configs\ModSettings\Presets\CulturedStartReloaded\").Should().Be(@"Configs\ModSettings\Cultured Start Reloaded\MCM Presets\");

        [Fact]
        public void OtherFoldersAreLeftAlone()
        {
            PresetPath.Rewrite(@"Configs\ModSettings\Presets\").Should().BeNull();
            PresetPath.Rewrite(@"Configs\ModSettings\Presets\SomeOtherMod\").Should().BeNull();
            PresetPath.Rewrite(@"Configs\ModSettings\Presets\XCulturedStartReloaded\").Should().BeNull();
            PresetPath.Rewrite(null).Should().BeNull();
        }
    }
}
