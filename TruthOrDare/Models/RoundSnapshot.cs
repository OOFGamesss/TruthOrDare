using System;
using System.Collections.Generic;

namespace TruthOrDare.Models;

/// <summary>A plain copy of the round in progress with its recorded rolls.</summary>

[Serializable]
public class RoundSnapshot
{

    public DateTime SavedAt { get; set; }

    public RoundPhase Phase { get; set; } = RoundPhase.Idle;

    public bool WarningPosted { get; set; }
    public bool ClosingCountdownPosted { get; set; }
    public bool ClosingQueued { get; set; }

    public List<RecordedRoll> Rolls { get; set; } = new();

    public List<string> Joined { get; set; } = new();

    public RoundResult? Result { get; set; }
    public string LastPrompt { get; set; } = "";

    public List<string> PendingMessages { get; set; } = new();

    public List<string> RecentPromptIds { get; set; } = new();
}

[Serializable]
public class RecordedRoll
{
    public string Player { get; set; } = "";
    public string World { get; set; } = "";
    public int Value { get; set; }
}
