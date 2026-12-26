using System;
using System.Collections.Generic;

namespace TruthOrDare.Models;

/// <summary>The outcome of a resolved round plus its bonus prize hits.</summary>

[Serializable]
public class RoundResult
{

    public List<string> Winners { get; set; } = new();

    public Dictionary<string, int> Rolls { get; set; } = new();

    public Dictionary<string, BonusPrizeHit> BonusHits { get; set; } = new();

    public List<string> StripList { get; set; } = new();

    public List<string> AutoSkipped { get; set; } = new();

    public bool IsJackpot { get; set; }

    public string PassedFrom { get; set; } = "";

    public string PassedTo { get; set; } = "";

    public List<string> PreviouslyPicked { get; set; } = new();

    public string Asker => Winners.Count > 0 ? Winners[0] : "";
    public string Answerer => Winners.Count > 1 ? Winners[1] : "";

    public bool IsAsker(string player)
    {
        if (Winners.Count < 2)
            return false;

        return Asker.Equals(player, StringComparison.OrdinalIgnoreCase);
    }

    public int RollFor(string player) => Rolls.TryGetValue(player, out var roll) ? roll : 0;

    public void NormaliseLookups()
    {
        Rolls = new Dictionary<string, int>(Rolls, StringComparer.OrdinalIgnoreCase);
        BonusHits = new Dictionary<string, BonusPrizeHit>(BonusHits, StringComparer.OrdinalIgnoreCase);
    }
}

[Serializable]
public class BonusPrizeHit
{
    public int Roll { get; set; }
    public string Prize { get; set; } = "";
}
