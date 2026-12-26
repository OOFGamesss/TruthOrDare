using System;
using Dalamud.Bindings.ImGui;
using Dalamud.Interface;
using PluginUI.Components;
using PluginUI.Layout;
using TruthOrDare.Models;

namespace TruthOrDare.UI.Tabs;

/// <summary>Draws the announcement templates.</summary>

public sealed partial class SettingsTab
{
    private const int LongestTemplate = 512;

    public void DrawAnnouncementsSection()
    {
        DrawPlaceholders();
        DrawRulesTemplates();
        DrawCountdownTemplates();
        DrawResultTemplates();
        DrawPromptTemplates();
        DrawReminderTemplates();
        DrawResetTemplates();
    }

    private static void DrawPlaceholders()
    {
        using var card = UiCard.Begin("placeholders", CardStyle.Panel, "Placeholders", "Click any placeholder to copy it, then paste it into a template below.");
        if (!card.Success)
            return;

        using var list = UiList.Begin();
        foreach (var (token, description) in AnnouncementTemplates.PlaceholderDescriptions)
        {
            if (UiKeyRow.DrawButton(token, token, description, "Copies this placeholder"))
                ImGui.SetClipboardText(token);
        }
    }

    private void DrawRulesTemplates()
    {
        using var card = UiCard.Begin("rules", CardStyle.Panel, "Rules");
        if (!card.Success)
            return;

        var t = Settings.Announcements;
        DrawTemplate("Rules line 1", t.RulesLine1, value => t.RulesLine1 = value);
        DrawTemplate("Rules line 2", t.RulesLine2, value => t.RulesLine2 = value);
        DrawTemplate("Rules line 3", t.RulesLine3, value => t.RulesLine3 = value);
        DrawTemplate("Your own rules line", Settings.CustomMessage, value => Settings.CustomMessage = value,
            "Free text posted with the rules, for a Discord link or house rules. Leave it empty to skip the line entirely.");
        DrawTemplate("Rules line 5", t.RulesLine5, value => t.RulesLine5 = value);
        DrawTemplate("Join instruction", t.JoinInstruction, value => t.JoinInstruction = value);
        DrawTemplate("Forfeit rules line", t.StripRulesLine, value => t.StripRulesLine = value);
    }

    private void DrawCountdownTemplates()
    {
        using var card = UiCard.Begin("countdown", CardStyle.Panel, "Countdown and Warnings");
        if (!card.Success)
            return;

        var t = Settings.Announcements;
        DrawTemplate("Countdown 3", t.CountdownStart, value => t.CountdownStart = value);
        DrawTemplate("Countdown 2", t.CountdownMiddle, value => t.CountdownMiddle = value);
        DrawTemplate("Countdown 1", t.CountdownEnd, value => t.CountdownEnd = value);
        DrawTemplate("Go", t.CountdownGo, value => t.CountdownGo = value);
        DrawTemplate("Entry warning", t.EntryWarning, value => t.EntryWarning = value);
        DrawTemplate("Closing 3", t.ClosingCountdown1, value => t.ClosingCountdown1 = value);
        DrawTemplate("Closing 2", t.ClosingCountdown2, value => t.ClosingCountdown2 = value);
        DrawTemplate("Closing 1", t.ClosingCountdown3, value => t.ClosingCountdown3 = value);
        DrawTemplate("Rolls closed", t.RollsClosed, value => t.RollsClosed = value);
    }

    private void DrawResultTemplates()
    {
        using var card = UiCard.Begin("results", CardStyle.Panel, "Results");
        if (!card.Success)
            return;

        var t = Settings.Announcements;
        DrawTemplate("Highest asks lowest", t.HighestAsksLowestResult, value => t.HighestAsksLowestResult = value);
        DrawTemplate("One pick", t.SingleWinnerResult, value => t.SingleWinnerResult = value);
        DrawTemplate("Several picks", t.MultipleWinnersResult, value => t.MultipleWinnersResult = value);
        DrawTemplate("Per-pick line", t.WinnerSpecificResult, value => t.WinnerSpecificResult = value);
        DrawTemplate("Passed pick", t.PassedWinnerResult, value => t.PassedWinnerResult = value);
        DrawTemplate("Jackpot", t.JackpotWinnerResult, value => t.JackpotWinnerResult = value);
        DrawTemplate("Bonus prizes", t.BonusPrizeResult, value => t.BonusPrizeResult = value);
        DrawTemplate("Auto-skip blast", t.AutoSkipBlastResult, value => t.AutoSkipBlastResult = value);
        DrawTemplate("Too few rolls", t.NotEnoughRolls, value => t.NotEnoughRolls = value);
    }

    private void DrawPromptTemplates()
    {
        using var card = UiCard.Begin("prompts", CardStyle.Panel, "Prompts");
        if (!card.Success)
            return;

        var t = Settings.Announcements;
        DrawTemplate("Truth", t.TruthPrompt, value => t.TruthPrompt = value);
        DrawTemplate("Dare", t.DarePrompt, value => t.DarePrompt = value);
    }

    private void DrawReminderTemplates()
    {
        const string subtitle = "Sent as a /tell when you click the bell beside a picked player on the Round page.";
        using var card = UiCard.Begin("reminders", CardStyle.Panel, "Reminders", subtitle);
        if (!card.Success)
            return;

        var t = Settings.Announcements;
        DrawTemplate("Pick truth or dare", t.AnswererReminder, value => t.AnswererReminder = value,
            "For the player who answers. The plugin adds /tell and their name and world in front.");
        DrawTemplate("Set the truth or dare", t.AskerReminder, value => t.AskerReminder = value,
            "For the player who asks. The plugin adds /tell and their name and world in front.");
    }

    private void DrawResetTemplates()
    {
        using var card = UiCard.Begin("reset", CardStyle.Panel, "Reset");
        if (!card.Success)
            return;

        UiText.Draw("Puts every line above back to the wording the plugin ships with. Nothing else changes.");

        const string tooltip = "Replaces every line above with the wording the plugin ships with.";
        if (!UiGuardedButton.Draw("resetAll", FontAwesomeIcon.Undo, "Reset All Announcements", tooltip))
            return;

        Settings.Announcements = new AnnouncementTemplates();
        config.Save();
    }

    private void DrawTemplate(string label, string current, Action<string> apply, string tooltip = "")
    {
        var value = current;
        if (!UiTextField.DrawInline(label, label, ref value, LongestTemplate, tooltip))
            return;

        apply(value);
        config.Save();
    }
}
