using System;
using Dalamud.Bindings.ImGui;
using Dalamud.Interface;
using Dalamud.Interface.Utility;
using Dalamud.Interface.Utility.Raii;
using TruthOrDare.Models;
using TruthOrDare.UI.Components;
using TruthOrDare.Utility;

namespace TruthOrDare.UI.Tabs;

/// <summary>Draws the announcement templates.</summary>

public sealed partial class SettingsTab
{
    public void DrawAnnouncementsSection()
    {
        ImGuiHelpers.ScaledDummy(4f);

        card.Draw("##PlaceholderCard", "Placeholders", Primary, Secondary, DrawPlaceholders);
        card.Draw("##RulesTemplates", "Rules", Primary, Secondary, DrawRulesTemplates);
        card.Draw("##CountdownTemplates", "Countdown and Warnings", Primary, Secondary, DrawCountdownTemplates);
        card.Draw("##ResultTemplates", "Results", Primary, Secondary, DrawResultTemplates);
        card.Draw("##PromptTemplates", "Prompts", Primary, Secondary, DrawPromptTemplates);
        card.Draw("##ResetTemplates", "Reset", Primary, Secondary, DrawResetTemplates);
    }

    private void DrawRulesTemplates()
    {
        var t = Settings.Announcements;

        Template("Rules line 1", () => t.RulesLine1, v => t.RulesLine1 = v);
        Template("Rules line 2", () => t.RulesLine2, v => t.RulesLine2 = v);
        Template("Rules line 3", () => t.RulesLine3, v => t.RulesLine3 = v);
        CustomRulesLine();
        Template("Rules line 5", () => t.RulesLine5, v => t.RulesLine5 = v);
        Template("Join instruction", () => t.JoinInstruction, v => t.JoinInstruction = v);
        Template("Forfeit rules line", () => t.StripRulesLine, v => t.StripRulesLine = v);
    }

    private void DrawCountdownTemplates()
    {
        var t = Settings.Announcements;

        Template("Countdown 3", () => t.CountdownStart, v => t.CountdownStart = v);
        Template("Countdown 2", () => t.CountdownMiddle, v => t.CountdownMiddle = v);
        Template("Countdown 1", () => t.CountdownEnd, v => t.CountdownEnd = v);
        Template("Go", () => t.CountdownGo, v => t.CountdownGo = v);
        Template("Entry warning", () => t.EntryWarning, v => t.EntryWarning = v);
        Template("Closing 3", () => t.ClosingCountdown1, v => t.ClosingCountdown1 = v);
        Template("Closing 2", () => t.ClosingCountdown2, v => t.ClosingCountdown2 = v);
        Template("Closing 1", () => t.ClosingCountdown3, v => t.ClosingCountdown3 = v);
        Template("Rolls closed", () => t.RollsClosed, v => t.RollsClosed = v);
    }

    private void DrawResultTemplates()
    {
        var t = Settings.Announcements;

        Template("Highest asks lowest", () => t.HighestAsksLowestResult, v => t.HighestAsksLowestResult = v);
        Template("One pick", () => t.SingleWinnerResult, v => t.SingleWinnerResult = v);
        Template("Several picks", () => t.MultipleWinnersResult, v => t.MultipleWinnersResult = v);
        Template("Per-pick line", () => t.WinnerSpecificResult, v => t.WinnerSpecificResult = v);
        Template("Passed pick", () => t.PassedWinnerResult, v => t.PassedWinnerResult = v);
        Template("Jackpot", () => t.JackpotWinnerResult, v => t.JackpotWinnerResult = v);
        Template("Bonus prizes", () => t.BonusPrizeResult, v => t.BonusPrizeResult = v);
        Template("Auto-skip blast", () => t.AutoSkipBlastResult, v => t.AutoSkipBlastResult = v);
        Template("Too few rolls", () => t.NotEnoughRolls, v => t.NotEnoughRolls = v);
    }

    private void DrawPromptTemplates()
    {
        var t = Settings.Announcements;

        Template("Truth", () => t.TruthPrompt, v => t.TruthPrompt = v);
        Template("Dare", () => t.DarePrompt, v => t.DarePrompt = v);
    }

    private void DrawPlaceholders()
    {
        ImGui.TextWrapped("Click any placeholder to copy it, then paste it into a template above.");
        ImGuiHelpers.ScaledDummy(4f);

        using var table = ImRaii.Table("##Placeholders", 2, ImGuiTableFlags.RowBg);
        if (!table.Success)
            return;

        ImGui.TableSetupColumn("Placeholder", ImGuiTableColumnFlags.WidthFixed, 200f * ImGuiHelpers.GlobalScale);
        ImGui.TableSetupColumn("Meaning", ImGuiTableColumnFlags.WidthStretch);

        foreach (var (token, description) in AnnouncementTemplates.PlaceholderDescriptions)
        {
            ImGui.TableNextRow();

            ImGui.TableNextColumn();
            if (ImGui.Selectable(token))
                ImGui.SetClipboardText(token);

            ImGui.TableNextColumn();
            ImGui.TextWrapped(description);
        }
    }

    private void DrawResetTemplates()
    {
        ImGui.TextWrapped("Puts every line above back to the wording the plugin ships with. Nothing else changes.");
        ImGuiHelpers.ScaledDummy(4f);

        if (UIHelper.DestructiveButton(FontAwesomeIcon.Undo, "Reset All Announcements", "##ResetAnnouncements",
                "Replaces every line above with the wording the plugin ships with."))
        {
            Settings.Announcements = new AnnouncementTemplates();
            config.Save();
        }
    }

    private void CustomRulesLine()
    {
        ImGui.TextColored(ThemeColours.AccentTextMuted(Secondary), "Your own rules line");

        var value = Settings.CustomMessage;
        ImGui.SetNextItemWidth(ImGui.GetContentRegionAvail().X);

        if (ImGui.InputText("##template_CustomMessage", ref value, 512))
        {
            Settings.CustomMessage = value;
            config.Save();
        }

        if (ImGui.IsItemHovered())
            ImGui.SetTooltip("Free text posted with the rules, for a Discord link or house rules.\n" +
                             "Leave it empty to skip the line entirely.");
    }

    private void Template(string label, Func<string> get, Action<string> set)
    {
        ImGui.TextColored(ThemeColours.AccentTextMuted(Secondary), label);

        var value = get();
        ImGui.SetNextItemWidth(ImGui.GetContentRegionAvail().X);

        if (!ImGui.InputText($"##template_{label}", ref value, 512))
            return;

        set(value);
        config.Save();
    }
}
