using System;
using System.Collections.Generic;
using System.Linq;
using Dalamud.Plugin.Services;
using TruthOrDare.Actions;
using TruthOrDare.Config;
using TruthOrDare.Events;
using TruthOrDare.Models;
using TruthOrDare.State;
using TruthOrDare.Utility;

namespace TruthOrDare.Services;

/// <summary>Drives a round from start to finish.</summary>

public sealed class RoundService : IDisposable
{
    private readonly Configuration config;
    private readonly RoundState state;
    private readonly WinnerResolver resolver;
    private readonly AnnouncementService announcements;
    private readonly PromptService prompts;
    private readonly PlayerInfoService playerInfo;
    private readonly RoundPersistence persistence;
    private readonly MessageQueue queue;
    private readonly IFramework framework;
    private readonly IChatGui chatGui;
    private readonly IPluginLog log;

    public RoundService(
        Configuration config,
        RoundState state,
        WinnerResolver resolver,
        AnnouncementService announcements,
        PromptService prompts,
        PlayerInfoService playerInfo,
        RoundPersistence persistence,
        MessageQueue queue,
        IFramework framework,
        IChatGui chatGui,
        IPluginLog log)
    {
        this.config = config;
        this.state = state;
        this.resolver = resolver;
        this.announcements = announcements;
        this.prompts = prompts;
        this.playerInfo = playerInfo;
        this.persistence = persistence;
        this.queue = queue;
        this.framework = framework;
        this.chatGui = chatGui;
        this.log = log;

        this.queue.MessageSent += OnMessageSent;
        this.framework.Update += OnFrameworkUpdate;
    }

    public RoundState State => state;

    private GameSettings Settings => config.Settings;

    public void Start()
    {
        if (state.IsRecovered)
        {
            chatGui.PrintError("[ToD] A recovered round is waiting. Resolve or discard it first.");
            return;
        }

        if (state.IsActive)
        {
            chatGui.PrintError("[ToD] A round is already running.");
            return;
        }

        playerInfo.RememberLocalPlayer();

        state.Reset();
        queue.Clear();

        if (Settings.AutoPostRules)
            announcements.PostRules();

        BeginEntry();
    }

    private void BeginEntry()
    {
        if (!Settings.AutoPostCountdown)
        {
            OpenEntryWindow();
            return;
        }

        state.Phase = RoundPhase.Announcing;
        announcements.PostCountdown();
        chatGui.Print("[ToD] Round starting, counting down.");
    }

    public void Stop()
    {
        if (!state.IsActive)
        {
            chatGui.PrintError("[ToD] No round is running.");
            return;
        }

        queue.Clear();
        state.Reset();
        chatGui.Print("[ToD] Round cancelled.");
    }

    public bool HasRecovery => state.IsRecovered || queue.Paused;

    public DateTime? RecoveredAt => persistence.RecoveredAt;

    public int HeldMessageCount => queue.Paused ? queue.Count : 0;

    public void ResumeRecovery()
    {
        if (!HasRecovery)
            return;

        queue.Paused = false;

        if (!state.IsRecovered)
            return;

        state.ClosingQueued = queue.Count > 0;
        state.Phase = RoundPhase.Closing;

        chatGui.Print($"[ToD] Resuming the recovered round with {state.PlayerCount} rolls.");
    }

    public void DiscardRecovery()
    {
        if (!HasRecovery)
            return;

        var hadRound = state.IsRecovered;

        queue.Clear();

        if (hadRound)
            state.Reset();

        persistence.Flush();

        chatGui.Print(hadRound
            ? "[ToD] Recovered round discarded."
            : "[ToD] Held announcements discarded, the last result is kept.");
    }

    public bool HasSessionData =>
        state.IsActive
        || state.PlayerCount > 0
        || state.Result != null
        || config.LastWinner.Length > 0
        || config.LastWinners.Count > 0
        || config.Statistics.SessionRounds > 0;

    public void ResetSession()
    {
        queue.Clear();
        state.Reset();

        config.LastWinner = "";
        config.LastWinners.Clear();
        config.Statistics.ResetSession();
        config.Save();

        chatGui.Print("[ToD] Session reset.");
    }

    public void PrintStatus()
    {
        chatGui.Print(state.Phase switch
        {
            RoundPhase.Idle => "[ToD] No round is running.",
            RoundPhase.Announcing => "[ToD] Counting down, entry opens shortly.",
            RoundPhase.Collecting => $"[ToD] Entry open, {state.SecondsRemaining:F0}s left, {state.PlayerCount} rolled.",
            RoundPhase.Closing => $"[ToD] Entry closed, working out the result from {state.PlayerCount} rolls.",
            RoundPhase.Resolved => $"[ToD] Last round: {DescribeResult()}",
            RoundPhase.Recovered => $"[ToD] A round of {state.PlayerCount} rolls was recovered. Resolve or discard it in /tod.",
            _ => "[ToD] No round is running.",
        });

        var previouslyPicked = PreviouslyPickedNames();
        if (previouslyPicked.Length > 0)
            chatGui.Print($"[ToD] Previously picked: {previouslyPicked}");
    }

