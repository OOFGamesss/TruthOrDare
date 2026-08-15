using System;

namespace TruthOrDare.Events;

/// <summary>The chat triggers players can type during a round, along with the parser that reads them from a prefixed message.</summary>

public enum ChatTrigger
{
    StartRound,
    Join,
    Truth,
    Dare,
}

public static class TriggerParser
{

    public static ChatTrigger? Parse(string message, string prefix)
    {
        if (string.IsNullOrWhiteSpace(message) || string.IsNullOrEmpty(prefix))
            return null;

        var trimmed = message.Trim();
        if (!trimmed.StartsWith(prefix, StringComparison.Ordinal))
            return null;

        var word = trimmed[prefix.Length..].Trim();

        return word.ToLowerInvariant() switch
        {
            "tod" => ChatTrigger.StartRound,
            "join" => ChatTrigger.Join,
            "truth" => ChatTrigger.Truth,
            "dare" => ChatTrigger.Dare,
            _ => null,
        };
    }
}
