using System;
using System.IO;
using System.Linq;
using TaleWorlds.Library;

namespace CulturedStartReloaded.Services
{
    /// <summary>
    ///     the shared settings and log layout: every file this mod writes lives under the running install's
    ///     UserData\Documents\Configs, settings in ModSettings\&lt;Mod Name&gt; and logs in
    ///     ModLogs\&lt;Mod Name&gt;. The install comes from the game, never from a typed path.
    /// </summary>
    public static class ModPaths
    {
        public const string ModName = "Cultured Start Reloaded";
        private const int KeepLogs = 5;

        private static string? _gameConfigs;

        /// <summary>
        ///     The Configs folder the game and MCM themselves use, on every install: Documents\Mount and Blade
        ///     II Bannerlord\Configs on Steam, GOG and Epic, and the instance's own on a BEM instance.
        ///     Falls back to the install's UserData\Documents\Configs when the game's path API cannot be read.
        /// </summary>
        public static string? Configs()
        {
            try
            {
                return GameConfigs() ?? LegacyConfigs();
            }
            catch
            {
                return null;
            }
        }

        /// <summary>Where 4.1.2 to 4.1.4 wrote, under the install, whether or not the game uses it.</summary>
        public static string LegacyConfigs()
        {
            return Path.Combine(InstallRoot(), "UserData", "Documents", "Configs");
        }

        /// <summary>
        ///     The game's own Configs folder, read through its path API by name so no version of the game
        ///     changes what this assembly binds.
        /// </summary>
        public static string? GameConfigs()
        {
            if (_gameConfigs != null) return _gameConfigs;
            try
            {
                var library = typeof(BasePath).Assembly;
                var helper = library.GetType("TaleWorlds.Library.Common")?
                    .GetProperty("PlatformFileHelper", System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Static)?.GetValue(null, null);
                var pathType = library.GetType("TaleWorlds.Library.PlatformFilePath");
                if (helper == null || pathType == null) return null;

                System.Reflection.Assembly? engine = null;
                foreach (var a in AppDomain.CurrentDomain.GetAssemblies())
                    if (a.GetName().Name == "TaleWorlds.Engine") { engine = a; break; }
                var directory = engine?.GetType("TaleWorlds.Engine.EngineFilePaths")?
                    .GetProperty("ConfigsPath", System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Static)?.GetValue(null, null);
                if (directory == null) return null;

                var file = Activator.CreateInstance(pathType, directory, "x");
                var full = (library.GetType("TaleWorlds.Library.IPlatformFileHelper") ?? helper.GetType()).GetMethod("GetFileFullPath", new[] { pathType })?.Invoke(helper, new[] { file }) as string;
                var dir = string.IsNullOrEmpty(full) ? null : Path.GetDirectoryName(full);
                return string.IsNullOrEmpty(dir) ? null : (_gameConfigs = dir);
            }
            catch
            {
                return null;
            }
        }

        /// <summary>
        ///     The folder that holds UserData: in a BEM instance that is the instance root, not its Game folder.
        /// </summary>
        public static string InstallRoot()
        {
            try
            {
#pragma warning disable SYSLIB0012
                var asm = typeof(ModPaths).Assembly;
                var location = asm.Location;
                if (string.IsNullOrEmpty(location)) location = new Uri(asm.CodeBase ?? "").LocalPath;
#pragma warning restore SYSLIB0012

                var dir = new DirectoryInfo(Path.GetDirectoryName(location)!);
                while (dir != null && !dir.Name.Equals("Modules", StringComparison.OrdinalIgnoreCase)) dir = dir.Parent;
                var game = dir?.Parent;
                if (game != null)
                {
                    var parent = game.Parent;
                    if (parent != null && Directory.Exists(Path.Combine(parent.FullName, "UserData"))) return parent.FullName;
                    return game.FullName;
                }
            }
            catch
            {
                // Fall back to the game's own base path.
            }

            return Path.GetFullPath(BasePath.Name);
        }

        public static string? SettingsFolder()
        {
            var configs = Configs();
            return configs == null ? null : Path.Combine(configs, "ModSettings", ModName);
        }

        public static string? LogsFolder()
        {
            var configs = Configs();
            return configs == null ? null : Path.Combine(configs, "ModLogs", ModName);
        }

        /// <summary>
        ///     Starts this launch's log file and deletes all but the newest five.
        /// </summary>
        public static string? StartLog()
        {
            try
            {
                var folder = LogsFolder();
                if (folder == null) return null;

                Directory.CreateDirectory(folder);
                var now = DateTime.Now;
                var path = Path.Combine(folder, $"{now:yyyyMMdd} - {now:HHmmss} - {ModName}.log");
                using (File.Open(path, FileMode.OpenOrCreate, FileAccess.Write, FileShare.ReadWrite)) { }

                var old = Directory.GetFiles(folder, "* - " + ModName + ".log")
                    .OrderByDescending(f => Path.GetFileName(f), StringComparer.Ordinal)
                    .Skip(KeepLogs);
                foreach (var file in old)
                {
                    try { File.Delete(file); } catch { /* in use by another launch */ }
                }

                return path;
            }
            catch
            {
                return null;
            }
        }

        /// <summary>
        ///     Moves a user's file or folder from where an earlier version kept it, once,
        ///     and never over something already at the new place.
        /// </summary>
        public static void MoveOver(string oldPath, string newPath)
        {
            try
            {
                if (Path.GetFullPath(oldPath).Equals(Path.GetFullPath(newPath), StringComparison.OrdinalIgnoreCase)) return;

                if (Directory.Exists(oldPath))
                {
                    Directory.CreateDirectory(newPath);
                    foreach (var file in Directory.GetFiles(oldPath, "*", SearchOption.AllDirectories))
                    {
                        var target = Path.Combine(newPath, file.Substring(oldPath.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar).Length + 1));
                        if (File.Exists(target)) continue;
                        Directory.CreateDirectory(Path.GetDirectoryName(target)!);
                        File.Copy(file, target);
                        File.Delete(file);
                    }

                    if (!Directory.EnumerateFileSystemEntries(oldPath, "*", SearchOption.AllDirectories).Any(e => File.Exists(e)))
                        Directory.Delete(oldPath, true);
                }
                else if (File.Exists(oldPath) && !File.Exists(newPath))
                {
                    Directory.CreateDirectory(Path.GetDirectoryName(newPath)!);
                    File.Copy(oldPath, newPath);
                    File.Delete(oldPath);
                }
            }
            catch
            {
                // Leave the old copy where it is; the next launch tries again.
            }
        }

        /// <summary>
        ///     Where earlier versions kept their own files (Documents, outside the install).
        /// </summary>
        public static string OldFolder()
        {
            var docs = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
            return Path.Combine(docs, "Mount and Blade II Bannerlord", "Configs", "CulturedStartReloaded");
        }
    }
}