    public void RecordRoll(PlayerIdentity roller, int value, int max)
    {
        var player = ResolveRoller(roller.Name);
        if (player.Length == 0)
            return;

        LogRoll(player, value, max);

        if (max > 0 || !state.IsCollecting)
            return;

        if (Settings.RequireJoin && !state.HasJoined(player))
        {
            log.Debug($"Ignored roll from {player}, who has not joined this round");
            return;
        }

        var identity = playerInfo.WithKnownWorld(new PlayerIdentity(player, roller.World));
        if (state.TryRecordRoll(player, value, identity.World))
            log.Debug($"Recorded roll: {player} = {value}");
    }

    private void LogRoll(string player, int value, int max)
    {
        if (max > 0)
        {
            log.Information(
                $"Ignored roll: {player} rolled {value} (max: {max}), only a plain /random counts");
            return;
        }

        log.Information($"Roll: {player} rolled {value}");
    }

    public void HandleTrigger(ChatTrigger trigger, string sender)
    {
        switch (trigger)
        {
            case ChatTrigger.StartRound:
                HandleStartTrigger(sender);
                break;
            case ChatTrigger.Join:
                HandleJoinTrigger(sender);
                break;
            case ChatTrigger.Truth:
                HandlePromptTrigger(PromptKind.Truth, sender);
                break;
            case ChatTrigger.Dare:
                HandlePromptTrigger(PromptKind.Dare, sender);
                break;
        }
    }

    public void PassPick(string playerToPass)
    {
        if (state.Result is not { } result)
            return;

        var replacement = resolver.PassPick(state, result, playerToPass);
        if (replacement.Length == 0)
        {
            chatGui.PrintError("[ToD] Nobody else is eligible to take this one.");
            return;
        }

        if (!result.PreviouslyPicked.Contains(playerToPass, StringComparer.OrdinalIgnoreCase))
            result.PreviouslyPicked.Add(playerToPass);

        RememberPicks(result);

        state.MarkChanged();

        announcements.PostResults(result, includeExtras: false);
        log.Debug($"Passed pick from {playerToPass} to {replacement}");
    }

    public bool CanPass() => resolver.CanPass(state, state.Result);

    public bool CanRemind(string player)
    {
        if (state.Phase != RoundPhase.Resolved)
            return false;

        if (state.Result is not { IsJackpot: false } result)
            return false;

        if (!result.Winners.Contains(player, StringComparer.OrdinalIgnoreCase))
            return false;

        return !playerInfo.IsLocalPlayer(player);
    }

    public void Remind(string player)
    {
        if (!CanRemind(player) || state.Result is not { } result)
            return;

        if (queue.Paused)
        {
            chatGui.PrintError("[ToD] Announcements are on hold. Resolve or discard the recovered round first.");
            return;
        }

        var identity = playerInfo.WithKnownWorld(state.IdentityOf(player));
        if (identity.World.Length == 0)
        {
            chatGui.PrintError($"[ToD] Cannot send a /tell to {player}, because their world is not known.");
            return;
        }

        if (!announcements.SendReminder(identity, result))
            chatGui.PrintError("[ToD] This reminder has no text. Add some under Settings, Announcements.");
    }

    public string DrawPrompt(PromptKind kind)
    {
        if (state.Result is not { } result)
            return "";

        var prompt = prompts.Draw(kind);
        if (prompt == null)
        {
            chatGui.PrintError($"[ToD] No {kind.ToString().ToLowerInvariant()} prompts are available for the current rating.");
            return "";
        }

        state.LastPrompt = prompt.Text;
        announcements.PostPrompt(kind, prompt.Text, result);
        return prompt.Text;
    }

    private void OnFrameworkUpdate(IFramework _)
    {
        switch (state.Phase)
        {
            case RoundPhase.Announcing:
                StepAnnouncing();
                break;
            case RoundPhase.Collecting:
                StepCollecting();
                break;
            case RoundPhase.Closing:
                StepClosing();
                break;
        }
    }

    private void StepAnnouncing()
    {
        if (queue.Count == 0)
            OpenEntryWindow();
    }

    private void StepCollecting()
    {
        var remaining = state.SecondsRemaining;

        if (!state.WarningPosted && Settings.EnableEntryWarning && remaining <= Settings.WarningAtSeconds)
        {
            state.WarningPosted = true;
            announcements.PostEntryWarning();
        }

        if (!state.ClosingCountdownPosted && Settings.AutoPostClosingCountdown && remaining <= ClosingCountdownLead())
        {
            state.ClosingCountdownPosted = true;
            announcements.PostClosing();
        }

        if (remaining <= 0d)
            BeginClosing();
    }

