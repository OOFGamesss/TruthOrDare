using System;
using System.Linq;
using Dalamud.Bindings.ImGui;
using Dalamud.Interface;
using Dalamud.Interface.Utility;
using Dalamud.Interface.Utility.Raii;
using TruthOrDare.Models;
using TruthOrDare.UI.Components;
using TruthOrDare.Utility;

namespace TruthOrDare.UI.Tabs;

/// <summary>Draws the optional extras: the jackpot, bonus prizes, the auto-skip list, and the forfeit list.</summary>

public sealed partial class SettingsTab
{
    private int newBonusNumber = 100;
    private string newBonusPrize = "";
    private string newAutoSkipName = "";

    public void DrawExtrasSection()
    {
        ImGuiHelpers.ScaledDummy(4f);

        card.Draw("##JackpotCard", "Jackpot", Primary, Secondary, DrawJackpot);
        card.Draw("##BonusCard", "Bonus Prizes", Primary, Secondary, DrawBonusPrizes);
        card.Draw("##AutoSkipCard", "Auto-Skip List", Primary, Secondary, DrawAutoSkip);
        card.Draw("##ForfeitCard", "Forfeit List", Primary, Secondary, DrawForfeitList);
    }

    private void DrawJackpot()
    {
        ImGui.TextWrapped("Landing this exact number overrides the normal result. Jackpot rounds cannot be passed on.");
        ImGuiHelpers.ScaledDummy(4f);

        var enabled = Settings.EnableJackpot;
        if (SettingsControls.Switch("Enable the jackpot", ref enabled, ThemeColours.AccentText(Secondary)))
        {
            Settings.EnableJackpot = enabled;
            config.Save();
        }

        using (ImRaii.Disabled(!Settings.EnableJackpot))
        {
            ImGui.Indent();

            var value = Settings.JackpotValue;
            if (SettingsControls.IntField("Jackpot roll", ref value, 1, 999))
            {
                Settings.JackpotValue = value;
                config.Save();
            }

            var line = Settings.JackpotRulesLine;
            if (SettingsControls.TextField("Extra rules line", ref line, 512,
                    "Posted with the rules while the jackpot is on. Leave empty to skip it."))
            {
                Settings.JackpotRulesLine = line;
                config.Save();
            }

            ImGui.Unindent();
        }
    }

    private void DrawBonusPrizes()
    {
        ImGui.TextWrapped("Prizes for landing an exact number. These are announced on their own and do not affect who is picked.");
        ImGuiHelpers.ScaledDummy(4f);

        var enabled = Settings.EnableBonusPrizes;
        if (SettingsControls.Switch("Enable bonus prizes", ref enabled, ThemeColours.AccentText(Secondary)))
        {
            Settings.EnableBonusPrizes = enabled;
            config.Save();
        }

        using (ImRaii.Disabled(!Settings.EnableBonusPrizes))
        {
            ImGui.Indent();

            DrawBonusPrizeList();
            ImGuiHelpers.ScaledDummy(4f);
            DrawBonusPrizeAddRow();

            var line = Settings.BonusPrizeRulesLine;
            if (SettingsControls.TextField("Extra rules line", ref line, 512,
                    "Posted with the rules while bonus prizes are on. Leave empty to skip it."))
            {
                Settings.BonusPrizeRulesLine = line;
                config.Save();
            }

            ImGui.Unindent();
        }
    }

    private void DrawBonusPrizeList()
    {
        if (Settings.BonusPrizes.Count == 0)
        {
            ImGui.TextDisabled("No bonus prizes set.");
            return;
        }

        using var table = ImRaii.Table("##BonusPrizes", 3, ImGuiTableFlags.RowBg);
        if (!table.Success)
            return;

        ImGui.TableSetupColumn("Roll", ImGuiTableColumnFlags.WidthFixed, 70f * ImGuiHelpers.GlobalScale);
        ImGui.TableSetupColumn("Prize", ImGuiTableColumnFlags.WidthStretch);
        ImGui.TableSetupColumn("", ImGuiTableColumnFlags.WidthFixed, ImGui.GetFrameHeight() * 1.6f);
        ImGui.TableHeadersRow();

        foreach (var prize in Settings.BonusPrizes.ToList())
        {
            using var id = ImRaii.PushId($"bonus_{prize.Number}");

            ImGui.TableNextRow();

            ImGui.TableNextColumn();
            ImGui.TextUnformatted(prize.Number.ToString());

            ImGui.TableNextColumn();
            ImGui.TextUnformatted(string.IsNullOrWhiteSpace(prize.Prize) ? "(no label)" : prize.Prize);

            ImGui.TableNextColumn();
            if (UIHelper.IconTextButton(FontAwesomeIcon.Times, "", "##removeBonus"))
            {
                Settings.BonusPrizes.Remove(prize);
                config.Save();
            }
        }
    }

