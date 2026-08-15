using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using Dalamud.Bindings.ImGui;
using Dalamud.Interface;
using Dalamud.Interface.Utility;
using Dalamud.Interface.Utility.Raii;
using TruthOrDare.Config;
using TruthOrDare.Models;
using TruthOrDare.Services;
using TruthOrDare.State;
using TruthOrDare.UI.Components;
using TruthOrDare.Utility;

namespace TruthOrDare.UI.Tabs;

/// <summary>Draws the live round panel: status, controls, the roll list, and the resolved result.</summary>

public sealed class RoundTab
{
    private readonly Configuration config;
    private readonly RoundService rounds;
    private readonly AnnouncementService announcements;
    private readonly ThemedCard card = new();

    private bool showPassPicker;

    public RoundTab(Configuration config, RoundService rounds, AnnouncementService announcements)
    {
        this.config = config;
        this.rounds = rounds;
        this.announcements = announcements;
    }

    private RoundState State => rounds.State;
    private Vector4 Primary => config.PrimaryColour;
    private Vector4 Secondary => config.SecondaryColour;

    public void Draw()
    {
        ImGuiHelpers.ScaledDummy(4f);

        if (rounds.HasRecovery)
            card.Draw("##RecoveryCard", "Recovered Round", Primary, Secondary, DrawRecovery);

        card.Draw("##StatusCard", "Round Status", Primary, Secondary, DrawStatus);
        card.Draw("##ControlsCard", "Controls", Primary, Secondary, DrawControls);

        if (State.Result is { } result)
            card.Draw("##ResultCard", "Result", Primary, Secondary, () => DrawResult(result));

        card.Draw("##RollsCard", $"Rolls ({State.PlayerCount})", Primary, Secondary, DrawRolls);
        card.Draw("##StatsCard", "Statistics", Primary, Secondary, DrawStatistics);

        DrawPassPicker();
    }

    private void DrawRecovery()
    {
        ImGui.TextWrapped(BuildRecoverySummary());

        using (ImRaii.PushColor(ImGuiCol.Text, ThemeColours.AccentTextMuted(Secondary)))
        {
            ImGui.TextWrapped(
                "Nothing has been posted to chat. Resolve it to finish the round and announce the " +
                "result, or discard it and start fresh.");
        }

        ImGuiHelpers.ScaledDummy(4f);
        DrawRecoveryButtons();
    }

    private void DrawRecoveryButtons()
    {
        var size = UIHelper.CalcButtonSize(FontAwesomeIcon.CheckCircle, "Resolve Now");

        using (UIHelper.PushGreenButtonColours())
        {
            if (UIHelper.IconTextButton(FontAwesomeIcon.CheckCircle, "Resolve Now", size, "##ResumeRecovery"))
                rounds.ResumeRecovery();
        }

        if (ImGui.IsItemHovered())
            ImGui.SetTooltip("Posts anything still owed, then works out the result from the rolls that came in.");

        ImGui.SameLine();

        using (UIHelper.PushRedButtonColours())
        {
            if (UIHelper.IconTextButton(FontAwesomeIcon.TrashAlt, "Discard", size, "##DiscardRecovery"))
                rounds.DiscardRecovery();
        }

        if (ImGui.IsItemHovered())
            ImGui.SetTooltip("Forgets the interrupted round and everything it had left to say.");
    }

    private string BuildRecoverySummary()
    {
        var held = new List<string> { Pluralise(State.PlayerCount, "roll") };

        if (rounds.HeldMessageCount > 0)
            held.Add($"{Pluralise(rounds.HeldMessageCount, "announcement")} still to post");

        var when = rounds.RecoveredAt is { } saved ? $" at {saved:HH:mm}" : "";
        return $"A round was interrupted{when}, holding {string.Join(" and ", held)}.";
    }

    private static string Pluralise(int count, string noun) =>
        count == 1 ? $"{count} {noun}" : $"{count} {noun}s";

