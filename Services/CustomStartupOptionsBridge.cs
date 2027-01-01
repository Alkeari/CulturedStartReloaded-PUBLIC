using System;
using System.Reflection;
using CulturedStartReloaded.Helpers;
using HarmonyLib;

namespace CulturedStartReloaded.Services
{
    /// <summary>
    ///     The seam with Custom Startup Options (Nexus 9304). Its types are named as strings and never
    ///     referenced, so without it every lookup finds nothing and this stands down. Its behaviors read
    ///     GladiatorEnabled and CaravanKingEnabled from its MCM singleton on every tick after creation
    ///     (Caravan King also in OnCharacterCreationIsOver), so the pick is written as the player makes
    ///     it, well before either runs. The singleton is changed in memory only: MCM saves on its own
    ///     screen, never on a property set, so the player's saved file is not rewritten.
    /// </summary>
    public static class CustomStartupOptionsBridge
    {
        private const string SettingsType = "CustomStartupOptions.CustomStartupOptionsSettings";

        private static Type? Find()
        {
#pragma warning disable BHA0003
            return AccessTools.TypeByName(SettingsType);
#pragma warning restore BHA0003
        }

        // The player's own values, kept from the first pick so backing out (its own settings, or Vanilla Start) puts them back.
        private static (bool Gladiator, bool CaravanKing)? _saved;

        public static bool IsLoaded => Find() != null;

        public static void Choose(string? pick)
        {
            var picked = CsoStart.Flags(pick);
            var flags = picked ?? _saved;
            if (flags == null) return;
            try
            {
                var type = Find();
                var instance = type?.GetProperty("Instance", BindingFlags.Public | BindingFlags.Static | BindingFlags.FlattenHierarchy)?.GetValue(null);
                var gladiator = type?.GetProperty("GladiatorEnabled");
                var caravan = type?.GetProperty("CaravanKingEnabled");
                if (instance == null || gladiator == null || caravan == null)
                {
                    CSLogger.Warn("CustomStartupOptionsBridge: its settings are missing; the pick was not applied.");
                    return;
                }

                _saved ??= ((bool)(gladiator.GetValue(instance) ?? true), (bool)(caravan.GetValue(instance) ?? true));
                gladiator.SetValue(instance, flags.Value.Gladiator);
                caravan.SetValue(instance, flags.Value.CaravanKing);
                if (picked == null) _saved = null;
                CSLogger.Info($"CustomStartupOptionsBridge: {pick ?? "own settings"} applied.");
            }
            catch (Exception ex)
            {
                CSLogger.Error("CustomStartupOptionsBridge: switching its start on failed.", ex);
            }
        }
    }
}
