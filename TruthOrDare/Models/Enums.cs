namespace TruthOrDare.Models;

/// <summary>Shared enumerations covering winner selection, chat channels, prompt kind and rating, and round phase.</summary>

public enum WinnerSelectionMode
{
    HighestAsksLowest,
    TopHighest,
    HighestAndLowest,
    BottomLowest,
    Middle,
    Random,
}

public enum ChatChannelType
{
    Say,
    Yell,
    Shout,
    Party,
    FreeCompany,
    Linkshell1,
    Linkshell2,
    Linkshell3,
    Linkshell4,
    Linkshell5,
    Linkshell6,
    Linkshell7,
    Linkshell8,
    CrossWorldLinkshell1,
    CrossWorldLinkshell2,
    CrossWorldLinkshell3,
    CrossWorldLinkshell4,
    CrossWorldLinkshell5,
    CrossWorldLinkshell6,
    CrossWorldLinkshell7,
    CrossWorldLinkshell8,
    Echo,
    Alliance,
}

public enum PromptKind
{
    Truth,
    Dare,
}

public enum PromptRating
{
    Tame,
    Spicy,
    Both,
}

public enum RoundPhase
{
    Idle,
    Announcing,
    Collecting,
    Closing,
    Resolved,

    Recovered,
}
