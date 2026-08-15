namespace TruthOrDare.Models;

/// <summary>The per-message values an announcement template can substitute in.</summary>

public sealed class PlaceholderContext
{
    public string WinnerName { get; set; } = "";
    public int WinnerRoll { get; set; }
    public int WinnerNumber { get; set; }
    public string WinnersList { get; set; } = "";
    public string OtherWinner { get; set; } = "";
    public int OtherRoll { get; set; }
    public string PassedFrom { get; set; } = "";
    public string Strippers { get; set; } = "";
    public string BonusPrizeWinners { get; set; } = "";
    public string AutoSkippedList { get; set; } = "";
    public string Asker { get; set; } = "";
    public string Answerer { get; set; } = "";
    public string Prompt { get; set; } = "";
}
