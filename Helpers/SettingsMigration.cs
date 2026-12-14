using System;
using System.IO;
using System.Linq;

namespace CulturedStartReloaded.Helpers
{
    /// <summary>
    ///     Moves a player's MCM settings from the old CulturedStartReloaded folders to the one named
    ///     for the mod (the shared settings and log layout), once, before MCM reads them. Never overwrites a file already in
    ///     the new folder. No game types, so tests compile it in.
    /// </summary>
    public static class SettingsMigration
    {
        public const string OldFolder = PresetPath.SettingsId;

        private static void MoveFiles(string from, string to)
        {
            if (!Directory.Exists(from)) return;
            CopyMissing(from, to);
            Directory.Delete(from, true); // only reached when every copy succeeded
        }

        private static bool SameBytes(string a, string b)
        {
            var x = File.ReadAllBytes(a);
            var y = File.ReadAllBytes(b);
            if (x.Length != y.Length) return false;
            for (int i = 0; i < x.Length; i++) if (x[i] != y[i]) return false;
            return true;
        }

        private static void CopyMissing(string from, string to)
        {
            Directory.CreateDirectory(to);
            foreach (var file in Directory.GetFiles(from))
            {
                var target = Path.Combine(to, Path.GetFileName(file));
                if (!File.Exists(target)) { File.Copy(file, target); continue; }
                if (SameBytes(file, target)) continue;
                // A different file already holds the name: keep the old one beside it, never drop it
                var stem = Path.Combine(to, Path.GetFileNameWithoutExtension(file) + " (old)");
                var ext = Path.GetExtension(file);
                var kept = stem + ext;
                for (int n = 2; File.Exists(kept) && !SameBytes(file, kept); n++) kept = stem + " " + n + ext;
                if (!File.Exists(kept)) File.Copy(file, kept);
            }
            foreach (var dir in Directory.GetDirectories(from))
                CopyMissing(dir, Path.Combine(to, Path.GetFileName(dir)));
        }

        /// <summary>
        ///     Brings what an earlier release wrote under a stray Configs folder (ModSettings and ModLogs
        ///     named for the mod) into the game's real one. Copies only what is missing, deletes a stray
        ///     file only once an identical one is in place, and never touches the real folder's own files.
        /// </summary>
        public static void MoveStray(string strayConfigs, string realConfigs, string modName, Action<string, Exception>? onError = null)
        {
            try
            {
                var stray = Path.GetFullPath(strayConfigs).TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
                var real = Path.GetFullPath(realConfigs).TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
                if (stray.Equals(real, StringComparison.OrdinalIgnoreCase)) return;
                foreach (var kind in new[] { "ModSettings", "ModLogs" })
                    MoveMissing(Path.Combine(stray, kind, modName), Path.Combine(real, kind, modName));
            }
            catch (Exception ex)
            {
                onError?.Invoke("Could not move the settings from the old folder", ex);
            }
        }

        private static void MoveMissing(string from, string to)
        {
            if (!Directory.Exists(from)) return;
            foreach (var file in Directory.GetFiles(from, "*", SearchOption.AllDirectories))
            {
                var target = Path.Combine(to, file.Substring(from.Length + 1));
                Directory.CreateDirectory(Path.GetDirectoryName(target)!);
                // Delete a source only after this run copied it to a place that held nothing: when both
                // paths are one folder (a BEM junction) every target already exists and nothing goes.
                if (File.Exists(target)) continue;
                File.Copy(file, target);
                if (SameBytes(file, target)) File.Delete(file);
            }
            foreach (var dir in Directory.GetDirectories(from, "*", SearchOption.AllDirectories).OrderByDescending(d => d.Length))
                if (Directory.GetFileSystemEntries(dir).Length == 0) Directory.Delete(dir);
            if (Directory.GetFileSystemEntries(from).Length == 0) Directory.Delete(from);
        }

        /// <param name="documentsRoot">The folder that holds the game's Configs folder.</param>
        /// <param name="onError">Receives a failure; the move never throws into the game.</param>
        public static void Move(string documentsRoot, Action<string, Exception>? onError = null)
        {
            try
            {
                var settings = Path.Combine(documentsRoot, "Configs", "ModSettings");
                var to = Path.Combine(settings, PresetPath.ModName);
                MoveFiles(Path.Combine(settings, "Presets", OldFolder), Path.Combine(to, PresetPath.NewFolder));
                MoveFiles(Path.Combine(settings, "Global", OldFolder), to);
                // The Start Editor's own presets lived in Configs\CulturedStartReloaded\Presets and moved
                // only when the editor opened, so a player who never opens it kept the old folder.
                var oldRoot = Path.Combine(documentsRoot, "Configs", OldFolder);
                MoveFiles(Path.Combine(oldRoot, "Presets"), Path.Combine(to, "Presets"));
                if (Directory.Exists(oldRoot) && Directory.GetFileSystemEntries(oldRoot).Length == 0) Directory.Delete(oldRoot);
            }
            catch (Exception ex)
            {
                onError?.Invoke("Could not move the old settings folder", ex);
            }
        }
    }
}
