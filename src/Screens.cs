using Il2CppMoon.Forsaken;

namespace DailiesResetTimer;

/// <summary>
/// The local player's menu screens, read from the game's own references (PlayerUIService.Instance.PlayerMenu), so the
/// timers never search for them. Resources.FindObjectsOfTypeAll walks every loaded object (~15 ms per call in the open
/// world); 1.0.0 did up to three of them every 2 s, a ~45 ms stutter every 2 s.
/// </summary>
internal static class Screens
{
    public static Il2Cpp.PlayerMenu? Menu
    {
        get
        {
            var menu = PlayerUIService.Instance?.PlayerMenu;
            return menu != null ? menu : null;   // Unity null: a destroyed menu reads as null
        }
    }
}