    private void DrawBonusPrizeAddRow()
    {
        var buttonSize = UIHelper.CalcButtonSize(FontAwesomeIcon.Plus, "Add");
        var numberWidth = 90f * ImGuiHelpers.GlobalScale;
        var spacing = ImGui.GetStyle().ItemSpacing.X;

        ImGui.SetNextItemWidth(numberWidth);
        ImGui.InputInt("##bonusNumber", ref newBonusNumber, 0);
        newBonusNumber = Math.Clamp(newBonusNumber, 1, 999);

        ImGui.SameLine();
        var available = ImGui.GetContentRegionAvail().X;
        ImGui.SetNextItemWidth(Math.Min(available - buttonSize.X - spacing, SettingsControls.TextWidth(available)));
        ImGui.InputTextWithHint("##bonusPrize", "Prize, for example 100k gil", ref newBonusPrize, 128);

        ImGui.SameLine();

        var duplicate = Settings.BonusPrizes.Any(p => p.Number == newBonusNumber);
        using (ImRaii.Disabled(duplicate))
        using (UIHelper.PushGreenButtonColours())
        {
            if (UIHelper.IconTextButton(FontAwesomeIcon.Plus, "Add", buttonSize, "##addBonus") && !duplicate)
            {
                Settings.BonusPrizes.Add(new BonusPrize { Number = newBonusNumber, Prize = newBonusPrize.Trim() });
                newBonusPrize = "";
                config.Save();
            }
        }

        if (duplicate && ImGui.IsItemHovered(ImGuiHoveredFlags.AllowWhenDisabled))
            ImGui.SetTooltip($"{newBonusNumber} already has a prize.");
    }

    private void DrawAutoSkip()
    {
        ImGui.TextWrapped("Players here are passed over when picking, even if their roll would have won. Their rolls still count towards the round.");
        ImGuiHelpers.ScaledDummy(4f);

        var blast = Settings.AutoSkipBlast;
        if (SettingsControls.Toggle("Name skipped players in chat", ref blast,
                "Posts a line listing any auto-skipped player who rolled this round."))
        {
            Settings.AutoSkipBlast = blast;
            config.Save();
        }

        ImGuiHelpers.ScaledDummy(4f);
        DrawAutoSkipList();
        ImGuiHelpers.ScaledDummy(4f);
        DrawAutoSkipAddRow();
    }

    private void DrawAutoSkipList()
    {
        if (Settings.AutoSkipPlayers.Count == 0)
        {
            ImGui.TextDisabled("Nobody is being skipped.");
            return;
        }

        foreach (var name in Settings.AutoSkipPlayers.ToList())
        {
            using var id = ImRaii.PushId($"skip_{name}");

            if (UIHelper.IconTextButton(FontAwesomeIcon.Times, "", "##removeSkip"))
            {
                Settings.AutoSkipPlayers.Remove(name);
                config.Save();
            }

            ImGui.SameLine();
            ImGui.TextUnformatted(name);
        }
    }

    private void DrawAutoSkipAddRow()
    {
        var buttonSize = UIHelper.CalcButtonSize(FontAwesomeIcon.Plus, "Add");
        var spacing = ImGui.GetStyle().ItemSpacing.X;

        var available = ImGui.GetContentRegionAvail().X;
        ImGui.SetNextItemWidth(Math.Min(available - buttonSize.X - spacing, SettingsControls.TextWidth(available)));
        ImGui.InputTextWithHint("##skipName", "Character name", ref newAutoSkipName, 64);

        ImGui.SameLine();

        var canAdd = !string.IsNullOrWhiteSpace(newAutoSkipName) &&
                     !Settings.AutoSkipPlayers.Contains(newAutoSkipName.Trim(), StringComparer.OrdinalIgnoreCase);

        using (ImRaii.Disabled(!canAdd))
        using (UIHelper.PushGreenButtonColours())
        {
            if (UIHelper.IconTextButton(FontAwesomeIcon.Plus, "Add", buttonSize, "##addSkip") && canAdd)
            {
                Settings.AutoSkipPlayers.Add(newAutoSkipName.Trim());
                newAutoSkipName = "";
                config.Save();
            }
        }
    }

    private void DrawForfeitList()
    {
        ImGui.TextWrapped(
            "Names everyone who rolled at or under a threshold, alongside the result. " +
            "Off by default. Turn it on only if your venue runs that way.");

        ImGuiHelpers.ScaledDummy(4f);

        var enabled = Settings.EnableStripList;
        if (SettingsControls.Switch("Enable the forfeit list", ref enabled, ThemeColours.AccentText(Secondary)))
        {
            Settings.EnableStripList = enabled;
            config.Save();
        }

        using (ImRaii.Disabled(!Settings.EnableStripList))
        {
            ImGui.Indent();

            var threshold = Settings.StripThreshold;
            if (SettingsControls.IntField("Roll at or under", ref threshold, 1, 999))
            {
                Settings.StripThreshold = threshold;
                config.Save();
            }

            var label = Settings.StripLabel;
            if (SettingsControls.TextField("List label", ref label, 64,
                    "The word used before the names in the result line.", 200f))
            {
                Settings.StripLabel = label;
                config.Save();
            }

            ImGui.Unindent();
        }
    }
}
