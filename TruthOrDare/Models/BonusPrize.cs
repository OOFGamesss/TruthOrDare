using System;

namespace TruthOrDare.Models;

/// <summary>A prize awarded for landing on an exact roll number, announced without affecting the round result.</summary>

[Serializable]
public class BonusPrize
{
    public int Number { get; set; }
    public string Prize { get; set; } = "";

    public BonusPrize Clone() => new() { Number = Number, Prize = Prize };
}
