using System;
using Dalamud.Interface;
using Dalamud.Interface.Utility.Raii;
using PluginUI.Components;
using PluginUI.Layout;
using PluginUI.Theme;

namespace TruthOrDare.UI.Tabs;

public sealed partial class RoundTab
{
    private const float StatisticsStackWidth = 560f;
    private const string ResetLabel = "Reset Session";
    private const string ForgetLabel = "Forget Last Round";

    private void DrawStatisticsSection()
    {
        using var card = UiCard.Begin("statistics", CardStyle.Feature, "Statistics", "Round and session statistics");
        if (!card.Success)
            return;

        var buttonWidth = StatisticsButtonWidth();
        DrawResetButton(card, buttonWidth);

        using var columns = UiColumns.Begin("statisticsColumns", [5f, 0f, 6f, 0f, 0f], StatisticsStackWidth);
        UiStat.Draw($"{config.Statistics.TotalRounds}", "Rounds all time");

        columns.Next();
        UiDivider.DrawVertical();

        columns.Next();
        UiStat.Draw($"{config.Statistics.SessionRounds}", "Rounds this session");

        columns.Next();
        UiDivider.DrawVertical();

        columns.Next();
        DrawForgetButton(buttonWidth);
    }

    private static float StatisticsButtonWidth()
    {
        var resetWidth = UiButton.MeasureWidth(FontAwesomeIcon.Undo, ResetLabel, ButtonSize.Large);
        var forgetWidth = UiButton.MeasureWidth(FontAwesomeIcon.Eraser, ForgetLabel, ButtonSize.Large);
        return MathF.Max(resetWidth, forgetWidth);
    }

    private void DrawResetButton(in UiCard.Scope card, float width)
    {
        const string tooltip =
            "Clears the rolls, the result, who was picked last, and the session count. All-time rounds are kept.";

        using var disabled = ImRaii.Disabled(!rounds.HasSessionData);
        if (card.HeaderAction("reset", FontAwesomeIcon.Undo, ResetLabel, Variant.Secondary, ButtonSize.Large, tooltip, width))
            rounds.ResetSession();
    }

    private void DrawForgetButton(float width)
    {
        const string tooltip = "Forgets who was picked last round, so anyone can be picked again.";
        if (UiButton.Draw("forget", FontAwesomeIcon.Eraser, ForgetLabel, Variant.Secondary, ButtonSize.Large, tooltip: tooltip, minimumWidth: width))
            config.ClearLastWinners();
    }
}
