using System;
using System.Collections.Generic;
using Dalamud.Interface;
using PluginUI.Components;
using PluginUI.Layout;
using PluginUI.Theme;
using TruthOrDare.Config;

namespace TruthOrDare.UI.Tabs;

/// <summary>Draws the guide: how a round runs, the slash commands, and the chat triggers.</summary>

public sealed class GuideTab
{
    private readonly Configuration config;

    public GuideTab(Configuration config)
    {
        this.config = config;
    }

    public event Action? RoundRequested;

    public void Draw()
    {
        DrawHowItWorks();

        using (var columns = UiColumns.Begin("reference", [1f, 1f]))
        {
            DrawCommands();
            columns.Next();
            DrawTriggers();
        }
    }

    private void DrawHowItWorks()
    {
        using var card = UiCard.Begin("how", CardStyle.Feature, "How a Round Runs", "From the first roll to the final dare.");
        if (!card.Success)
            return;

        if (card.HeaderAction("round", FontAwesomeIcon.ArrowRight, "Go to Round", Variant.Accent))
            RoundRequested?.Invoke();

        UiDivider.Draw();
        DrawSteps(BuildSteps());
    }

    private List<string> BuildSteps()
    {
        var settings = config.Settings;
        var prefix = settings.TriggerPrefix;
        var entry = settings.RequireJoin
            ? $"Players type {prefix}join, then /random. Rolls without a join are ignored."
            : "Players enter with /random. Every roll during the window counts.";

        var steps = new List<string>
        {
            $"The host starts a round here or by typing {prefix}tod in chat.",
            $"The plugin announces the game and opens entry for {settings.EntryWindowSeconds} seconds.",
            entry,
            "Only the first roll from each player is recorded.",
        };

        if (settings.EnableEntryWarning)
            steps.Add($"With {settings.WarningAtSeconds} seconds left, the plugin posts a warning.");

        steps.Add("When entry closes, the lowest roller picks truth or dare.");
        steps.Add("The highest roller sets the question or the dare.");
        steps.Add($"Stuck for an idea? {prefix}truth or {prefix}dare draws one from your list.");
        return steps;
    }

    private static void DrawSteps(List<string> steps)
    {
        var firstColumnCount = (steps.Count + 1) / 2;

        using var columns = UiColumns.Begin("steps", [1f, 1f]);
        for (var i = 0; i < steps.Count; i++)
        {
            if (i == firstColumnCount)
                columns.Next();

            UiNumberedStep.Draw(i + 1, steps[i]);
        }
    }

    private static void DrawCommands()
    {
        using var card = UiCard.Begin("commands", CardStyle.Feature, "Commands", "Quick shortcuts for your game.", stretch: true);
        if (!card.Success)
            return;

        UiDivider.Draw();
        UiKeyRow.Draw("/tod", "Opens this window");
        UiKeyRow.Draw("/tod config", "Opens this window on the settings section");
        UiKeyRow.Draw("/todstart", "Starts a round");
        UiKeyRow.Draw("/todstop", "Cancels the round in progress");
        UiKeyRow.Draw("/todstatus", "Prints the current state to your own chat log");
    }

    private void DrawTriggers()
    {
        using var card = UiCard.Begin("triggers", CardStyle.Feature, "Chat Triggers", "Let the chat join in.", stretch: true);
        if (!card.Success)
            return;

        var settings = config.Settings;
        var prefix = settings.TriggerPrefix;
        var startText = settings.HostOnlyStart ? "Starts a round, host only" : "Starts a round";
        var joinText = settings.RequireJoin ? "Enters the round" : "Enters the round, currently not required";
        var statusText = settings.EnableChatTriggers
            ? "Triggers are on. Choose which channels are watched under Settings, Chat Channels."
            : "Triggers are switched off under Settings, Game.";

        UiDivider.Draw();
        UiKeyRow.Draw($"{prefix}tod", startText);
        UiKeyRow.Draw($"{prefix}join", joinText);
        UiKeyRow.Draw($"{prefix}truth", "The asker draws a random truth");
        UiKeyRow.Draw($"{prefix}dare", "The asker draws a random dare");
        UiNotice.Draw(statusText);
    }}
