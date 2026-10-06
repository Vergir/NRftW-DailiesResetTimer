using Il2CppMoon.Forsaken;
using NrftwShared;

namespace DailiesResetTimer;

/// <summary>
/// Our checkboxes at the end of Options > Gameplay, after a divider (see docs/internal.md, "Settings rows"). Built with
/// the shared kit (src/Shared/SettingsRowsKit.cs), which also removes them.
/// </summary>
internal static class SettingsRows
{
    public const string Prefix = "DRT_";
    private const PlayerSettingCategory Category = PlayerSettingCategory.Gameplay;
    private const string SpacerId = "DRT_Spacer", BoardId = "DRT_BoardTimers", QuestLogId = "DRT_QuestLogTimers", VendorId = "DRT_VendorTimer",
        FullTimeId = "DRT_FullTime";

    private static readonly SettingsRowsKit Kit = new SettingsRowsKit(Prefix,
        new[] { SpacerId, BoardId, QuestLogId, VendorId, FullTimeId },
        () => DailiesResetTimerMod.Log, SettingsRowsKit.GameplayTabControls);

    /// <summary>Add the rows to every settings screen that already exists (after a hot reload).</summary>
    public static void AddToLiveScreens() => Kit.AddToLiveScreens(AddTo);

    public static void AddTo(SettingsScreenControls? controls)
    {
        var rows = Kit.Begin(controls, Category, BoardId);
        if (rows == null) return;

        rows.Spacer(SpacerId);
        rows.Toggle(BoardId, "Bounty Board Reset Timers",
            "Live countdowns to the daily and weekly reset next to the hourglasses on the bounty board and challenge screens (Dailies Reset Timer).",
            Prefs.ShowOnActivityBoard);
        rows.Toggle(QuestLogId, "Quest Log Reset Timers",
            "Countdowns to the daily and weekly reset above the list on the Bounties and Challenges tabs of the Quests menu (Dailies Reset Timer).",
            Prefs.ShowInQuestLog);
        rows.Toggle(VendorId, "Vendor Restock Timer",
            "Countdown to the daily restock on the screens of vendors with limited stock (Dailies Reset Timer).",
            Prefs.ShowOnVendors);
        rows.Toggle(FullTimeId, "Always Show Full Time",
            "Show every unit down to seconds (5d 08h 53m 10s) instead of the two largest (5d 08h) (Dailies Reset Timer).",
            Prefs.AlwaysShowFullTime);
        DailiesResetTimerMod.Log.Msg("Added Dailies Reset Timer rows to Options > Gameplay");
    }

    /// <summary>Hot reload / unload: destroy our rows on every live settings screen and free their registry keys.</summary>
    public static void RemoveAll() => Kit.RemoveAll();
}
