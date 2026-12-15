using Dalamud.Interface;
using PluginUI.Components;
using PluginUI.Fonts;
using PluginUI.Layout;
using PluginUI.Theme;
using TruthOrDare.Models;

namespace TruthOrDare.UI.Tabs;

public sealed partial class RoundTab
{
    private void DrawResultSection(RoundResult result)
    {
        using var card = UiCard.Begin("result", CardStyle.Feature, "Result", "Who was picked this round");
        if (!card.Success)
            return;

        if (result.Winners.Count == 0)
        {
            UiText.Draw("No pick was made this round.");
            return;
        }

        if (result.IsJackpot)
        {
            UiText.Draw($"Jackpot: {result.Asker} rolled {config.Settings.JackpotValue}.", Tone.Highlight, TextSize.Heading);
            return;
        }

        UiText.Draw(DescribePick(result), Tone.Primary, TextSize.Heading);
        DrawPromptButtons();
        UiText.Draw(DescribePromptTriggers(result), Tone.Muted, TextSize.Small);

        if (State.LastPrompt.Length > 0)
            UiNotice.Draw(State.LastPrompt, Tone.Primary);

        if (result.StripList.Count > 0)
            UiText.Draw($"{config.Settings.StripLabel}: {string.Join(", ", result.StripList)}", Tone.Accent);
    }

    private void DrawPromptButtons()
    {
        using var columns = UiColumns.Begin("promptButtons", [0f, 0f], 0f);
        if (UiButton.Draw("truth", FontAwesomeIcon.Question, "Draw a Truth"))
            rounds.DrawPrompt(PromptKind.Truth);

        columns.Next();
        if (UiButton.Draw("dare", FontAwesomeIcon.Bolt, "Draw a Dare"))
            rounds.DrawPrompt(PromptKind.Dare);
    }

    private static string DescribePick(RoundResult result)
    {
        var asker = $"{result.Asker} ({result.RollFor(result.Asker)})";
        if (result.Winners.Count == 1)
            return $"{asker} was picked.";

        var answerer = $"{result.Answerer} ({result.RollFor(result.Answerer)})";
        return $"{asker} asks {answerer}: truth or dare?";
    }

    private string DescribePromptTriggers(RoundResult result)
    {
        var prefix = config.Settings.TriggerPrefix;
        var players = string.Join(" and ", result.Winners);
        return $"Or {players} can type {prefix}truth / {prefix}dare";
    }
}
