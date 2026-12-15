using Dalamud.Interface;
using Dalamud.Interface.Utility.Raii;
using PluginUI.Components;
using PluginUI.Fonts;
using PluginUI.Layout;
using PluginUI.Theme;
using TruthOrDare.Models;
using TruthOrDare.UI.Components;
using TruthOrDare.Utility;

namespace TruthOrDare.UI.Tabs;

public sealed partial class RoundTab
{
    private const string PassDialog = "passPick";
    private const float ActionsStackWidth = 240f;

    private bool showPassDialog;

    private void DrawSetupSection()
    {
        using var card = UiCard.Begin("setup", CardStyle.Feature, "Round setup", "Configure how the game will play", stretch: true);
        if (!card.Success)
            return;

        ResolutionControls.DrawMode(config, ComboStyle.Outlined);
        UiText.Draw(WinnerModes.Description(config.Settings.WinnerMode), Tone.Muted, TextSize.Small);
        ResolutionControls.DrawPlayersPicked(config, true);
        ResolutionControls.DrawPreventRepeat(config);

        using (card.BeginFooter())
        {
            UiDivider.Draw();
            DrawRoundActions();
        }

        DrawPassDialog();
    }

    private void DrawRoundActions()
    {
        using var columns = UiColumns.Begin("actions", [7f, 4f], ActionsStackWidth);
        DrawStartStopButton();
        columns.Next();
        DrawPassButton();
    }

    private void DrawStartStopButton()
    {
        if (State.IsActive)
        {
            if (UiButton.Draw("cancel", FontAwesomeIcon.Stop, "Cancel Round", Variant.Danger, ButtonSize.Large, true))
                rounds.Stop();

            return;
        }

        if (UiButton.Draw("start", FontAwesomeIcon.Play, "Start Round", Variant.Success, ButtonSize.Large, true))
            rounds.Start();
    }

    private void DrawPassButton()
    {
        var canPass = rounds.CanPass();
        var tooltip = canPass
            ? "Hands the pick to the next eligible roller."
            : "Nobody to skip. Jackpot rounds cannot be passed.";

        using var disabled = ImRaii.Disabled(!canPass);
        if (UiButton.Draw("skip", FontAwesomeIcon.StepForward, "Skip Player", Variant.Warning, ButtonSize.Large, true, tooltip))
            BeginPass();
    }

    private void BeginPass()
    {
        if (State.Result is not { } result)
            return;

        if (result.Winners.Count == 1)
        {
            rounds.PassPick(result.Winners[0]);
            return;
        }

        showPassDialog = true;
    }

    private void DrawPassDialog()
    {
        if (showPassDialog)
        {
            UiDialog.Open(PassDialog);
            showPassDialog = false;
        }

        if (State.Result is not { } result)
            return;

        var description = result.Winners.Count == WinnerModes.PairCount
            ? "Choose a player to skip. The other roller keeps their selection."
            : "Choose a player to skip. The other rollers keep their selection.";

        using var dialog = UiDialog.Begin(PassDialog, "Which roller would you like to pass?", description);
        if (!dialog.Success)
            return;

        var passed = DrawPassOptions(dialog, result);
        if (passed.Length > 0)
            rounds.PassPick(passed);
    }

    private static string DrawPassOptions(in UiDialog.Scope dialog, RoundResult result)
    {
        var passed = "";

        foreach (var winner in result.Winners)
        {
            if (dialog.Option(winner, $"Pass {winner}", $"{result.RollFor(winner)}"))
                passed = winner;
        }

        return passed;
    }
}
