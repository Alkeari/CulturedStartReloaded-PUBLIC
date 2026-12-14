using System;
using System.Reflection;
using CulturedStartReloaded.Helpers;
using CulturedStartReloaded.Services;
using HarmonyLib;

namespace CulturedStartReloaded.Patches
{
    /// <summary>
    ///     MCM builds every preset folder through its file system service's GetOrCreateDirectory.
    ///     When that folder is this mod's, the path is pointed at ModSettings\Cultured Start Reloaded\MCM Presets\
    ///     (the shared settings and log layout). Other mods' folders are left alone. Without MCM nothing is patched.
    /// </summary>
    [HarmonyPatch]
    public static class McmPresetFolderPatch
    {
        private static MethodBase? Target() =>
            AccessTools.TypeByName("MCM.Internal.GameFeatures.FileSystemProvider") is { } t ? AccessTools.Method(t, "GetOrCreateDirectory") : null;

        public static bool Prepare() => Target() != null;

        public static MethodBase TargetMethod() => Target()!;

        public static void Postfix(object __result)
        {
            try
            {
                var prop = __result?.GetType().GetProperty("Path");
                var moved = PresetPath.Rewrite(prop?.GetValue(__result) as string);
                if (moved != null) prop!.SetValue(__result, moved);
            }
            catch (Exception ex)
            {
                CSLogger.Error("Could not point MCM presets at the mod's folder", ex);
            }
        }
    }
}
