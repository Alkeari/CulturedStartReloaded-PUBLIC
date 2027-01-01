using System;
using System.Collections.Generic;

namespace CulturedStartReloaded.Helpers
{
    /// <summary>
    ///     Narrative menus another mod appends after the last menu it finds by walking the chain
    ///     from "start", as Serve as Soldier does with its kingdom and rank menus. That walk ends
    ///     on this mod's last declared menu, which no route reaches by declared id, so those menus
    ///     are handed over to from wherever the player's route ends instead.
    /// </summary>
    public static class ForeignMenuTail
    {
        /// <summary>The first menu not of this mod whose declared previous menu is one of this mod's, or null.</summary>
        public static string? Head(IEnumerable<(string Id, string InputId)> menus)
        {
            foreach (var m in menus)
                if (!IsOurs(m.Id) && IsOurs(m.InputId))
                    return m.Id;
            return null;
        }

        /// <summary>The head and every menu reached from it by declared ids.</summary>
        public static HashSet<string> Chain(IReadOnlyList<(string Id, string InputId)> menus, string headId)
        {
            var chain = new HashSet<string>(StringComparer.Ordinal) { headId };
            var queue = new Queue<string>();
            queue.Enqueue(headId);
            while (queue.Count > 0)
            {
                var from = queue.Dequeue();
                foreach (var m in menus)
                    if (m.InputId == from && !IsOurs(m.Id) && chain.Add(m.Id))
                        queue.Enqueue(m.Id);
            }
            return chain;
        }

        /// <summary>
        ///     True when Next from <paramref name="currentId"/>, a menu the game routes, should
        ///     hand over to the tail: the game finds no next menu for it and it is not in the tail.
        /// </summary>
        public static bool HandOverFromGameMenu(IReadOnlyList<(string Id, string InputId)> menus, string currentId, out string? headId)
        {
            headId = Head(menus);
            if (headId == null || IsOurs(currentId)) return false;
            foreach (var m in menus)
                if (m.InputId == currentId) return false;
            return !Chain(menus, headId).Contains(currentId);
        }

        private static bool IsOurs(string id) => id != null && id.StartsWith("cs_", StringComparison.Ordinal);
    }
}
