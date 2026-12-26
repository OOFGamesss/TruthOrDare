using System;
using System.Collections.Generic;
using System.Linq;
using TruthOrDare.Models;

namespace TruthOrDare.State;

/// <summary>Everything about the round in progress.</summary>

public sealed class RoundState
{
    private readonly Dictionary<string, int> rolls = new(StringComparer.OrdinalIgnoreCase);
    private readonly Dictionary<string, int> rollOrder = new(StringComparer.OrdinalIgnoreCase);
    private readonly Dictionary<string, string> worlds = new(StringComparer.OrdinalIgnoreCase);
    private readonly HashSet<string> joined = new(StringComparer.OrdinalIgnoreCase);

    private int rollCounter;

    private RoundPhase phase = RoundPhase.Idle;
    private DateTime? entryClosesAt;
    private bool warningPosted;
    private bool closingCountdownPosted;
    private bool closingQueued;
    private RoundResult? result;
    private string lastPrompt = "";

    public int Revision { get; private set; }

    public RoundPhase Phase
    {
        get => phase;
        set => Set(ref phase, value);
    }

    public DateTime? EntryClosesAt
    {
        get => entryClosesAt;
        set => Set(ref entryClosesAt, value);
    }

    public bool WarningPosted
    {
        get => warningPosted;
        set => Set(ref warningPosted, value);
    }

    public bool ClosingCountdownPosted
    {
        get => closingCountdownPosted;
        set => Set(ref closingCountdownPosted, value);
    }

    public bool ClosingQueued
    {
        get => closingQueued;
        set => Set(ref closingQueued, value);
    }

    public RoundResult? Result
    {
        get => result;
        set => Set(ref result, value);
    }

    public string LastPrompt
    {
        get => lastPrompt;
        set => Set(ref lastPrompt, value);
    }

    public IReadOnlyDictionary<string, int> Rolls => rolls;
    public IReadOnlyCollection<string> Joined => joined;
    public int PlayerCount => rolls.Count;

    public bool IsActive => Phase is not (RoundPhase.Idle or RoundPhase.Resolved);
    public bool IsCollecting => Phase == RoundPhase.Collecting;

    public bool IsRecovered => Phase == RoundPhase.Recovered;

    public double SecondsRemaining =>
        EntryClosesAt is { } closes ? Math.Max(0d, (closes - DateTime.Now).TotalSeconds) : 0d;

    public bool TryRecordRoll(string player, int value, string world)
    {
        if (string.IsNullOrWhiteSpace(player) || rolls.ContainsKey(player))
            return false;

        rolls[player] = value;
        rollOrder[player] = rollCounter++;
        worlds[player] = world;
        Revision++;
        return true;
    }

    public bool TryJoin(string player)
    {
        if (string.IsNullOrWhiteSpace(player) || !joined.Add(player))
            return false;

        Revision++;
        return true;
    }

    public bool HasJoined(string player) => joined.Contains(player);

    public void MarkChanged() => Revision++;

    public int OrderOf(string player) =>
        rollOrder.TryGetValue(player, out var order) ? order : int.MaxValue;

    public PlayerIdentity IdentityOf(string player)
    {
        var world = worlds.TryGetValue(player, out var known) ? known : "";
        return new PlayerIdentity(player, world);
    }

    public List<KeyValuePair<string, int>> SortedDescending() =>
        rolls.OrderByDescending(r => r.Value).ThenBy(r => OrderOf(r.Key)).ToList();

    public List<KeyValuePair<string, int>> SortedAscending() =>
        rolls.OrderBy(r => r.Value).ThenBy(r => OrderOf(r.Key)).ToList();

    public RoundSnapshot Capture() => new()
    {
        Phase = phase,
        WarningPosted = warningPosted,
        ClosingCountdownPosted = closingCountdownPosted,
        ClosingQueued = closingQueued,
        Rolls = RollsByArrival(),
        Joined = joined.ToList(),
        Result = result,
        LastPrompt = lastPrompt,
    };

    public void Restore(RoundSnapshot snapshot)
    {
        Reset();

        foreach (var roll in snapshot.Rolls)
            TryRecordRoll(roll.Player, roll.Value, roll.World);

        foreach (var player in snapshot.Joined)
            TryJoin(player);

        snapshot.Result?.NormaliseLookups();

        warningPosted = snapshot.WarningPosted;
        closingCountdownPosted = snapshot.ClosingCountdownPosted;
        closingQueued = snapshot.ClosingQueued;
        result = snapshot.Result;
        lastPrompt = snapshot.LastPrompt;
        phase = snapshot.Phase;

        Revision++;
    }

    public void Reset()
    {
        rolls.Clear();
        rollOrder.Clear();
        worlds.Clear();
        joined.Clear();
        rollCounter = 0;

        phase = RoundPhase.Idle;
        entryClosesAt = null;
        warningPosted = false;
        closingCountdownPosted = false;
        closingQueued = false;
        result = null;
        lastPrompt = "";

        Revision++;
    }

    private List<RecordedRoll> RollsByArrival() =>
        rolls.OrderBy(r => OrderOf(r.Key))
            .Select(r => new RecordedRoll { Player = r.Key, World = IdentityOf(r.Key).World, Value = r.Value })
            .ToList();

    private void Set<T>(ref T field, T value)
    {
        if (EqualityComparer<T>.Default.Equals(field, value))
            return;

        field = value;
        Revision++;
    }
}
