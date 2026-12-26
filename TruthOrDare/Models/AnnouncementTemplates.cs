using System;
using System.Collections.Generic;

namespace TruthOrDare.Models;

/// <summary>Every line the plugin can post, as an editable template with placeholders.</summary>

[Serializable]
public class AnnouncementTemplates
{
    public string RulesLine1 { get; set; } = "Truth or Dare is starting. {ROLL_INSTRUCTIONS} {NO_REPEAT_TEXT}";
    public string RulesLine2 { get; set; } = "Lowest roller picks truth or dare, highest roller sets it.";
    public string RulesLine3 { get; set; } = "";
    public string RulesLine4 { get; set; } = "";
    public string RulesLine5 { get; set; } = "";

    public string JoinInstruction { get; set; } = "Type {JOIN_COMMAND} to enter, then {ROLL_COMMAND}.";
    public string StripRulesLine { get; set; } = "Roll {STRIP_THRESHOLD} or under and you owe the room a forfeit.";

    public string CountdownStart { get; set; } = "3...";
    public string CountdownMiddle { get; set; } = "2...";
    public string CountdownEnd { get; set; } = "1...";
    public string CountdownGo { get; set; } = "Go! Rolls are open for {ENTRY_SECONDS} seconds.";

    public string EntryWarning { get; set; } = "{WARNING_SECONDS} seconds left to roll.";

    public string ClosingCountdown1 { get; set; } = "Rolls closing in 3...";
    public string ClosingCountdown2 { get; set; } = "2...";
    public string ClosingCountdown3 { get; set; } = "1...";
    public string RollsClosed { get; set; } = "--- Rolls are now closed ---";

    public string HighestAsksLowestResult { get; set; } = "{WINNER_NAME} ({WINNER_ROLL}) asks {OTHER_WINNER} ({OTHER_ROLL}): truth or dare?{PASSED_FROM}{STRIP_SUFFIX}";
    public string SingleWinnerResult { get; set; } = "Picked: {WINNER_NAME} ({WINNER_ROLL}){STRIP_SUFFIX}";
    public string MultipleWinnersResult { get; set; } = "Picked: {WINNERS_LIST}{STRIP_SUFFIX}";
    public string WinnerSpecificResult { get; set; } = "Pick #{WINNER_NUMBER}: {WINNER_NAME} ({WINNER_ROLL}){STRIP_SUFFIX}";
    public string PassedWinnerResult { get; set; } = "Pick #{WINNER_NUMBER}: {WINNER_NAME} ({WINNER_ROLL}) (passed from {PASSED_FROM}){STRIP_SUFFIX}";
    public string JackpotWinnerResult { get; set; } = "Jackpot! {WINNER_NAME} rolled {JACKPOT_VALUE}. The host decides their fate.{STRIP_SUFFIX}";
    public string BonusPrizeResult { get; set; } = "Bonus prizes: {BONUS_PRIZE_WINNERS}";
    public string AutoSkipBlastResult { get; set; } = "Auto-skipped: {AUTO_SKIPPED_LIST}";
    public string NotEnoughRolls { get; set; } = "Not enough rolls came in, so this round is void.";

    public string TruthPrompt { get; set; } = "Truth for {ANSWERER}: {PROMPT}";
    public string DarePrompt { get; set; } = "Dare for {ANSWERER}: {PROMPT}";

    public string AnswererReminder { get; set; } = "You're up! Truth or dare?";
    public string AskerReminder { get; set; } = "Your turn to set it! Ask {ANSWERER} for truth or dare, then give them one.";

    public static readonly IReadOnlyList<(string Token, string Description)> PlaceholderDescriptions = new List<(string, string)>
    {
        ("{ROLL_INSTRUCTIONS}", "How to enter, built from the roll detection settings"),
        ("{NO_REPEAT_TEXT}", "Note about not being picked two rounds running"),
        ("{RESULTS_CHANNEL}", "The channel results are posted to"),
        ("{JOIN_COMMAND}", "The join trigger, for example !join"),
        ("{ROLL_COMMAND}", "The roll command players should use"),
        ("{ENTRY_SECONDS}", "Length of the entry window in seconds"),
        ("{WARNING_SECONDS}", "How many seconds remain when the warning fires"),
        ("{WINNER_NAME}", "Name of the picked player, or the asker"),
        ("{WINNER_ROLL}", "That player's roll"),
        ("{WINNER_NUMBER}", "Pick position, 1 or 2"),
        ("{WINNERS_LIST}", "All picked players with their rolls"),
        ("{OTHER_WINNER}", "The paired player, the answerer in highest asks lowest"),
        ("{OTHER_ROLL}", "The paired player's roll"),
        ("{PASSED_FROM}", "Who passed their pick along, if anyone"),
        ("{STRIPPERS}", "Everyone who rolled at or under the strip threshold"),
        ("{STRIP_SUFFIX}", "The strip list with its label, or nothing when disabled"),
        ("{STRIP_THRESHOLD}", "The strip list roll threshold"),
        ("{JACKPOT_VALUE}", "The configured jackpot roll number"),
        ("{BONUS_PRIZE_WINNERS}", "Bonus prize hits, for example 'Player A (420): 100k gil'"),
        ("{AUTO_SKIPPED_LIST}", "Auto-skipped players who rolled, with their rolls"),
        ("{ANSWERER}", "The player answering the truth or taking the dare"),
        ("{ASKER}", "The player setting the truth or dare"),
        ("{PROMPT}", "The drawn truth or dare text"),
    };

    public AnnouncementTemplates Clone() => (AnnouncementTemplates)MemberwiseClone();
}
