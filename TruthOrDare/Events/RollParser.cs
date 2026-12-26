using System;
using System.Collections.Generic;
using System.Linq;
using Dalamud.Game.Text;
using Dalamud.Game.Text.SeStringHandling;
using Dalamud.Game.Text.SeStringHandling.Payloads;
using TruthOrDare.Models;
using TruthOrDare.Utility;

namespace TruthOrDare.Events;

/// <summary>Parses chat messages for rolls</summary>

public readonly record struct ParsedRoll(PlayerIdentity Player, int Value, int Max);

public static class RollParser
{
    public static ParsedRoll? Parse(
        XivChatType kind, SeString message, SeString? sender, bool allowRandom, bool allowDice)
    {
        if (!LooksLikeRoll(message))
            return null;

        return kind switch
        {
            XivChatType.RandomNumber => allowRandom ? ParseRandom(message, sender) : null,
            XivChatType.Party or XivChatType.CrossParty or XivChatType.Alliance =>
                allowDice ? ParseDice(message, sender) : null,
            _ => null,
        };
    }

    public static bool LooksLikeRoll(SeString message) =>
        message.Payloads.Any(p => p.Type == PayloadType.Icon);

    private static ParsedRoll? ParseRandom(SeString message, SeString? sender)
    {
        var numbers = ExtractIntegers(message, 2);
        if (numbers.Count == 0)
            return null;

        var value = numbers.Count == 1 ? numbers[0] : Math.Min(numbers[0], numbers[1]);
        var max = numbers.Count == 1 ? 0 : Math.Max(numbers[0], numbers[1]);

        return new ParsedRoll(ResolvePlayer(message, sender), value, max);
    }

    private static ParsedRoll? ParseDice(SeString message, SeString? sender)
    {
        var lastText = LastText(message);
        if (lastText == null)
            return null;

        var numbers = ExtractIntegers(lastText.Text ?? "");
        if (numbers.Count == 0)
            return null;

        var value = numbers.Count >= 3 ? numbers[^1] : numbers[0];
        if (value <= 0)
            return null;

        return new ParsedRoll(ResolvePlayer(message, sender), value, DiceMax(message, lastText, numbers));
    }

    private static int DiceMax(SeString message, TextPayload lastText, List<int> numbers)
    {
        if (numbers.Count >= 3)
            return numbers[^2];

        if (numbers.Count >= 2)
            return numbers[1];

        foreach (var payload in message.Payloads.OfType<TextPayload>())
        {
            if (payload == lastText)
                continue;

            var range = ExtractIntegers(payload.Text ?? "");
            if (range.Count >= 2)
                return range[^1];
        }

        return 0;
    }

    private static TextPayload? LastText(SeString message)
    {
        TextPayload? last = null;

        foreach (var payload in message.Payloads)
            if (payload is TextPayload text)
                last = text;

        return last;
    }

    private static PlayerIdentity ResolvePlayer(SeString message, SeString? sender) =>
        PlayerNameNormaliser.IdentityFromLink(message)
            ?? PlayerNameNormaliser.IdentityFromLink(sender)
            ?? new PlayerIdentity(PlayerNameNormaliser.SelfReference, "");

    private static List<int> ExtractIntegers(SeString message, int wanted)
    {
        var numbers = new List<int>();

        foreach (var payload in message.Payloads.OfType<TextPayload>())
        {
            foreach (var number in ExtractIntegers(payload.Text ?? ""))
            {
                numbers.Add(number);
                if (numbers.Count >= wanted)
                    return numbers;
            }
        }

        return numbers;
    }

    private static List<int> ExtractIntegers(string text)
    {
        var numbers = new List<int>();
        var i = 0;

        while (i < text.Length)
        {
            if (!char.IsDigit(text[i]))
            {
                i++;
                continue;
            }

            var start = i;
            while (i < text.Length && char.IsDigit(text[i]))
                i++;

            if (int.TryParse(text.AsSpan(start, i - start), out var number))
                numbers.Add(number);
        }

        return numbers;
    }
}
