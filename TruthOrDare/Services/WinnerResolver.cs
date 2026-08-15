using System;
using System.Collections.Generic;
using System.Linq;
using TruthOrDare.Config;
using TruthOrDare.Models;
using TruthOrDare.State;

namespace TruthOrDare.Services;

/// <summary>Works out who a round picks.</summary>

public sealed class WinnerResolver
{
    private readonly Configuration config;

    public WinnerResolver(Configuration config) => this.config = config;

    public RoundResult Resolve(RoundState state)
    {
        var settings = config.Settings;

        var result = new RoundResult
        {
            Rolls = new Dictionary<string, int>(state.Rolls, StringComparer.OrdinalIgnoreCase),
            StripList = BuildStripList(state, settings),
            BonusHits = BuildBonusHits(state, settings),
            AutoSkipped = BuildAutoSkipped(state, settings),
        };

        if (FindJackpotWinner(state, settings) is { Length: > 0 } jackpotWinner)
        {
            result.IsJackpot = true;
            result.Winners.Add(jackpotWinner);
            return result;
        }

        result.Winners.AddRange(SelectWinners(state, settings));
        return result;
    }

    public string PassPick(RoundState state, RoundResult result, string playerToPass)
    {
        if (result.IsJackpot || !result.Winners.Contains(playerToPass))
            return "";

        var exclusions = new List<string>(result.Winners);
        exclusions.AddRange(config.LastWinners);

        var replacement = TakeEligible(state.SortedDescending(), exclusions, 1).FirstOrDefault()
                          ?? TakeEligible(state.SortedDescending(), result.Winners, 1).FirstOrDefault()
                          ?? "";

        if (replacement.Length == 0)
            return "";

        result.Winners[result.Winners.IndexOf(playerToPass)] = replacement;
        result.PassedFrom = playerToPass;
        result.PassedTo = replacement;
        return replacement;
    }

    public static bool CanPass(RoundState state, RoundResult? result) =>
        result is { IsJackpot: false } &&
        result.Winners.Count > 0 &&
        state.Rolls.Keys.Any(player => !result.Winners.Contains(player, StringComparer.OrdinalIgnoreCase));

    private List<string> SelectWinners(RoundState state, GameSettings settings)
    {
        var exclusions = BuildExclusions(settings);
        var wanted = Math.Max(1, Math.Min(settings.NumberOfWinners, state.PlayerCount));

        return settings.WinnerMode switch
        {
            WinnerSelectionMode.HighestAsksLowest => SelectPair(state, exclusions),
            WinnerSelectionMode.HighestAndLowest => SelectPair(state, exclusions),
            WinnerSelectionMode.TopHighest => TakeWithFallback(state.SortedDescending(), exclusions, wanted),
            WinnerSelectionMode.BottomLowest => TakeWithFallback(state.SortedAscending(), exclusions, wanted),
            WinnerSelectionMode.Middle => SelectMiddle(state, exclusions, wanted),
            WinnerSelectionMode.Random => SelectRandom(state, exclusions, wanted),
            _ => TakeWithFallback(state.SortedDescending(), exclusions, wanted),
        };
    }

    private static List<string> SelectPair(RoundState state, List<string> exclusions)
    {
        var picks = new List<string>();

        var highest = TakeWithFallback(state.SortedDescending(), exclusions, 1).FirstOrDefault();
        if (string.IsNullOrEmpty(highest))
            return picks;

        picks.Add(highest);

        var lowest = TakeEligible(state.SortedAscending(), new List<string> { highest }, 1).FirstOrDefault();
        if (!string.IsNullOrEmpty(lowest))
            picks.Add(lowest);

        return picks;
    }

    private static List<string> SelectMiddle(RoundState state, List<string> exclusions, int wanted)
    {
        var ordered = state.SortedAscending();
        var eligible = ordered.Where(r => !exclusions.Contains(r.Key, StringComparer.OrdinalIgnoreCase)).ToList();
        if (eligible.Count == 0)
            eligible = ordered;

        var middle = eligible.Count / 2;
        if (wanted <= 1 || eligible.Count <= 2)
            return middle < eligible.Count ? new List<string> { eligible[middle].Key } : new List<string>();

        var start = Math.Max(0, middle - wanted / 2);
        return eligible.Skip(start).Take(wanted).Select(r => r.Key).ToList();
    }

    private static List<string> SelectRandom(RoundState state, List<string> exclusions, int wanted)
    {
        var eligible = state.Rolls.Keys.Where(p => !exclusions.Contains(p, StringComparer.OrdinalIgnoreCase)).ToList();
        if (eligible.Count < wanted)
            eligible = state.Rolls.Keys.ToList();

        var random = new Random();
        return eligible.OrderBy(_ => random.Next()).Take(wanted).ToList();
    }

    private static List<string> TakeWithFallback(List<KeyValuePair<string, int>> ordered, List<string> exclusions, int wanted)
    {
        var picks = TakeEligible(ordered, exclusions, wanted);
        return picks.Count >= wanted ? picks : TakeEligible(ordered, new List<string>(), wanted);
    }

    private static List<string> TakeEligible(List<KeyValuePair<string, int>> ordered, List<string> exclusions, int wanted)
    {
        var picks = new List<string>();

        foreach (var entry in ordered)
        {
            if (picks.Count >= wanted)
                break;

            if (string.IsNullOrEmpty(entry.Key))
                continue;

            if (exclusions.Contains(entry.Key, StringComparer.OrdinalIgnoreCase))
                continue;

            if (picks.Contains(entry.Key, StringComparer.OrdinalIgnoreCase))
                continue;

            picks.Add(entry.Key);
        }

        return picks;
    }

    private List<string> BuildExclusions(GameSettings settings)
    {
        var exclusions = new List<string>();

        if (settings.PreventRepeatWinners)
            exclusions.AddRange(config.LastWinners);

        exclusions.AddRange(settings.AutoSkipPlayers);
        return exclusions;
    }

    private static string FindJackpotWinner(RoundState state, GameSettings settings)
    {
        if (!settings.EnableJackpot)
            return "";

        return state.Rolls
            .Where(r => r.Value == settings.JackpotValue)
            .OrderBy(r => state.OrderOf(r.Key))
            .Select(r => r.Key)
            .FirstOrDefault() ?? "";
    }

    private static List<string> BuildStripList(RoundState state, GameSettings settings) =>
        settings.EnableStripList
            ? state.Rolls.Where(r => r.Value <= settings.StripThreshold).Select(r => r.Key).ToList()
            : new List<string>();

    private static Dictionary<string, BonusPrizeHit> BuildBonusHits(RoundState state, GameSettings settings)
    {
        var hits = new Dictionary<string, BonusPrizeHit>(StringComparer.OrdinalIgnoreCase);
        if (!settings.EnableBonusPrizes)
            return hits;

        foreach (var roll in state.Rolls)
        {
            var prize = settings.BonusPrizes.FirstOrDefault(p => p.Number == roll.Value);
            if (prize != null)
                hits[roll.Key] = new BonusPrizeHit { Roll = roll.Value, Prize = prize.Prize };
        }

        return hits;
    }

    private static List<string> BuildAutoSkipped(RoundState state, GameSettings settings) =>
        state.Rolls
            .Where(r => settings.AutoSkipPlayers.Contains(r.Key, StringComparer.OrdinalIgnoreCase))
            .Select(r => $"{r.Key} ({r.Value})")
            .ToList();
}
