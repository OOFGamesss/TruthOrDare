using System;
using System.Collections.Generic;
using System.Linq;
using TruthOrDare.Actions;
using TruthOrDare.Config;
using TruthOrDare.Models;

namespace TruthOrDare.Services;

/// <summary>Turns templates into finished chat lines and queues them on the right channel.</summary>

public sealed class AnnouncementService
{
    private readonly Configuration config;
    private readonly MessageQueue queue;

    public AnnouncementService(Configuration config, MessageQueue queue)
    {
        this.config = config;
        this.queue = queue;
    }

    private GameSettings Settings => config.Settings;
    private AnnouncementTemplates Templates => Settings.Announcements;
    private ChatChannelSettings Channels => Settings.ChatChannels;

    public void PostRules()
    {
        var rules = Channels.RulesChannel;

        Post(rules, Templates.RulesLine1);
        Post(rules, Templates.RulesLine2);
        Post(rules, Templates.RulesLine3);

        if (!string.IsNullOrWhiteSpace(Settings.CustomMessage))
            Post(rules, Templates.RulesLine4);

        if (Settings.RequireJoin)
            Post(rules, Templates.JoinInstruction);

        if (Settings.EnableStripList && !string.IsNullOrWhiteSpace(Templates.StripRulesLine))
            Post(rules, Templates.StripRulesLine);

        if (Settings.EnableJackpot && !string.IsNullOrWhiteSpace(Settings.JackpotRulesLine))
            Post(rules, Settings.JackpotRulesLine);

        if (Settings.EnableBonusPrizes && !string.IsNullOrWhiteSpace(Settings.BonusPrizeRulesLine))
            Post(rules, Settings.BonusPrizeRulesLine);

        Post(rules, Templates.RulesLine5);

        PostRulesPause();
    }

    private void PostRulesPause()
    {
        if (!Settings.AutoPostCountdown)
            return;

        for (var i = 0; i < Math.Max(0, Settings.RulesCountdownDelay / 2); i++)
            Post(Channels.RulesChannel, "...");
    }

    public void PostCountdown()
    {
        var countdown = Channels.CountdownChannel;

        Post(countdown, Templates.CountdownStart);
        Post(countdown, Templates.CountdownMiddle);
        Post(countdown, Templates.CountdownEnd);
        Post(countdown, Templates.CountdownGo);
    }

    public string GoMessage => Compose(Channels.CountdownChannel, Templates.CountdownGo);

    public void PostEntryWarning() =>
        Post(Channels.CountdownChannel, Templates.EntryWarning);

    private IEnumerable<string> ClosingCountdownLines =>
        new[] { Templates.ClosingCountdown1, Templates.ClosingCountdown2, Templates.ClosingCountdown3 }
            .Where(line => !string.IsNullOrWhiteSpace(line));

    public double ClosingCountdownSeconds => ClosingCountdownLines.Count() * MessageQueue.IntervalSeconds;

    public void PostClosing()
    {
        foreach (var line in ClosingCountdownLines)
            Post(Channels.CountdownChannel, line);
    }

    public void PostRollsClosed() =>
        Post(Channels.StatusChannel, Templates.RollsClosed);

    public void PostNotEnoughRolls() =>
        Post(Channels.StatusChannel, Templates.NotEnoughRolls);

    public void PostResults(RoundResult result, bool includeExtras = true)
    {
        if (!Settings.AutoPostResults)
            return;

        if (includeExtras)
            PostAutoSkipBlast(result);

        if (result.IsJackpot)
            PostJackpot(result);
        else if (Channels.UseWinnerSpecificChannels && result.Winners.Count > 0)
            PostPerWinner(result);
        else
            PostSummary(result);

        if (includeExtras)
            PostBonusPrizes(result);
    }

    public void PostPrompt(PromptKind kind, string prompt, RoundResult result)
    {
        if (!Settings.AutoPostPrompts)
            return;

        var template = kind == PromptKind.Truth ? Templates.TruthPrompt : Templates.DarePrompt;

        Post(Channels.PromptChannel, template, new PlaceholderContext
        {
            Prompt = prompt,
            Asker = result.Asker,
            Answerer = result.Answerer.Length > 0 ? result.Answerer : result.Asker,
        });
    }

