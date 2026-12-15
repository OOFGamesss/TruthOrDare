using System;
using Dalamud.Interface.Utility.Raii;
using PluginUI.Components;
using TruthOrDare.Config;
using TruthOrDare.Models;
using TruthOrDare.Utility;

namespace TruthOrDare.UI.Components;

/// <summary>Draws controls for how a round resolves.</summary>

internal static class ResolutionControls
{
    private const int MostPlayersPicked = 8;

    internal static void DrawMode(Configuration config, ComboStyle style)
    {
        var settings = config.Settings;
        var current = WinnerModes.Label(settings.WinnerMode);
        const string tooltip = "How the plugin decides who is involved once the rolls are in.";

        using var combo = UiCombo.Begin("mode", "Resolution mode", current, style, tooltip);
        if (!combo.Success)
            return;

        foreach (var mode in Enum.GetValues<WinnerSelectionMode>())
        {
            var isSelected = mode == settings.WinnerMode;
            if (!combo.Option(WinnerModes.Label(mode), isSelected))
                continue;

            settings.WinnerMode = mode;
            config.Save();
        }
    }

    internal static void DrawPlayersPicked(Configuration config, bool useStepper)
    {
        var settings = config.Settings;
        var picksPair = WinnerModes.PicksPair(settings.WinnerMode);
        var count = picksPair ? WinnerModes.PairCount : settings.NumberOfWinners;
        var tooltip = picksPair ? "Fixed at two in this mode." : "How many players the round picks.";

        using var disabled = ImRaii.Disabled(picksPair);
        var hasChanged = useStepper
            ? UiStepper.Draw("picked", "Players picked", ref count, 1, MostPlayersPicked, tooltip)
            : UiNumberField.Draw("picked", "Players picked", ref count, 1, MostPlayersPicked, tooltip);

        if (!hasChanged)
            return;

        settings.NumberOfWinners = count;
        config.Save();
    }

    internal static void DrawPreventRepeat(Configuration config)
    {
        var preventRepeat = config.Settings.PreventRepeatWinners;
        const string tooltip = "Players picked last round are passed over, unless that would leave nobody.";
        if (!UiCheckbox.Draw("repeat", "Prevent player to be picked twice in a row", ref preventRepeat, tooltip))
            return;

        config.Settings.PreventRepeatWinners = preventRepeat;
        config.Save();
    }
}
