using Dalamud.Interface.Utility.Raii;
using PluginUI.Components;
using PluginUI.Fonts;
using PluginUI.Layout;
using PluginUI.Theme;
using TruthOrDare.UI.Components;
using TruthOrDare.Utility;

namespace TruthOrDare.UI.Tabs;

/// <summary>Draws the game settings: the entry window, how players enter, and how a round is resolved.</summary>

public sealed partial class SettingsTab
{
    private const int LongestPrefix = 4;

    public void DrawGameSection()
    {
        using (var columns = UiColumns.Begin("game", [1f, 1f]))
        {
            DrawEntrySettings();
            columns.Next();
            DrawEntryMethod();
        }

        DrawResolution();
    }

    private void DrawEntrySettings()
    {
        using var card = UiCard.Begin("entry", CardStyle.Panel, "Entry Window", "Control the timing and minimum players for each round.", stretch: true);
        if (!card.Success)
            return;

        using (var fields = UiColumns.Begin("entryFields", [1f, 1f], FieldStackWidth))
        {
            DrawNumber("seconds", "Entry window · seconds", Settings.EntryWindowSeconds, 5, 600,
                value => Settings.EntryWindowSeconds = value,
                "How long players have to roll once entry opens.");

            fields.Next();
            DrawNumber("minimum", "Minimum players", Settings.MinimumPlayers, 1, 50,
                value => Settings.MinimumPlayers = value,
                "Rounds with fewer rolls than this are declared void.");
        }

        DrawToggle("warn", "Warn before entry closes", Settings.EnableEntryWarning,
            value => Settings.EnableEntryWarning = value,
            "Posts a single reminder while the window is still open.");

        DrawTimingFields();
        UiText.Draw("These values apply to the next round.", Tone.Muted, TextSize.Small);
    }

    private void DrawTimingFields()
    {
        using var fields = UiColumns.Begin("timingFields", [1f, 1f], FieldStackWidth);

        using (ImRaii.Disabled(!Settings.EnableEntryWarning))
        {
            DrawNumber("warning", "Warn with seconds left", Settings.WarningAtSeconds, 1, 300,
                value => Settings.WarningAtSeconds = value,
                "How many seconds should remain when the warning goes out.");
        }

        fields.Next();
        using (ImRaii.Disabled(!Settings.AutoPostCountdown))
        {
            DrawNumber("pause", "Pause after rules · seconds", Settings.RulesCountdownDelay, 0, 60,
                value => Settings.RulesCountdownDelay = value,
                "Adds a gap between the rules and the countdown so the room has time to read. " +
                "Needs the opening countdown, under Settings, Chat Channels.");
        }
    }

    private void DrawEntryMethod()
    {
        using var card = UiCard.Begin("enter", CardStyle.Panel, "How Players Enter", "Choose how rolls and chat triggers are accepted.", stretch: true);
        if (!card.Success)
            return;

        var prefix = Settings.TriggerPrefix;

        DrawToggle("join", $"Requires \"{prefix}join\" in chat before rolling", Settings.RequireJoin,
            value => Settings.RequireJoin = value,
            "Players must type the join trigger first. Use this when a bingo or deathroll is " +
            "running alongside, so their rolls do not land in your round.");

        DrawToggle("random", "Count /random rolls", Settings.EnableRandomDetection,
            value => Settings.EnableRandomDetection = value);

        DrawToggle("dice", "Count /dice rolls", Settings.EnableDiceDetection,
            value => Settings.EnableDiceDetection = value);

        UiText.Draw("Chat triggers", Tone.Accent);
        DrawChatTriggers();
    }

    private void DrawChatTriggers()
    {
        var prefix = Settings.TriggerPrefix;

        using (ImRaii.Disabled(!Settings.EnableChatTriggers))
        {
            DrawToggle("anyone", "Allow anyone to start a round", !Settings.HostOnlyStart,
                value => Settings.HostOnlyStart = !value,
                $"Anyone in a watched channel can open a round with {prefix}tod. When off, only you can.");
        }

        DrawToggle("listen", "Listen for chat triggers", Settings.EnableChatTriggers,
            value => Settings.EnableChatTriggers = value,
            "Turns the join, start, truth and dare triggers on or off.");

        using (ImRaii.Disabled(!Settings.EnableChatTriggers))
            DrawPrefixField();
    }

    private void DrawPrefixField()
    {
        const string tooltip = "The character triggers start with. Change it if it clashes with another plugin.";
        var prefix = Settings.TriggerPrefix;
        if (!UiTextField.DrawInline("prefix", "Trigger prefix", ref prefix, LongestPrefix, tooltip))
            return;

        Settings.TriggerPrefix = string.IsNullOrWhiteSpace(prefix) ? "!" : prefix.Trim();
        config.Save();
    }

    private void DrawResolution()
    {
        using var card = UiCard.Begin("resolution", CardStyle.Panel, "Resolution", "Choose how the round determines players.");
        if (!card.Success)
            return;

        using (var fields = UiColumns.Begin("resolutionFields", [5f, 2f], FieldStackWidth))
        {
            ResolutionControls.DrawMode(config, ComboStyle.Filled);
            fields.Next();
            ResolutionControls.DrawPlayersPicked(config, false);
        }

        UiText.Draw(WinnerModes.Description(Settings.WinnerMode));
        ResolutionControls.DrawPreventRepeat(config);
    }
}
