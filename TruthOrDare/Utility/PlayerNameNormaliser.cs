using System;
using System.Linq;
using System.Text;
using Dalamud.Game.Text.SeStringHandling;
using Dalamud.Game.Text.SeStringHandling.Payloads;
using TruthOrDare.Models;

namespace TruthOrDare.Utility;

/// <summary>Turns the name the game prints in a chat message into a plain character name.</summary>

public static class PlayerNameNormaliser
{
    public const string SelfReference = "You";

    public static string? FromLink(SeString? source) => IdentityFromLink(source)?.Name;

    public static PlayerIdentity? IdentityFromLink(SeString? source)
    {
        var link = source?.Payloads.OfType<PlayerPayload>().FirstOrDefault();
        if (link == null || string.IsNullOrWhiteSpace(link.PlayerName))
            return null;

        return new PlayerIdentity(Normalise(link.PlayerName), WorldNames.NameOf(link.World));
    }

    public static string Normalise(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            return "";

        var cleaned = new StringBuilder(name.Length);
        foreach (var character in name)
            if (!IsGameGlyph(character))
                cleaned.Append(character);

        return cleaned.ToString().Trim();
    }

    public static bool IsSelfReference(string name) =>
        name.Equals(SelfReference, StringComparison.OrdinalIgnoreCase);

    private static bool IsGameGlyph(char character) =>
        character is >= '\uE000' and <= '\uF8FF';
}
