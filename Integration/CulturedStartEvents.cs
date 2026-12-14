using System;
using CulturedStartReloaded.Services;
using TaleWorlds.CampaignSystem;

namespace CulturedStartReloaded.Integration
{
    /// <summary>
    ///     The public surface other mods subscribe to. Its names and signatures are a
    ///     contract with those mods: add to it, never rename or remove.
    /// </summary>
    public static class CulturedStartEvents
    {
        /// <summary>
        ///     Raised once for each hero this mod has finished dressing at the start of a
        ///     campaign: every generated companion, relative and vassal lord as their gear is
        ///     done, and the player last, after every start step has run. Raised on the game's
        ///     main thread with the hero's battle and civilian equipment final as far as this
        ///     mod is concerned, so a subscriber may change it.
        /// </summary>
        public static event Action<Hero>? HeroDressed;

        internal static void RaiseHeroDressed(Hero hero)
        {
            var handlers = HeroDressed;
            if (handlers == null)
            {
                DressedOutfits.Record(hero);
                return;
            }

            foreach (Action<Hero> handler in handlers.GetInvocationList())
            {
                try
                {
                    handler(hero);
                }
                catch (Exception ex)
                {
                    CSLogger.Error($"A HeroDressed subscriber ({handler.Method.DeclaringType?.FullName}) " +
                                   $"failed for {hero.Name}.", ex);
                }
            }

            // After the subscribers, so what they changed is what stays
            DressedOutfits.Record(hero);
        }
    }
}
