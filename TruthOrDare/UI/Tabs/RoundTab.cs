using PluginUI.Layout;
using TruthOrDare.Actions;
using TruthOrDare.Config;
using TruthOrDare.Services;
using TruthOrDare.State;

namespace TruthOrDare.UI.Tabs;

/// <summary>Draws the live round panel: status, controls, the roll list, and the resolved result.</summary>

public sealed partial class RoundTab
{
    private readonly Configuration config;
    private readonly RoundService rounds;
    private readonly AnnouncementService announcements;
    private readonly PlayerTargeter targeter;

    public RoundTab(Configuration config, RoundService rounds, AnnouncementService announcements, PlayerTargeter targeter)
    {
        this.config = config;
        this.rounds = rounds;
        this.announcements = announcements;
        this.targeter = targeter;
    }

    private RoundState State => rounds.State;

    public void Draw()
    {
        if (rounds.HasRecovery)
            DrawRecoverySection();

        DrawStatusSection();

        if (State.Result is { } result)
            DrawResultSection(result);

        DrawMainColumns();
        DrawStatisticsSection();
    }

    private void DrawMainColumns()
    {
        using var columns = UiColumns.Begin("main", [27f, 16f]);
        DrawSetupSection();
        columns.Next();
        DrawRollsSection();
    }

    private static string Pluralise(int count, string noun) =>
        count == 1 ? $"{count} {noun}" : $"{count} {noun}s";
}
