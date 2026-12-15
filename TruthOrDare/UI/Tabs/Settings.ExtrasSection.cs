using System;
using System.Linq;
using Dalamud.Interface;
using Dalamud.Interface.Utility.Raii;
using PluginUI.Components;
using PluginUI.Layout;
using PluginUI.Theme;
using TruthOrDare.Models;

namespace TruthOrDare.UI.Tabs;

/// <summary>Draws the optional extras: the jackpot, bonus prizes, the auto-skip list, and the forfeit list.</summary>

public sealed partial class SettingsTab
{
    private const int HighestRoll = 999;
    private const int LongestRulesLine = 512;
    private const int LongestPrize = 128;
    private const int LongestName = 64;
    private const int LongestLabel = 64;
    private const float PrizeNumberWidth = 60f;
    private const float AddRowStackWidth = 300f;

    private int newBonusNumber = 100;
    private string newBonusPrize = "";
    private string newAutoSkipName = "";

    public void DrawExtrasSection()
    {
        using var columns = UiColumns.Begin("extras", [1f, 1f]);
        DrawJackpot();
        DrawAutoSkip();
        DrawForfeitList();

        columns.Next();
        DrawBonusPrizes();
    }

    private void DrawJackpot()
    {
        using var card = UiCard.Begin("jackpot", CardStyle.Panel, "Jackpot");
        if (!card.Success)
            return;

        UiText.Draw("Landing this exact number overrides the normal result. Jackpot rounds cannot be passed on.");
        DrawToggle("enabled", "Enable the jackpot", Settings.EnableJackpot, value => Settings.EnableJackpot = value);

        using var disabled = ImRaii.Disabled(!Settings.EnableJackpot);
        using var fields = UiColumns.Begin("jackpotFields", [4f, 5f], FieldStackWidth);
        DrawNumber("roll", "Jackpot roll", Settings.JackpotValue, 1, HighestRoll, value => Settings.JackpotValue = value);

        fields.Next();
        DrawTextField("rulesLine", "Extra rules line", Settings.JackpotRulesLine, LongestRulesLine,
            value => Settings.JackpotRulesLine = value,
            "Posted with the rules while the jackpot is on. Leave empty to skip it.");
    }

    private void DrawBonusPrizes()
    {
        using var card = UiCard.Begin("bonus", CardStyle.Panel, "Bonus Prizes", stretch: true);
        if (!card.Success)
            return;

        UiText.Draw("Prizes for landing an exact number. These are announced on their own and do not affect who is picked.");
        DrawToggle("enabled", "Enable bonus prizes", Settings.EnableBonusPrizes, value => Settings.EnableBonusPrizes = value);

        using var disabled = ImRaii.Disabled(!Settings.EnableBonusPrizes);
        DrawBonusPrizeList();
        DrawBonusPrizeAddRow();
        DrawTextField("rulesLine", "Extra rules line", Settings.BonusPrizeRulesLine, LongestRulesLine,
            value => Settings.BonusPrizeRulesLine = value,
            "Posted with the rules while bonus prizes are on. Leave empty to skip it.");
    }

    private void DrawBonusPrizeList()
    {
        if (Settings.BonusPrizes.Count == 0)
        {
            UiText.Draw("No bonus prizes set.", Tone.Muted);
            return;
        }

        UiRow.DrawHeader("ROLL", PrizeNumberWidth, "PRIZE");

        BonusPrize? removed = null;
        using (UiList.Begin())
        {
            for (var i = 0; i < Settings.BonusPrizes.Count; i++)
            {
                if (DrawBonusPrize(i, Settings.BonusPrizes[i]))
                    removed = Settings.BonusPrizes[i];
            }
        }

        if (removed == null)
            return;

        Settings.BonusPrizes.Remove(removed);
        config.Save();
    }

    private static bool DrawBonusPrize(int index, BonusPrize prize)
    {
        var label = string.IsNullOrWhiteSpace(prize.Prize) ? "(no label)" : prize.Prize;

        using var row = UiRow.Begin($"{index}");
        row.Cell($"{prize.Number}", PrizeNumberWidth, Tone.Primary);
        var isRemoved = row.Action("remove", FontAwesomeIcon.Times, "Removes this prize");
        row.Text(label, Tone.Secondary);
        return isRemoved;
    }

