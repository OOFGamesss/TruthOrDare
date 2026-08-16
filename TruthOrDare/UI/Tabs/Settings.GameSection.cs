using Dalamud.Bindings.ImGui;
using Dalamud.Interface.Utility.Raii;
using Dalamud.Interface.Utility;
using TruthOrDare.UI.Components;
using TruthOrDare.Utility;

namespace TruthOrDare.UI.Tabs;

/// <summary>Draws the game settings: the entry window, how players enter, and how a round is resolved.</summary>

public sealed partial class SettingsTab
{
    public void DrawGameSection()
    {
        ImGuiHelpers.ScaledDummy(4f);

        card.Draw("##EntryCard", "Entry Window", Primary, Secondary, DrawEntrySettings);
        card.Draw("##JoinCard", "How Players Enter", Primary, Secondary, DrawEntryMethod);
        card.Draw("##ResolveCard", "Resolution", Primary, Secondary, DrawResolution);
    }

    private void DrawEntrySettings()
    {
        var seconds = Settings.EntryWindowSeconds;
        if (SettingsControls.IntField("Entry window, seconds", ref seconds, 5, 600,
                "How long players have to roll once entry opens."))
        {
            Settings.EntryWindowSeconds = seconds;
            config.Save();
        }

        var warn = Settings.EnableEntryWarning;
        if (SettingsControls.Toggle("Warn before entry closes", ref warn,
                "Posts a single reminder while the window is still open."))
        {
            Settings.EnableEntryWarning = warn;
            config.Save();
        }

        using (ImRaii.Disabled(!Settings.EnableEntryWarning))
        {
            ImGui.Indent();

            var warnAt = Settings.WarningAtSeconds;
            if (SettingsControls.IntField("Warn with seconds left", ref warnAt, 1, 300,
                    "How many seconds should remain when the warning goes out."))
            {
                Settings.WarningAtSeconds = warnAt;
                config.Save();
            }

            ImGui.Unindent();
        }

        var minimum = Settings.MinimumPlayers;
        if (SettingsControls.IntField("Minimum players", ref minimum, 1, 50,
                "Rounds with fewer rolls than this are declared void."))
        {
            Settings.MinimumPlayers = minimum;
            config.Save();
        }

        using (ImRaii.Disabled(!Settings.AutoPostCountdown))
        {
            var delay = Settings.RulesCountdownDelay;
            if (SettingsControls.IntField("Pause after rules, seconds", ref delay, 0, 60,
                    "Adds a gap between the rules and the countdown so the room has time to read.\n" +
                    "Needs the opening countdown, under Settings, Channels."))
            {
                Settings.RulesCountdownDelay = delay;
                config.Save();
            }
        }
    }

    private void DrawEntryMethod()
    {
        var requireJoin = Settings.RequireJoin;
        if (SettingsControls.Toggle("Require a join before rolling", ref requireJoin,
                "Players must type the join trigger first. Use this when a bingo or deathroll is\n" +
                "running alongside, so their rolls do not land in your round."))
        {
            Settings.RequireJoin = requireJoin;
            config.Save();
        }

        var random = Settings.EnableRandomDetection;
        if (SettingsControls.Toggle("Count /random rolls", ref random))
        {
            Settings.EnableRandomDetection = random;
            config.Save();
        }

        var dice = Settings.EnableDiceDetection;
        if (SettingsControls.Toggle("Count /dice rolls", ref dice))
        {
            Settings.EnableDiceDetection = dice;
            config.Save();
        }

        ImGuiHelpers.ScaledDummy(4f);
        SettingsControls.Heading("Chat triggers", Secondary);

        var triggers = Settings.EnableChatTriggers;
        if (SettingsControls.Switch("Listen for chat triggers", ref triggers, ThemeColours.AccentText(Secondary),
                "Turns the join, start, truth and dare triggers on or off."))
        {
            Settings.EnableChatTriggers = triggers;
            config.Save();
        }

        using (ImRaii.Disabled(!Settings.EnableChatTriggers))
        {
            ImGui.Indent();

            var prefix = Settings.TriggerPrefix;
            if (SettingsControls.TextField("Trigger prefix", ref prefix, 4,
                    "The character triggers start with. Change it if it clashes with another plugin.", 80f))
            {
                Settings.TriggerPrefix = string.IsNullOrWhiteSpace(prefix) ? "!" : prefix.Trim();
                config.Save();
            }

            var hostOnly = Settings.HostOnlyStart;
            if (SettingsControls.Toggle($"Only I can start with {Settings.TriggerPrefix}tod", ref hostOnly,
                    "When off, anyone in a watched channel can open a round."))
            {
                Settings.HostOnlyStart = hostOnly;
                config.Save();
            }

            ImGui.Unindent();
        }
    }

    private void DrawResolution() => ResolutionControls.Draw(config);

}