    private double ClosingCountdownLead()
    {
        var countdown = announcements.ClosingCountdownSeconds;
        if (countdown <= 0d)
            return 0d;

        return Math.Min(countdown + queue.EstimatedDrainSeconds, Math.Max(1, Settings.EntryWindowSeconds));
    }

    private void BeginClosing()
    {
        state.Phase = RoundPhase.Closing;
        state.EntryClosesAt = null;

        if (Settings.AutoPostResults)
            announcements.PostRollsClosed();

        state.ClosingQueued = true;
    }

    private void StepClosing()
    {
        if (state.ClosingQueued && queue.Count > 0)
            return;

        Resolve();
    }

    private void Resolve()
    {
        state.ClosingQueued = false;

        if (state.PlayerCount < Math.Max(1, Settings.MinimumPlayers))
        {
            chatGui.PrintError($"[ToD] Only {state.PlayerCount} rolled, so the round is void.");
            if (Settings.AutoPostResults)
                announcements.PostNotEnoughRolls();

            state.Reset();
            return;
        }

        var result = resolver.Resolve(state);
        state.Result = result;
        state.Phase = RoundPhase.Resolved;

        announcements.PostResults(result);

        config.Statistics.IncrementRounds();
        RememberPicks(result);

        log.Debug($"Round resolved. Picked: {string.Join(", ", result.Winners)}");
    }

    private void OpenEntryWindow()
    {
        state.Phase = RoundPhase.Collecting;
        state.WarningPosted = false;
        state.ClosingCountdownPosted = false;
        state.EntryClosesAt = DateTime.Now.AddSeconds(Math.Max(1, Settings.EntryWindowSeconds));

        chatGui.Print($"[ToD] Entry is open for {Settings.EntryWindowSeconds} seconds.");
    }

    private void OnMessageSent(string message)
    {
        if (state.Phase != RoundPhase.Announcing)
            return;

        if (message == announcements.GoMessage)
            OpenEntryWindow();
    }

    private void HandleStartTrigger(string sender)
    {
        if (Settings.HostOnlyStart && !playerInfo.IsLocalPlayer(sender))
        {
            log.Debug($"Ignored a start trigger from {sender}, who is not the host");
            return;
        }

        if (state.IsActive)
            return;

        Start();
    }

    private void HandleJoinTrigger(string sender)
    {
        if (!Settings.RequireJoin)
        {
            log.Information($"Ignored a join trigger from {sender}, joining is not required this round");
            return;
        }

        if (state.Phase is not (RoundPhase.Announcing or RoundPhase.Collecting))
        {
            log.Information($"Ignored a join trigger from {sender}, entry is not open (phase: {state.Phase})");
            return;
        }

        if (state.TryJoin(sender))
            log.Information($"{sender} joined the round");
    }

    private void HandlePromptTrigger(PromptKind kind, string sender)
    {
        if (state.Phase != RoundPhase.Resolved || state.Result is not { } result)
        {
            log.Information($"Ignored a {kind} trigger from {sender}, no round is resolved (phase: {state.Phase})");
            return;
        }

        if (result.Winners.Count > 0 && !result.Winners.Contains(sender, StringComparer.OrdinalIgnoreCase))
        {
            log.Information(
                $"Ignored a {kind} trigger from \"{sender}\", who was not picked this round. " +
                $"Picked: {string.Join(", ", result.Winners)}");
            return;
        }

        DrawPrompt(kind);
    }

    private void RememberPicks(RoundResult result)
    {
        if (result.Winners.Count > 0)
        {
            config.LastWinners = new List<string>(result.Winners);
            config.LastWinner = result.Winners[0];
        }

        config.Save();
    }

    public string PreviouslyPickedNames()
    {
        if (config.LastWinners.Count > 0)
            return string.Join(", ", config.LastWinners);

        return config.LastWinner;
    }

    private string ResolveRoller(string rawName)
    {
        if (PlayerNameNormaliser.IsSelfReference(rawName))
            return playerInfo.LocalPlayerName;

        return PlayerNameNormaliser.Normalise(rawName);
    }

    private string DescribeResult()
    {
        if (state.Result is not { } result || result.Winners.Count == 0)
            return "no result.";

        if (result.Winners.Count >= 2)
            return $"{result.Asker} ({result.RollFor(result.Asker)}) asks {result.Answerer} ({result.RollFor(result.Answerer)}).";

        return $"{result.Asker} ({result.RollFor(result.Asker)}).";
    }

    public void Dispose()
    {
        framework.Update -= OnFrameworkUpdate;
        queue.MessageSent -= OnMessageSent;
    }
}
