namespace CulturedStartReloaded.Models
{
    /// <summary>How the narrative path stocks the party's starting inventory.</summary>
    public enum ProvisionPlan
    {
        Sensible,
        Light,
        Bare
    }

    /// <summary>
    ///     The player's chosen creation path, picked on the first menu or on the
    ///     game's own starting-options screen from v1.5.0 up.
    ///
    ///     Two of the four are guided routes and the player meets them by name:
    ///     <see cref="LifePath"/> is Cultured Start, the seven chapters the mod
    ///     asked before the rewrite, and <see cref="Revamped"/> is Cultured Start
    ///     Revamped, the thirteen scenes that replaced them. <see cref="Narrative"/> is the
    ///     Point-Buy Start, which took that id when it replaced Revamped in 4.3.1; Revamped came back
    ///     under its own appended id as an experimental route. They ask different
    ///     questions and nothing else about them differs: both write the same
    ///     session fields and are applied by the same twelve-step pipeline.
    /// </summary>
    public enum SetupMode
    {
        /// <summary>Point-Buy Start (the id Cultured Start Revamped had before 4.3.1).</summary>
        Narrative,

        /// <summary>Cultured Start: the seven life-path chapters.</summary>
        LifePath,

        /// <summary>The Start Editor: every option, one logical surface.</summary>
        Custom,

        /// <summary>No mod menus and no mod changes; a plain vanilla start.</summary>
        Vanilla,

        /// <summary>
        ///     Cultured Start Revamped (Experimental): the thirteen branching scenes, brought back
        ///     beside the Point-Buy Start, which keeps <see cref="Narrative"/> for saves and presets.
        /// </summary>
        Revamped,

        /// <summary>Story Start: the start, realm and place first, then scenes whose answers state their gains.</summary>
        Story,

        /// <summary>Alternate Start (another mod): its starts are picked on this mod's menus and queued with it.</summary>
        AlternateStart
    }
}