    public bool SendReminder(PlayerIdentity player, RoundResult result)
    {
        var template = result.IsAsker(player.Name) ? Templates.AskerReminder : Templates.AnswererReminder;
        var body = Substitute(template, ContextFor(result));
        if (string.IsNullOrWhiteSpace(body))
            return false;

        var message = $"/tell {player.Name}@{player.World} {body}";
        var isAlreadyWaiting = queue.Pending.Contains(message);
        if (!isAlreadyWaiting)
            queue.Enqueue(message);

        return true;
    }

    public string BuildResultsText(RoundResult result)
    {
        var template = result.IsJackpot
            ? Templates.JackpotWinnerResult
            : Settings.WinnerMode == WinnerSelectionMode.HighestAsksLowest && result.Winners.Count >= 2
                ? Templates.HighestAsksLowestResult
                : result.Winners.Count == 1
                    ? Templates.SingleWinnerResult
                    : Templates.MultipleWinnersResult;

        return Compose(Channels.ResultsChannel, template, ContextFor(result));
    }

    private void PostJackpot(RoundResult result) =>
        Post(Channels.JackpotChannel, Templates.JackpotWinnerResult, ContextFor(result));

    private void PostPerWinner(RoundResult result)
    {
        for (var i = 0; i < result.Winners.Count && i < 2; i++)
        {
            var winner = result.Winners[i];
            var channel = i == 0 ? Channels.Winner1Channel : Channels.Winner2Channel;
            var passed = result.PassedTo.Length > 0 && winner.Equals(result.PassedTo, StringComparison.OrdinalIgnoreCase);

            var context = ContextFor(result);
            context.WinnerName = winner;
            context.WinnerRoll = result.RollFor(winner);
            context.WinnerNumber = i + 1;

            Post(channel, passed ? Templates.PassedWinnerResult : Templates.WinnerSpecificResult, context);
        }
    }

    private void PostSummary(RoundResult result)
    {
        var context = ContextFor(result);
        var results = Channels.ResultsChannel;

        if (Settings.WinnerMode == WinnerSelectionMode.HighestAsksLowest && result.Winners.Count >= 2)
        {
            Post(results, Templates.HighestAsksLowestResult, context);
            return;
        }

        if (result.Winners.Count == 1)
        {
            var template = result.PassedFrom.Length > 0 ? Templates.PassedWinnerResult : Templates.SingleWinnerResult;
            Post(results, template, context);
            return;
        }

        if (result.Winners.Count > 1)
            Post(results, Templates.MultipleWinnersResult, context);
    }

    private void PostAutoSkipBlast(RoundResult result)
    {
        if (!Settings.AutoSkipBlast || result.AutoSkipped.Count == 0)
            return;

        Post(Channels.ResultsChannel, Templates.AutoSkipBlastResult, ContextFor(result));
    }

    private void PostBonusPrizes(RoundResult result)
    {
        if (!Settings.EnableBonusPrizes || result.BonusHits.Count == 0)
            return;

        Post(Channels.BonusPrizesChannel, Templates.BonusPrizeResult, ContextFor(result));
    }

    private void Post(ChatChannelType channel, string template, PlaceholderContext? context = null) =>
        queue.Enqueue(Compose(channel, template, context));

    private string Compose(ChatChannelType channel, string template, PlaceholderContext? context = null)
    {
        var body = Substitute(template, context ?? new PlaceholderContext());
        return string.IsNullOrWhiteSpace(body) ? "" : $"{ChatChannelSettings.GetChannelCommand(channel)} {body}";
    }

    private PlaceholderContext ContextFor(RoundResult result)
    {
        var first = result.Asker;

        return new PlaceholderContext
        {
            WinnerName = first,
            WinnerRoll = result.RollFor(first),
            WinnerNumber = 1,
            OtherWinner = result.Answerer,
            OtherRoll = result.RollFor(result.Answerer),
            WinnersList = string.Join(", ", result.Winners.Select(w => $"{w} ({result.RollFor(w)})")),
            PassedFrom = result.PassedFrom,
            Strippers = result.StripList.Count > 0 ? string.Join(", ", result.StripList) : "None",
            BonusPrizeWinners = string.Join(", ", result.BonusHits.Select(FormatBonusHit)),
            AutoSkippedList = string.Join(", ", result.AutoSkipped),
            Asker = first,
            Answerer = result.Answerer,
        };
    }

    private static string FormatBonusHit(KeyValuePair<string, BonusPrizeHit> hit)
    {
        var label = string.IsNullOrWhiteSpace(hit.Value.Prize) ? "" : $": {hit.Value.Prize}";
        return $"{hit.Key} ({hit.Value.Roll}){label}";
    }