    private void DrawBonusPrizeAddRow()
    {
        var isDuplicate = Settings.BonusPrizes.Any(prize => prize.Number == newBonusNumber);
        var tooltip = isDuplicate ? $"{newBonusNumber} already has a prize." : "";

        using var columns = UiColumns.Begin("addPrize", [2f, 4f, 0f], AddRowStackWidth);
        UiNumberField.Draw("roll", "Roll", ref newBonusNumber, 1, HighestRoll);

        columns.Next();
        UiTextField.Draw("prize", "Prize", ref newBonusPrize, LongestPrize, "Prize, for example 100k gil");

        columns.NextBelowLabel();
        using var disabled = ImRaii.Disabled(isDuplicate);
        if (!UiButton.Draw("add", FontAwesomeIcon.Plus, "Add", Variant.Positive, tooltip: tooltip))
            return;

        Settings.BonusPrizes.Add(new BonusPrize { Number = newBonusNumber, Prize = newBonusPrize.Trim() });
        newBonusPrize = "";
        config.Save();
    }

    private void DrawAutoSkip()
    {
        using var card = UiCard.Begin("autoSkip", CardStyle.Panel, "Auto-Skip List");
        if (!card.Success)
            return;

        UiText.Draw("Players here are passed over when picking, even if their roll would have won. Their rolls still count towards the round.");
        DrawToggle("blast", "Name skipped players in chat", Settings.AutoSkipBlast,
            value => Settings.AutoSkipBlast = value,
            "Posts a line listing any auto-skipped player who rolled this round.");

        DrawAutoSkipList();
        DrawAutoSkipAddRow();
    }

    private void DrawAutoSkipList()
    {
        if (Settings.AutoSkipPlayers.Count == 0)
        {
            UiText.Draw("Nobody is being skipped.", Tone.Muted);
            return;
        }

        var removed = "";
        using (UiList.Begin())
        {
            foreach (var name in Settings.AutoSkipPlayers)
            {
                if (DrawAutoSkipPlayer(name))
                    removed = name;
            }
        }

        if (removed.Length == 0)
            return;

        Settings.AutoSkipPlayers.Remove(removed);
        config.Save();
    }

    private static bool DrawAutoSkipPlayer(string name)
    {
        using var row = UiRow.Begin(name);
        var isRemoved = row.Action("remove", FontAwesomeIcon.Times, "Stops skipping this player");
        row.FittedText(name, Tone.Primary);
        return isRemoved;
    }

    private void DrawAutoSkipAddRow()
    {
        var name = newAutoSkipName.Trim();
        var isListed = Settings.AutoSkipPlayers.Contains(name, StringComparer.OrdinalIgnoreCase);
        var canAdd = name.Length > 0 && !isListed;

        using var columns = UiColumns.Begin("addSkip", [1f, 0f], AddRowStackWidth);
        UiTextField.Draw("name", "", ref newAutoSkipName, LongestName, "Character name");

        columns.Next();
        using var disabled = ImRaii.Disabled(!canAdd);
        if (!UiButton.Draw("add", FontAwesomeIcon.Plus, "Add", Variant.Positive))
            return;

        Settings.AutoSkipPlayers.Add(name);
        newAutoSkipName = "";
        config.Save();
    }

    private void DrawForfeitList()
    {
        using var card = UiCard.Begin("forfeit", CardStyle.Panel, "Forfeit List");
        if (!card.Success)
            return;

        UiText.Draw(
            "Names everyone who rolled at or under a threshold, alongside the result. " +
            "Off by default. Turn it on only if your venue runs that way.");

        DrawToggle("enabled", "Enable the forfeit list", Settings.EnableStripList, value => Settings.EnableStripList = value);

        using var disabled = ImRaii.Disabled(!Settings.EnableStripList);
        using var fields = UiColumns.Begin("forfeitFields", [1f, 1f], FieldStackWidth);
        DrawNumber("threshold", "Roll at or under", Settings.StripThreshold, 1, HighestRoll, value => Settings.StripThreshold = value);

        fields.Next();
        DrawTextField("label", "List label", Settings.StripLabel, LongestLabel,
            value => Settings.StripLabel = value,
            "The word used before the names in the result line.");
    }
}