    private void DrawStatus()
    {
        var (icon, colour, label, detail, note) = DescribePhase();

        ImGui.PushFont(UiBuilder.IconFont);
        ImGui.TextColored(colour, icon.ToIconString());
        ImGui.PopFont();
        ImGui.SameLine();
        ImGui.TextColored(colour, label);
        ImGui.SameLine();
        ImGui.TextUnformatted(detail);

        using (ImRaii.PushColor(ImGuiCol.Text, ThemeColours.AccentTextMuted(Secondary)))
            ImGui.TextWrapped(note);

        if (State.IsCollecting)
            DrawEntryProgress();

        if (config.Settings.RequireJoin && State.IsActive)
            ImGui.TextUnformatted($"Joined: {State.Joined.Count}");

        if (config.LastWinner.Length > 0)
            ImGui.TextColored(ThemeColours.AccentTextMuted(Secondary), $"Previously picked: {config.LastWinner}");
    }

    private void DrawEntryProgress()
    {
        var total = Math.Max(1, config.Settings.EntryWindowSeconds);
        var remaining = State.SecondsRemaining;
        var fraction = (float)Math.Clamp(remaining / total, 0d, 1d);

        using (ImRaii.PushColor(ImGuiCol.PlotHistogram, ThemeColours.AccentText(Secondary)))
            ImGui.ProgressBar(fraction, new Vector2(-1f, ImGui.GetFrameHeight() * 0.6f), $"{remaining:F0}s left");
    }

    private void DrawControls()
    {
        DrawResolutionMode();

        var spacing = ImGui.GetStyle().ItemSpacing.X;
        var buttonWidth = (ImGui.GetContentRegionAvail().X - spacing) * 0.5f;
        var buttonSize = new Vector2(buttonWidth, ImGui.GetFrameHeight() * 1.4f);

        DrawStartStopButton(buttonSize);
        ImGui.SameLine();
        DrawClearMemoryButton(buttonSize);

        DrawPassButton(buttonSize);
        ImGui.SameLine();
        DrawCopyButton(buttonSize);
    }

    private void DrawResolutionMode()
    {
        ResolutionControls.Draw(config);

        ImGuiHelpers.ScaledDummy(4f);
        ImGui.Separator();
        ImGuiHelpers.ScaledDummy(4f);
    }

    private void DrawStartStopButton(Vector2 size)
    {
        if (State.IsActive)
        {
            using (UIHelper.PushRedButtonColours())
            {
                if (UIHelper.IconTextButton(FontAwesomeIcon.Stop, "Cancel Round", size, "##CancelRound"))
                    rounds.Stop();
            }

            return;
        }

        using (UIHelper.PushGreenButtonColours())
        {
            if (UIHelper.IconTextButton(FontAwesomeIcon.Play, "Start Round", size, "##StartRound"))
                rounds.Start();
        }
    }

    private void DrawClearMemoryButton(Vector2 size)
    {
        if (UIHelper.IconTextButton(FontAwesomeIcon.Eraser, "Clear Memory", size, "##ClearMemory"))
            config.ClearLastWinners();

        if (ImGui.IsItemHovered())
            ImGui.SetTooltip("Forgets who was picked last round, so anyone can be picked again.");
    }

    private void DrawPassButton(Vector2 size)
    {
        var canPass = rounds.CanPass();

        using (ImRaii.Disabled(!canPass))
        using (UIHelper.PushAmberButtonColours())
        {
            if (UIHelper.IconTextButton(FontAwesomeIcon.ArrowRight, "Pass Pick", size, "##PassPick"))
                BeginPass();
        }

        if (ImGui.IsItemHovered(ImGuiHoveredFlags.AllowWhenDisabled))
        {
            ImGui.SetTooltip(canPass
                ? "Hands the pick to the next eligible roller."
                : "Nothing to pass. Jackpot rounds cannot be passed.");
        }
    }

