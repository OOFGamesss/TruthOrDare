using System;

namespace TruthOrDare.Models;

/// <summary>Counts of completed rounds, kept across sessions and for the current session.</summary>

[Serializable]
public class RoundStatistics
{
    public int TotalRounds { get; set; }
    public int SessionRounds { get; set; }

    public void IncrementRounds()
    {
        TotalRounds++;
        SessionRounds++;
    }

    public void ResetSession() => SessionRounds = 0;
}
