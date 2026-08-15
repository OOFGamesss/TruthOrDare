using Dalamud.Bindings.ImGui;
using Dalamud.Interface.Utility;
using Dalamud.Interface.Utility.Raii;
using TruthOrDare.Config;
using TruthOrDare.Models;

namespace TruthOrDare.UI.Components;

/// <summary>Draws controls for how a round resolves.</summary>

internal static class ResolutionControls
{
    internal static void Draw(Configuration config)
    {
        var settings = config.Settings;

        var mode = settings.WinnerMode;
        if (SettingsControls.EnumCombo("Resolution mode", ref mode, Label,
                "How the plugin decides who is involved once the rolls are in.", 240f))
        {
            settings.WinnerMode = mode;
            config.Save();
        }

        ImGui.TextWrapped(Description(settings.WinnerMode));
        ImGuiHelpers.ScaledDummy(4f);

        var pairMode = settings.WinnerMode is WinnerSelectionMode.HighestAsksLowest or WinnerSelectionMode.HighestAndLowest;

        using (ImRaii.Disabled(pairMode))
        {
            var count = settings.NumberOfWinners;
            if (SettingsControls.IntField("Players picked", ref count, 1, 8,
                    pairMode ? "Fixed at two in this mode." : "How many players the round picks."))
            {
                settings.NumberOfWinners = count;
                config.Save();
            }
        }

        var preventRepeat = settings.PreventRepeatWinners;
        if (SettingsControls.Toggle("Nobody picked two rounds running", ref preventRepeat,
                "Players picked last round are passed over, unless that would leave nobody."))
        {
            settings.PreventRepeatWinners = preventRepeat;
            config.Save();
        }
    }

    internal static string Label(WinnerSelectionMode mode) => mode switch
    {
        WinnerSelectionMode.HighestAsksLowest => "Highest asks lowest",
        WinnerSelectionMode.TopHighest => "Highest roller",
        WinnerSelectionMode.HighestAndLowest => "Highest and lowest",
        WinnerSelectionMode.BottomLowest => "Lowest roller",
        WinnerSelectionMode.Middle => "Middle roller",
        WinnerSelectionMode.Random => "Random player",
        _ => mode.ToString(),
    };

    internal static string Description(WinnerSelectionMode mode) => mode switch
    {
        WinnerSelectionMode.HighestAsksLowest =>
            "The standard game. The highest roller sets a truth or a dare, and the lowest roller takes it.",
        WinnerSelectionMode.TopHighest => "The highest rollers are picked.",
        WinnerSelectionMode.HighestAndLowest => "Both ends of the board are picked.",
        WinnerSelectionMode.BottomLowest => "The lowest rollers are picked.",
        WinnerSelectionMode.Middle => "Whoever lands nearest the middle of the board is picked.",
        WinnerSelectionMode.Random => "Rolls decide entry only. The pick itself is random.",
        _ => "",
    };
}
