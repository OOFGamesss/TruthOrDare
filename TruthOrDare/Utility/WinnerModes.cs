using TruthOrDare.Models;

namespace TruthOrDare.Utility;

public static class WinnerModes
{
    public const int PairCount = 2;

    public static bool PicksPair(WinnerSelectionMode mode) =>
        mode is WinnerSelectionMode.HighestAsksLowest or WinnerSelectionMode.HighestAndLowest;

    public static string Label(WinnerSelectionMode mode) => mode switch
    {
        WinnerSelectionMode.HighestAsksLowest => "Highest asks lowest",
        WinnerSelectionMode.TopHighest => "Highest roller",
        WinnerSelectionMode.HighestAndLowest => "Highest and lowest",
        WinnerSelectionMode.BottomLowest => "Lowest roller",
        WinnerSelectionMode.Middle => "Middle roller",
        WinnerSelectionMode.Random => "Random player",
        _ => mode.ToString(),
    };

    public static string Description(WinnerSelectionMode mode) => mode switch
    {
        WinnerSelectionMode.HighestAsksLowest =>
            "The standard game. The highest roller sets a truth or a dare, and the lowest roller takes it.",
        WinnerSelectionMode.TopHighest => "The highest rollers are picked.",
        WinnerSelectionMode.HighestAndLowest => "Both ends of the board are picked.",
        WinnerSelectionMode.BottomLowest => "The lowest rollers are picked.",
        WinnerSelectionMode.Middle => "Whoever lands nearest the middle of the board is picked.",
        WinnerSelectionMode.Random => "Rolls decide entry only. The pick itself is random.",
        _ => "",
    };
}
