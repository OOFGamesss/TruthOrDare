using System;
using System.Collections.Generic;
using System.Linq;
using Dalamud.Plugin;
using Dalamud.Plugin.Ipc;
using Dalamud.Plugin.Services;
using TruthOrDare.Config;
using TruthOrDare.Models;
using TruthOrDare.UI;
using TruthOrDare.UI.Components;

namespace TruthOrDare.IPC;

/// <summary>Pushes the host's round settings to GambaWhere, which lists them under Mini Games.</summary>

public sealed class GambaWhereRules : IDisposable
{
    private const string PluginName = "Truth or Dare";
    private const string Category = "Mini Games";
    private const string Gate = "GambaWhere.SubmitRules";

    private const int MaxRules = 10;
    private const int MaxLabelLength = 48;

    private static readonly TimeSpan PushInterval = TimeSpan.FromSeconds(1);

    private readonly ICallGateSubscriber<string, string, object, bool> submitRules;
    private readonly IFramework framework;
    private readonly IPluginLog log;
    private readonly Configuration config;
    private readonly MainWindow mainWindow;

    private DateTime nextPushUtc;

    public GambaWhereRules(
        IDalamudPluginInterface pluginInterface,
        IFramework framework,
        IPluginLog log,
        Configuration config,
        MainWindow mainWindow)
    {
        this.framework = framework;
        this.log = log;
        this.config = config;
        this.mainWindow = mainWindow;
        submitRules = pluginInterface.GetIpcSubscriber<string, string, object, bool>(Gate);

        this.framework.Update += OnFrameworkUpdate;
        nextPushUtc = DateTime.UtcNow;
    }

    private void OnFrameworkUpdate(IFramework framework)
    {
        if (!mainWindow.IsOpen)
        {
            nextPushUtc = DateTime.UtcNow;
            return;
        }

        if (DateTime.UtcNow < nextPushUtc)
            return;

        nextPushUtc = DateTime.UtcNow + PushInterval;
        PushRules();
    }

    private void PushRules()
    {
        try
        {
            submitRules.InvokeFunc(PluginName, Category, BuildPayload());
        }
        catch (Exception ex)
        {
            log.Debug($"GambaWhere SubmitRules IPC unavailable: {ex.Message}");
        }
    }

    private GambaWhereRulesPayload BuildPayload()
    {
        var settings = config.Settings;

        var rules = new List<GambaWhereRuleEntry>
        {
            Rule("Game", "Truth or Dare"),
            Rule("Entry Window", $"{settings.EntryWindowSeconds}s"),
            Rule("How to Enter", EntryInstruction(settings)),
            Rule("Resolution", ResolutionControls.Label(settings.WinnerMode)),
            Rule("Players Picked", PlayersPicked(settings)),
            Rule("Prompts", RatingLabel(settings.PromptRating)),
        };

        AddExtras(rules, settings);

        return new GambaWhereRulesPayload { Rules = rules.Take(MaxRules).ToList() };
    }

    private static string EntryInstruction(GameSettings settings)
    {
        var roll = RollCommand(settings);

        if (!settings.RequireJoin)
            return roll;

        return settings.EnableChatTriggers
            ? $"{settings.TriggerPrefix}join, then {roll}"
            : $"Join required, then {roll}";
    }

    private static string RollCommand(GameSettings settings) =>
        (settings.EnableRandomDetection, settings.EnableDiceDetection) switch
        {
            (true, true) => "/random or /dice",
            (false, true) => "/dice",
            _ => "/random",
        };

    private static int PlayersPicked(GameSettings settings)
    {
        var pairMode = settings.WinnerMode
            is WinnerSelectionMode.HighestAsksLowest
            or WinnerSelectionMode.HighestAndLowest;

        return pairMode ? 2 : settings.NumberOfWinners;
    }

    private static string RatingLabel(PromptRating rating) => rating switch
    {
        PromptRating.Spicy => "Spicy",
        PromptRating.Both => "Tame & Spicy",
        _ => "Tame",
    };

    private static void AddExtras(List<GambaWhereRuleEntry> rules, GameSettings settings)
    {
        if (settings.EnableJackpot)
            rules.Add(Rule("Jackpot", $"Roll {settings.JackpotValue}"));

        if (settings.EnableBonusPrizes && settings.BonusPrizes.Count > 0)
            rules.Add(Rule("Bonus Prizes", settings.BonusPrizes.Count));

        if (settings.EnableStripList)
            rules.Add(Rule(ForfeitLabel(settings), $"Roll {settings.StripThreshold} or under"));
    }

    private static string ForfeitLabel(GameSettings settings)
    {
        var label = settings.StripLabel.Trim();

        return label.Length is > 0 and <= MaxLabelLength ? label : "Forfeits";
    }

    private static GambaWhereRuleEntry Rule(string label, object value) =>
        new() { Label = label, Value = value };

    public void Dispose()
    {
        framework.Update -= OnFrameworkUpdate;
    }
}

public sealed class GambaWhereRulesPayload
{
    public List<GambaWhereRuleEntry> Rules { get; set; } = new();
}

public sealed class GambaWhereRuleEntry
{
    public string Label { get; set; } = string.Empty;

    public object? Value { get; set; }
}
