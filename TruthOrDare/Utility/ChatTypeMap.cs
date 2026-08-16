using System.Collections.Generic;
using Dalamud.Game.Text;
using TruthOrDare.Models;

namespace TruthOrDare.Utility;

/// <summary>Maps game chat types to the plugin's own channel list.</summary>

public static class ChatTypeMap
{
    private static readonly Dictionary<XivChatType, ChatChannelType> ToChannel = new()
    {
        [XivChatType.Say] = ChatChannelType.Say,
        [XivChatType.Yell] = ChatChannelType.Yell,
        [XivChatType.Shout] = ChatChannelType.Shout,
        [XivChatType.Party] = ChatChannelType.Party,
        [XivChatType.CrossParty] = ChatChannelType.Party,
        [XivChatType.Alliance] = ChatChannelType.Alliance,
        [XivChatType.FreeCompany] = ChatChannelType.FreeCompany,
        [XivChatType.Ls1] = ChatChannelType.Linkshell1,
        [XivChatType.Ls2] = ChatChannelType.Linkshell2,
        [XivChatType.Ls3] = ChatChannelType.Linkshell3,
        [XivChatType.Ls4] = ChatChannelType.Linkshell4,
        [XivChatType.Ls5] = ChatChannelType.Linkshell5,
        [XivChatType.Ls6] = ChatChannelType.Linkshell6,
        [XivChatType.Ls7] = ChatChannelType.Linkshell7,
        [XivChatType.Ls8] = ChatChannelType.Linkshell8,
        [XivChatType.CrossLinkShell1] = ChatChannelType.CrossWorldLinkshell1,
        [XivChatType.CrossLinkShell2] = ChatChannelType.CrossWorldLinkshell2,
        [XivChatType.CrossLinkShell3] = ChatChannelType.CrossWorldLinkshell3,
        [XivChatType.CrossLinkShell4] = ChatChannelType.CrossWorldLinkshell4,
        [XivChatType.CrossLinkShell5] = ChatChannelType.CrossWorldLinkshell5,
        [XivChatType.CrossLinkShell6] = ChatChannelType.CrossWorldLinkshell6,
        [XivChatType.CrossLinkShell7] = ChatChannelType.CrossWorldLinkshell7,
        [XivChatType.CrossLinkShell8] = ChatChannelType.CrossWorldLinkshell8,
        [XivChatType.Echo] = ChatChannelType.Echo,
    };

    public static ChatChannelType? ToChannelType(XivChatType type) =>
        ToChannel.TryGetValue(type, out var channel) ? channel : null;
}