    private string Substitute(string template, PlaceholderContext context)
    {
        if (string.IsNullOrWhiteSpace(template))
            return "";

        return template
            .Replace("{ROLL_INSTRUCTIONS}", RollInstructions())
            .Replace("{NO_REPEAT_TEXT}", NoRepeatText())
            .Replace("{RESULTS_CHANNEL}", ChatChannelSettings.GetChannelLabel(Channels.ResultsChannel))
            .Replace("{CUSTOM_MESSAGE}", Settings.CustomMessage)
            .Replace("{JOIN_COMMAND}", $"{Settings.TriggerPrefix}join")
            .Replace("{ROLL_COMMAND}", RollCommand())
            .Replace("{ENTRY_SECONDS}", Settings.EntryWindowSeconds.ToString())
            .Replace("{WARNING_SECONDS}", Settings.WarningAtSeconds.ToString())
            .Replace("{WINNER_NAME}", context.WinnerName)
            .Replace("{WINNER_ROLL}", context.WinnerRoll.ToString())
            .Replace("{WINNER_NUMBER}", context.WinnerNumber.ToString())
            .Replace("{WINNERS_LIST}", context.WinnersList)
            .Replace("{OTHER_WINNER}", context.OtherWinner)
            .Replace("{OTHER_ROLL}", context.OtherRoll.ToString())
            .Replace("{PASSED_FROM}", FormatPassedFrom(context.PassedFrom))
            .Replace("{STRIPPERS}", context.Strippers)
            .Replace("{STRIP_SUFFIX}", StripSuffix(context.Strippers))
            .Replace("{STRIP_THRESHOLD}", Settings.StripThreshold.ToString())
            .Replace("{JACKPOT_VALUE}", Settings.JackpotValue.ToString())
            .Replace("{BONUS_PRIZE_WINNERS}", context.BonusPrizeWinners)
            .Replace("{AUTO_SKIPPED_LIST}", context.AutoSkippedList)
            .Replace("{ASKER}", context.Asker)
            .Replace("{ANSWERER}", context.Answerer)
            .Replace("{PROMPT}", context.Prompt);
    }

    private string RollInstructions()
    {
        var command = RollCommand();
        var entry = Settings.RequireJoin
            ? $"Type {Settings.TriggerPrefix}join then {command} to enter."
            : $"Use {command} to enter.";

        return Settings.WinnerMode == WinnerSelectionMode.HighestAsksLowest
            ? $"{entry} Lowest roll picks truth or dare, highest roll sets it."
            : $"{entry} {WinnerModeText()}.";
    }

    private string RollCommand() => (Settings.EnableRandomDetection, Settings.EnableDiceDetection) switch
    {
        (true, true) => "/random or /dice",
        (true, false) => "/random",
        (false, true) => "/dice",
        _ => "/random",
    };

    private string NoRepeatText()
    {
        if (!Settings.PreventRepeatWinners)
            return "";

        return Settings.NumberOfWinners > 1
            ? "The same players cannot be picked two rounds running."
            : "You cannot be picked two rounds running.";
    }

    private string WinnerModeText() => (Settings.NumberOfWinners, Settings.WinnerMode) switch
    {
        (_, WinnerSelectionMode.HighestAsksLowest) => "Highest asks lowest",
        (1, WinnerSelectionMode.TopHighest) => "Highest roller is picked",
        (1, WinnerSelectionMode.BottomLowest) => "Lowest roller is picked",
        (1, WinnerSelectionMode.Middle) => "Middle roller is picked",
        (1, WinnerSelectionMode.Random) => "A random player is picked",
        (1, WinnerSelectionMode.HighestAndLowest) => "Highest roller is picked",
        (2, WinnerSelectionMode.TopHighest) => "Top two are picked",
        (2, WinnerSelectionMode.HighestAndLowest) => "Highest and lowest are picked",
        (2, WinnerSelectionMode.BottomLowest) => "Bottom two are picked",
        (2, WinnerSelectionMode.Middle) => "Middle two are picked",
        (2, WinnerSelectionMode.Random) => "Two random players are picked",
        var (count, _) => $"Top {count} are picked",
    };

    private static string FormatPassedFrom(string passedFrom) =>
        passedFrom.Length > 0 ? $" (passed from {passedFrom})" : "";

    private string StripSuffix(string strippers) =>
        Settings.EnableStripList ? $" | {Settings.StripLabel}: {strippers}" : "";
}
