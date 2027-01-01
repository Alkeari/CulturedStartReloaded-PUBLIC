namespace CulturedStartReloaded.Patches
{
    /// <summary>
    ///     Alternate Start adds its own start and realm pages and queues the pick itself. This mod
    ///     offers its starts on its own menus and queues the pick, so both hooks are skipped
    ///     while this mod is enabled.
    ///     Applied by hand from <see cref="Services.AlternateStartBridge"/>, since the targets exist only with it.
    /// </summary>
    public static class AlternateStartPagesPatch
    {
        public static bool Skip() => !Settings.CSSettings.IsModEnabled;
    }
}
