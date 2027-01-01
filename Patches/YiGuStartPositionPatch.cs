using System;
using CulturedStartReloaded.CharacterCreation.Session;
using CulturedStartReloaded.Models;
using CulturedStartReloaded.Services;

namespace CulturedStartReloaded.Patches
{
    /// <summary>
    ///     YiGu: Three Kingdoms moves the main party to a random spawn point of the player's culture
    ///     when character creation ends. Every route but Vanilla Start places the party itself
    ///     (LocationStep), so YiGu's move is skipped there; a Vanilla Start keeps YiGu's own spawn.
    ///     Applied by hand from <see cref="YiGuCompat"/>, since the target exists only with YiGu.
    /// </summary>
    public static class YiGuStartPositionPatch
    {
        public static bool KeepModStart()
        {
            try
            {
                if (CreationSession.Current.Mode == SetupMode.Vanilla) return true;

                CSLogger.Info("YiGuStartPositionPatch: YiGu's spawn point skipped; this mod's start location stands.");
                return false;
            }
            catch (Exception ex)
            {
                CSLogger.Error("YiGuStartPositionPatch: reading the route failed; YiGu's spawn point runs.", ex);
                return true;
            }
        }
    }
}
