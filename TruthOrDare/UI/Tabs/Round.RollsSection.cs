using System;
using System.Linq;
using Dalamud.Bindings.ImGui;
using Dalamud.Interface;
using Dalamud.Interface.Utility.Raii;
using PluginUI.Components;
using PluginUI.Layout;
using PluginUI.Theme;
using TruthOrDare.Models;

namespace TruthOrDare.UI.Tabs;

public sealed partial class RoundTab
{
    private const float RollListHeight = 210f;

    private void DrawRollsSection()
    {
        using var card = UiCard.Begin("rolls", CardStyle.Feature, "Rolls", RollsSubtitle(), $"{State.PlayerCount}", stretch: true);
        if (!card.Success)
            return;

        UiDivider.Draw();

        using (var list = UiScrollArea.Begin("list", RollListHeight))
        {
            if (list.Success)
                DrawRolls();
        }

        using (card.BeginFooter())
            DrawCopyButton();
    }

    private string RollsSubtitle() => State.Phase switch
    {
        RoundPhase.Announcing => "Entry opens after the countdown",
        RoundPhase.Collecting => $"{State.SecondsRemaining:F0} seconds left",
        RoundPhase.Closing => "Countdown complete",
        RoundPhase.Resolved => "Countdown complete",
        RoundPhase.Recovered => "The clock is stopped",
        _ => "Roll results and player activity",
    };

    private void DrawRolls()
    {
        if (State.PlayerCount == 0)
        {
            DrawNoRolls();
            return;
        }

        var target = targeter.CurrentTarget();
        foreach (var roll in State.SortedDescending())
            DrawRoll(roll.Key, roll.Value, target);
    }

    private void DrawNoRolls()
    {
        var text = State.IsActive
            ? "Waiting for players to roll. Only each player's first roll will count."
            : "Start a round to begin accepting player rolls. Results will appear here as players roll.";

        UiEmptyState.Draw(FontAwesomeIcon.DiceFive, "No rolls yet", text);
    }

    private void DrawRoll(string player, int roll, PlayerIdentity? target)
    {
        var identity = State.IdentityOf(player);
        var isTargeted = target is { } current && current.IsSamePlayer(identity);
        var isPicked = IsPicked(player);
        var isSkipped = IsSkipped(player);
        var hasBonus = HasBonus(player, roll);

        var nameTone = Tone.Primary;
        if (isSkipped)
            nameTone = Tone.Muted;
        if (isPicked)
            nameTone = Tone.Error;

        using var row = UiRow.BeginButton(player, isTargeted);
        if (row.IsClicked)
            targeter.Target(identity);

        if (isPicked)
            row.Dot(Tone.Error, "Picked");

        DrawBell(row, player);
        row.Icon(hasBonus ? FontAwesomeIcon.Star : FontAwesomeIcon.None, Tone.Highlight, hasBonus ? "Bonus" : "");
        row.Value($"{roll}", hasBonus ? Tone.Highlight : Tone.Secondary);
        row.FittedText(player, nameTone, RollTooltip(player, isSkipped));
    }

    private void DrawBell(in UiRow.Scope row, string player)
    {
        if (State.Result is not { IsJackpot: false } result)
            return;

        var icon = rounds.CanRemind(player) ? FontAwesomeIcon.Bell : FontAwesomeIcon.None;
        var tooltip = result.IsAsker(player)
            ? "Sends them a /tell to set the truth or dare."
            : "Sends them a /tell to pick truth or dare.";

        if (row.Action("remind", icon, tooltip))
            rounds.Remind(player);
    }

    private static string RollTooltip(string player, bool isSkipped)
    {
        var action = $"Click to target {player}.";
        return isSkipped ? $"Skipped. {action}" : action;
    }

    private bool IsPicked(string player)
    {
        if (State.Result is not { } result)
            return false;

        return result.Winners.Contains(player, StringComparer.OrdinalIgnoreCase);
    }

    private bool IsSkipped(string player)
    {
        if (State.Result == null)
            return false;

        return config.Settings.AutoSkipPlayers.Contains(player, StringComparer.OrdinalIgnoreCase);
    }

    private bool HasBonus(string player, int roll)
    {
        if (State.Result is { } result)
            return result.BonusHits.ContainsKey(player);

        return config.Settings.EnableBonusPrizes && config.Settings.BonusPrizes.Any(prize => prize.Number == roll);
    }

    private void DrawCopyButton()
    {
        const string tooltip = "Copies the result line to the clipboard, ready to paste into chat.";
        var hasResult = State.Result is { Winners.Count: > 0 };

        using var disabled = ImRaii.Disabled(!hasResult);
        var clicked = UiButton.Draw("copy", FontAwesomeIcon.Copy, "Copy Outcome Message", Variant.Secondary, ButtonSize.Large, true, tooltip);
        if (clicked && State.Result is { } result)
            ImGui.SetClipboardText(announcements.BuildResultsText(result));
    }
}
