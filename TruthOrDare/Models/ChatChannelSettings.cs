using System;
using System.Collections.Generic;
using System.Linq;
using Newtonsoft.Json;

namespace TruthOrDare.Models;

/// <summary>Which chat channel each kind of announcement goes to, and which channels chat triggers are accepted from.</summary>

[Serializable]
public class ChatChannelSettings
{
    public ChatChannelType RulesChannel { get; set; } = ChatChannelType.Shout;
    public ChatChannelType ResultsChannel { get; set; } = ChatChannelType.Yell;
    public ChatChannelType StatusChannel { get; set; } = ChatChannelType.Shout;
    public ChatChannelType CountdownChannel { get; set; } = ChatChannelType.Shout;
    public ChatChannelType PromptChannel { get; set; } = ChatChannelType.Yell;

    public ChatChannelType Winner1Channel { get; set; } = ChatChannelType.Yell;
    public ChatChannelType Winner2Channel { get; set; } = ChatChannelType.Shout;
    public bool UseWinnerSpecificChannels { get; set; } = false;

    public ChatChannelType JackpotChannel { get; set; } = ChatChannelType.Yell;
    public ChatChannelType BonusPrizesChannel { get; set; } = ChatChannelType.Yell;

    [JsonProperty(ObjectCreationHandling = ObjectCreationHandling.Replace)]
    public List<ChatChannelType> TriggerChannels { get; set; } = new()
    {
        ChatChannelType.Say,
        ChatChannelType.Shout,
        ChatChannelType.Yell,
    };

    public bool RemoveDuplicateTriggerChannels()
    {
        var seen = new HashSet<ChatChannelType>();
        var deduplicated = TriggerChannels.Where(seen.Add).ToList();

        if (deduplicated.Count == TriggerChannels.Count)
            return false;

        TriggerChannels = deduplicated;
        return true;
    }

    private static readonly Dictionary<ChatChannelType, string> Commands = new()
    {
        [ChatChannelType.Say] = "/s",
        [ChatChannelType.Yell] = "/y",
        [ChatChannelType.Shout] = "/sh",
        [ChatChannelType.Party] = "/p",
        [ChatChannelType.Alliance] = "/a",
        [ChatChannelType.FreeCompany] = "/fc",
        [ChatChannelType.Linkshell1] = "/l1",
        [ChatChannelType.Linkshell2] = "/l2",
        [ChatChannelType.Linkshell3] = "/l3",
        [ChatChannelType.Linkshell4] = "/l4",
        [ChatChannelType.Linkshell5] = "/l5",
        [ChatChannelType.Linkshell6] = "/l6",
        [ChatChannelType.Linkshell7] = "/l7",
        [ChatChannelType.Linkshell8] = "/l8",
        [ChatChannelType.CrossWorldLinkshell1] = "/cwl1",
        [ChatChannelType.CrossWorldLinkshell2] = "/cwl2",
        [ChatChannelType.CrossWorldLinkshell3] = "/cwl3",
        [ChatChannelType.CrossWorldLinkshell4] = "/cwl4",
        [ChatChannelType.CrossWorldLinkshell5] = "/cwl5",
        [ChatChannelType.CrossWorldLinkshell6] = "/cwl6",
        [ChatChannelType.CrossWorldLinkshell7] = "/cwl7",
        [ChatChannelType.CrossWorldLinkshell8] = "/cwl8",
        [ChatChannelType.Echo] = "/e",
    };

    public static string GetChannelCommand(ChatChannelType channel) =>
        Commands.TryGetValue(channel, out var command) ? command : "/sh";

    public static string GetChannelLabel(ChatChannelType channel) => channel switch
    {
        ChatChannelType.FreeCompany => "Free Company",
        ChatChannelType.Linkshell1 => "Linkshell 1",
        ChatChannelType.Linkshell2 => "Linkshell 2",
        ChatChannelType.Linkshell3 => "Linkshell 3",
        ChatChannelType.Linkshell4 => "Linkshell 4",
        ChatChannelType.Linkshell5 => "Linkshell 5",
        ChatChannelType.Linkshell6 => "Linkshell 6",
        ChatChannelType.Linkshell7 => "Linkshell 7",
        ChatChannelType.Linkshell8 => "Linkshell 8",
        ChatChannelType.CrossWorldLinkshell1 => "Cross-world Linkshell 1",
        ChatChannelType.CrossWorldLinkshell2 => "Cross-world Linkshell 2",
        ChatChannelType.CrossWorldLinkshell3 => "Cross-world Linkshell 3",
        ChatChannelType.CrossWorldLinkshell4 => "Cross-world Linkshell 4",
        ChatChannelType.CrossWorldLinkshell5 => "Cross-world Linkshell 5",
        ChatChannelType.CrossWorldLinkshell6 => "Cross-world Linkshell 6",
        ChatChannelType.CrossWorldLinkshell7 => "Cross-world Linkshell 7",
        ChatChannelType.CrossWorldLinkshell8 => "Cross-world Linkshell 8",
        _ => channel.ToString(),
    };

    public ChatChannelSettings Clone() => new()
    {
        RulesChannel = RulesChannel,
        ResultsChannel = ResultsChannel,
        StatusChannel = StatusChannel,
        CountdownChannel = CountdownChannel,
        PromptChannel = PromptChannel,
        Winner1Channel = Winner1Channel,
        Winner2Channel = Winner2Channel,
        UseWinnerSpecificChannels = UseWinnerSpecificChannels,
        JackpotChannel = JackpotChannel,
        BonusPrizesChannel = BonusPrizesChannel,
        TriggerChannels = new List<ChatChannelType>(TriggerChannels),
    };
}
