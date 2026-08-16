using System;
using System.Collections.Generic;
using System.Linq;

namespace TruthOrDare.Models;

/// <summary>Every setting describing how a round is run.</summary>

[Serializable]
public class GameSettings
{
    public int EntryWindowSeconds { get; set; } = 60;
    public bool EnableEntryWarning { get; set; } = true;
    public int WarningAtSeconds { get; set; } = 10;
    public int MinimumPlayers { get; set; } = 2;
    public int RulesCountdownDelay { get; set; }

    public bool RequireJoin { get; set; }
    public bool EnableChatTriggers { get; set; } = true;
    public string TriggerPrefix { get; set; } = "!";
    public bool HostOnlyStart { get; set; } = true;

    public int NumberOfWinners { get; set; } = 1;
    public WinnerSelectionMode WinnerMode { get; set; } = WinnerSelectionMode.HighestAsksLowest;
    public bool PreventRepeatWinners { get; set; } = true;

    public bool EnableRandomDetection { get; set; } = true;
    public bool EnableDiceDetection { get; set; } = true;

    public bool AutoPostRules { get; set; } = true;
    public bool AutoPostCountdown { get; set; } = true;
    public bool AutoPostClosingCountdown { get; set; } = true;
    public bool AutoPostResults { get; set; } = true;
    public bool AutoPostPrompts { get; set; } = true;
    public string CustomMessage { get; set; } = "";

    public bool EnableJackpot { get; set; }
    public int JackpotValue { get; set; } = 666;
    public string JackpotRulesLine { get; set; } = "";

    public bool EnableBonusPrizes { get; set; }
    public List<BonusPrize> BonusPrizes { get; set; } = new();
    public string BonusPrizeRulesLine { get; set; } = "";

    public List<string> AutoSkipPlayers { get; set; } = new();
    public bool AutoSkipBlast { get; set; } = true;

    public bool EnableStripList { get; set; }
    public int StripThreshold { get; set; } = 100;
    public string StripLabel { get; set; } = "Forfeits";

    public PromptRating PromptRating { get; set; } = PromptRating.Tame;
    public int PromptNoRepeatCount { get; set; } = 15;

    public ChatChannelSettings ChatChannels { get; set; } = new();
    public AnnouncementTemplates Announcements { get; set; } = new();

    public GameSettings Clone()
    {
        var copy = (GameSettings)MemberwiseClone();
        copy.BonusPrizes = BonusPrizes.Select(p => p.Clone()).ToList();
        copy.AutoSkipPlayers = new List<string>(AutoSkipPlayers);
        copy.ChatChannels = ChatChannels.Clone();
        copy.Announcements = Announcements.Clone();
        return copy;
    }
}
