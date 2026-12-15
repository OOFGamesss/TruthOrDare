using System.Collections.Generic;
using Dalamud.Interface;
using PluginUI.Components;
using PluginUI.Layout;
using PluginUI.Theme;

namespace TruthOrDare.UI.Tabs;

public sealed partial class RoundTab
{
    private void DrawRecoverySection()
    {
        using var card = UiCard.Begin("recovery", CardStyle.Feature, "Recovered Round", accent: true);
        if (!card.Success)
            return;

        UiText.Draw(BuildRecoverySummary());
        UiText.Draw(
            "Nothing has been posted to chat. Resolve it to finish the round and announce the " +
            "result, or discard it and start fresh.",
            Tone.Muted);

        DrawRecoveryButtons();
    }

    private void DrawRecoveryButtons()
    {
        const string resolveTooltip = "Posts anything still owed, then works out the result from the rolls that came in.";
        const string discardTooltip = "Forgets the interrupted round and everything it had left to say.";

        using var columns = UiColumns.Begin("recoveryButtons", [0f, 0f], 0f);
        if (UiButton.Draw("resolve", FontAwesomeIcon.CheckCircle, "Resolve Now", Variant.Success, tooltip: resolveTooltip))
            rounds.ResumeRecovery();

        columns.Next();
        if (UiButton.Draw("discard", FontAwesomeIcon.TrashAlt, "Discard", Variant.Danger, tooltip: discardTooltip))
            rounds.DiscardRecovery();
    }

    private string BuildRecoverySummary()
    {
        var held = new List<string> { Pluralise(State.PlayerCount, "roll") };

        if (rounds.HeldMessageCount > 0)
            held.Add($"{Pluralise(rounds.HeldMessageCount, "announcement")} still to post");

        var when = rounds.RecoveredAt is { } saved ? $" at {saved:HH:mm}" : "";
        return $"A round was interrupted{when}, holding {string.Join(" and ", held)}.";
    }
}