    private void DrawCopyButton(Vector2 size)
    {
        var hasResult = State.Result is { Winners.Count: > 0 };

        using (ImRaii.Disabled(!hasResult))
        {
            if (UIHelper.IconTextButton(FontAwesomeIcon.Copy, "Copy Result", size, "##CopyResult") && State.Result is { } result)
                ImGui.SetClipboardText(announcements.BuildResultsText(result));
        }

        if (ImGui.IsItemHovered(ImGuiHoveredFlags.AllowWhenDisabled))
            ImGui.SetTooltip("Copies the result line to the clipboard, ready to paste into chat.");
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

        showPassPicker = true;
    }

    private void DrawResult(RoundResult result)
    {
        if (result.Winners.Count == 0)
        {
            ImGui.TextUnformatted("No pick was made this round.");
            return;
        }

        if (result.IsJackpot)
        {
            ImGui.TextColored(ThemeColours.AccentText(Secondary),
                $"Jackpot: {result.Asker} rolled {config.Settings.JackpotValue}.");
            return;
        }

        DrawPairing(result);
        ImGuiHelpers.ScaledDummy(4f);
        DrawPromptButtons(result);

        if (State.LastPrompt.Length > 0)
        {
            ImGuiHelpers.ScaledDummy(4f);
            ImGui.TextWrapped(State.LastPrompt);
        }

        if (result.StripList.Count > 0)
        {
            ImGuiHelpers.ScaledDummy(2f);
            ImGui.TextColored(ThemeColours.AccentTextMuted(Secondary),
                $"{config.Settings.StripLabel}: {string.Join(", ", result.StripList)}");
        }
    }

    private void DrawPairing(RoundResult result)
    {
        if (result.Winners.Count >= 2)
        {
            ImGui.TextColored(ThemeColours.AccentText(Secondary), result.Asker);
            ImGui.SameLine();
            ImGui.TextUnformatted($"({result.RollFor(result.Asker)}) asks");
            ImGui.SameLine();
            ImGui.TextColored(ThemeColours.AccentText(Secondary), result.Answerer);
            ImGui.SameLine();
            ImGui.TextUnformatted($"({result.RollFor(result.Answerer)}): truth or dare?");
            return;
        }

        ImGui.TextColored(ThemeColours.AccentText(Secondary), result.Asker);
        ImGui.SameLine();
        ImGui.TextUnformatted($"({result.RollFor(result.Asker)}) was picked.");
    }

    private void DrawPromptButtons(RoundResult result)
    {
        var size = UIHelper.CalcButtonSize(FontAwesomeIcon.Question, "Draw a Dare");

        if (UIHelper.IconTextButton(FontAwesomeIcon.Question, "Draw a Truth", size, "##DrawTruth"))
            rounds.DrawPrompt(PromptKind.Truth);

        ImGui.SameLine();

        if (UIHelper.IconTextButton(FontAwesomeIcon.Bolt, "Draw a Dare", size, "##DrawDare"))
            rounds.DrawPrompt(PromptKind.Dare);

        ImGui.SameLine();
        ImGui.TextColored(ThemeColours.AccentTextMuted(Secondary),
            $"or {string.Join(" and ", result.Winners)} can type " +
            $"{config.Settings.TriggerPrefix}truth / {config.Settings.TriggerPrefix}dare");
    }

    private void DrawRolls()
    {
        if (State.PlayerCount == 0)
        {
            ImGui.TextUnformatted("No rolls yet.");
            return;
        }

        using var table = ImRaii.Table("##RollsTable", 3, ImGuiTableFlags.RowBg | ImGuiTableFlags.BordersInnerH);
        if (!table.Success)
            return;

        ImGui.TableSetupColumn("Player", ImGuiTableColumnFlags.WidthStretch);
        ImGui.TableSetupColumn("Roll", ImGuiTableColumnFlags.WidthFixed, 70f * ImGuiHelpers.GlobalScale);
        ImGui.TableSetupColumn("", ImGuiTableColumnFlags.WidthFixed, 90f * ImGuiHelpers.GlobalScale);
        ImGui.TableHeadersRow();

        foreach (var roll in State.SortedDescending())
        {
            ImGui.TableNextRow();

            ImGui.TableNextColumn();
            ImGui.TextUnformatted(roll.Key);

            ImGui.TableNextColumn();
            ImGui.TextUnformatted(roll.Value.ToString());

            ImGui.TableNextColumn();
            DrawRollTag(roll.Key);
        }
    }

