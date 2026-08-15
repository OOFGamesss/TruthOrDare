using System;
using System.Linq;
using Dalamud.Plugin.Services;
using TruthOrDare.Actions;
using TruthOrDare.Config;
using TruthOrDare.Models;
using TruthOrDare.State;

namespace TruthOrDare.Services;

/// <summary>Keeps the live round on disk so a crash does not lose it.</summary>

public sealed class RoundPersistence : IDisposable
{
    private const double FlushIntervalMilliseconds = 1000d;

    private static readonly TimeSpan MaximumAge = TimeSpan.FromMinutes(30);

    private readonly Configuration config;
    private readonly RoundState state;
    private readonly PromptService prompts;
    private readonly MessageQueue queue;
    private readonly IFramework framework;
    private readonly IPluginLog log;

    private DateTime lastFlush = DateTime.MinValue;
    private DateTime? recoveredAt;

    private int savedRevision = -1;
    private int savedPromptRevision = -1;
    private int savedQueueCount = -1;

    public RoundPersistence(
        Configuration config,
        RoundState state,
        PromptService prompts,
        MessageQueue queue,
        IFramework framework,
        IPluginLog log)
    {
        this.config = config;
        this.state = state;
        this.prompts = prompts;
        this.queue = queue;
        this.framework = framework;
        this.log = log;

        this.framework.Update += OnFrameworkUpdate;
    }

    public DateTime? RecoveredAt => state.IsRecovered || queue.Paused ? recoveredAt : null;

    public void RestoreSavedRound()
    {
        if (config.SavedRound is not { } snapshot)
            return;

        prompts.RestoreRecent(snapshot.RecentPromptIds);
        MarkSaved();

        if (snapshot.Phase == RoundPhase.Idle)
            return;

        if (IsStale(snapshot))
        {

            Flush();
            return;
        }

        state.Restore(snapshot);
        queue.Restore(snapshot.PendingMessages);

        state.Phase = snapshot.Phase == RoundPhase.Resolved ? RoundPhase.Resolved : RoundPhase.Recovered;
        recoveredAt = snapshot.SavedAt;

        log.Information(
            $"Recovered a {snapshot.Phase} round saved at {snapshot.SavedAt:HH:mm:ss} " +
            $"with {state.PlayerCount} rolls and {queue.Count} unsent announcements.");
    }

    public void Flush()
    {
        config.SavedRound = BuildSnapshot();
        config.Save();

        lastFlush = DateTime.Now;
        MarkSaved();
    }

    private void OnFrameworkUpdate(IFramework _)
    {
        if (!IsDirty)
            return;

        if ((DateTime.Now - lastFlush).TotalMilliseconds < FlushIntervalMilliseconds)
            return;

        Flush();
    }

    private bool IsDirty =>
        state.Revision != savedRevision
        || prompts.Revision != savedPromptRevision
        || queue.Count != savedQueueCount;

    private bool IsStale(RoundSnapshot snapshot)
    {
        if (DateTime.Now - snapshot.SavedAt <= MaximumAge)
            return false;

        log.Information(
            $"Dropped a saved round from {snapshot.SavedAt:HH:mm:ss}, " +
            $"older than the {MaximumAge.TotalMinutes:F0} minute limit.");

        return true;
    }

    private RoundSnapshot BuildSnapshot()
    {
        var snapshot = state.Capture();

        snapshot.SavedAt = DateTime.Now;
        snapshot.PendingMessages = queue.Pending.ToList();
        snapshot.RecentPromptIds = prompts.RecentIds.ToList();

        return snapshot;
    }

    private void MarkSaved()
    {
        savedRevision = state.Revision;
        savedPromptRevision = prompts.Revision;
        savedQueueCount = queue.Count;
    }

    public void Dispose()
    {
        framework.Update -= OnFrameworkUpdate;

        Flush();
    }
}
