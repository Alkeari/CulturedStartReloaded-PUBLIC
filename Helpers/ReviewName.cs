namespace CulturedStartReloaded.Helpers
{
    /// <summary>Which first name the game's review screen opens on after the Start Editor.</summary>
    public static class ReviewName
    {
        /// <summary>
        ///     A name typed on the review screen is only in <paramref name="onScreen"/> until that
        ///     screen is completed. It stands when the player goes back and returns, unless the
        ///     editor's own name changed since <paramref name="lastShown"/> was put on the screen.
        /// </summary>
        public static string? Choose(string? onScreen, string? lastShown, string? editor)
        {
            bool typed = lastShown != null && !string.IsNullOrWhiteSpace(onScreen) && onScreen != lastShown;
            return typed && editor == lastShown ? onScreen : editor;
        }
    }
}