    private void DrawRollTag(string player)
    {
        if (State.Result is not { } result)
            return;

        if (result.BonusHits.ContainsKey(player))
        {
            ImGui.TextColored(ThemeColours.AccentText(Secondary), "Bonus");
            return;
        }

        if (config.Settings.AutoSkipPlayers.Contains(player, StringComparer.OrdinalIgnoreCase))
        {
            ImGui.TextDisabled("Skipped");
            return;
        }

        if (result.Winners.Contains(player, StringComparer.OrdinalIgnoreCase))
            ImGui.TextColored(ThemeColours.AccentText(Secondary), "Picked");
    }

    private void DrawStatistics()
    {
        ImGui.TextUnformatted($"Rounds all time: {config.Statistics.TotalRounds}");
        ImGui.TextUnformatted($"Rounds this session: {config.Statistics.SessionRounds}");

        using (ImRaii.Disabled(!rounds.HasSessionData))
        {
            if (UIHelper.IconTextButton(FontAwesomeIcon.Undo, "Reset Session", "##ResetSession"))
                rounds.ResetSession();
        }

        if (ImGui.IsItemHovered(ImGuiHoveredFlags.AllowWhenDisabled))
            ImGui.SetTooltip("Clears the rolls, the result, who was picked last, and the session count. All-time rounds are kept.");
    }

    private void DrawPassPicker()
    {
        if (showPassPicker)
        {
            ImGui.OpenPopup("##PassPicker");
            showPassPicker = false;
        }

        using var popup = ImRaii.Popup("##PassPicker");
        if (!popup.Success || State.Result is not { } result)
            return;

        ImGui.TextUnformatted("Which pick should be passed on?");
        ImGui.Separator();

        foreach (var winner in result.Winners.ToList())
        {
            if (!ImGui.Selectable($"{winner} ({result.RollFor(winner)})"))
                continue;

            rounds.PassPick(winner);
            ImGui.CloseCurrentPopup();
        }
    }

    private (FontAwesomeIcon Icon, Vector4 Colour, string Label, string Detail, string Note) DescribePhase()
    {
        var accent = ThemeColours.AccentText(Secondary);
        var muted = new Vector4(0.7f, 0.7f, 0.72f, 1f);
        var prefix = config.Settings.TriggerPrefix;

        return State.Phase switch
        {
            RoundPhase.Announcing => (FontAwesomeIcon.Bullhorn, accent, "ANNOUNCING", " - posting the rules",
                "The rules are going out to the room. Entry opens once the countdown finishes."),

            RoundPhase.Collecting => (FontAwesomeIcon.Dice, accent, "ENTRY OPEN", $" - {State.PlayerCount} rolled",
                config.Settings.RequireJoin
                    ? $"Players type {prefix}join and roll now. Only their first roll counts."
                    : "Players are rolling now. Only the first roll from each player counts."),

            RoundPhase.Closing => (FontAwesomeIcon.HourglassEnd, accent, "CLOSING", " - working out the result",
                "Entry has closed. Working out who was picked from the rolls that came in."),

            RoundPhase.Resolved => (FontAwesomeIcon.CheckCircle, accent, "RESOLVED", $" - {State.PlayerCount} rolled",
                "The round is done and the result is below. Start another whenever you are ready."),

            RoundPhase.Recovered => (FontAwesomeIcon.LifeRing, accent, "RECOVERED", $" - {State.PlayerCount} rolled",
                "This round was interrupted and brought back. The clock is stopped until you resolve or discard it."),

            _ => (FontAwesomeIcon.PauseCircle, muted, "IDLE", " - nothing running",
                config.Settings.EnableChatTriggers
                    ? $"Press Start Round to open entry, or type {prefix}tod in a watched channel."
                    : "Press Start Round to open entry. Chat triggers are switched off."),
        };
    }
}
