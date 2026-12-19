using System;
using PluginUI.Components;
using PluginUI.Fonts;
using PluginUI.Layout;
using PluginUI.Theme;
using TruthOrDare.Models;

namespace TruthOrDare.UI.Tabs;

public sealed partial class RoundTab
{
    private const float StatusStackWidth = 480f;

    private void DrawStatusSection()
    {
        using var card = UiCard.Begin("status", CardStyle.Feature, accent: true);
        if (!card.Success)
            return;

        using var columns = UiColumns.Begin("statusColumns", [2f, 0f, 1f], StatusStackWidth);
        DrawPhase();

        columns.Next();
        UiDivider.DrawVertical();

        columns.Next();
        DrawPreviousPick();
    }

    private void DrawPhase()
    {
        UiBadge.Status(PhaseBadge(), PhaseTone());
        UiText.Draw(PhaseTitle(), Tone.Primary, TextSize.Large);
        UiText.Draw(PhaseDetail() + JoinedDetail(), Tone.Muted);

        if (ShowsCountdown())
            UiProgressBar.Draw(EntryFraction());
    }

    private void DrawPreviousPick()
    {
        UiText.Draw("PREVIOUSLY PICKED", Tone.Muted, TextSize.Micro);

        var previouslyPicked = rounds.PreviouslyPickedNames();
        if (previouslyPicked.Length == 0)
        {
            UiText.Draw("Nobody yet", Tone.Primary, TextSize.Heading);
            UiText.Draw("Anyone can be picked next", Tone.Muted, TextSize.Small);
            return;
        }

        UiText.Draw(previouslyPicked, Tone.Primary, TextSize.Heading);
        UiText.Draw(PreviousPickNote(), Tone.Muted, TextSize.Small);
    }

    private string PreviousPickNote()
    {
        if (!config.Settings.PreventRepeatWinners)
            return "Can be picked again next round";

        if (State.IsActive)
            return "Excluded from this round";

        return "Excluded from the next round";
    }

    private string PhaseBadge() => State.Phase switch
    {
        RoundPhase.Announcing => "ANNOUNCING",
        RoundPhase.Collecting => "ENTRY OPEN",
        RoundPhase.Closing => "ENTRY CLOSED",
        RoundPhase.Resolved => "RESOLVED",
        RoundPhase.Recovered => "RECOVERED",
        _ => "IDLE",
    };

    private Tone PhaseTone() => State.Phase switch
    {
        RoundPhase.Announcing => Tone.Strong,
        RoundPhase.Collecting => Tone.Success,
        RoundPhase.Closing => Tone.Strong,
        RoundPhase.Resolved => Tone.Success,
        RoundPhase.Recovered => Tone.Warning,
        _ => Tone.Muted,
    };

    private string PhaseTitle() => State.Phase switch
    {
        RoundPhase.Announcing => "Posting the rules",
        RoundPhase.Collecting => "Players are rolling now",
        RoundPhase.Closing => "Working out the result",
        RoundPhase.Resolved => "Entry closed · Picks ready",
        RoundPhase.Recovered => "This round was interrupted",
        _ => "Ready to start",
    };

    private string PhaseDetail() => State.Phase switch
    {
        RoundPhase.Announcing => "The rules are going out to the room. Entry opens once the countdown finishes.",
        RoundPhase.Collecting => CollectingDetail(),
        RoundPhase.Closing => $"Working out who was picked from {Pluralise(State.PlayerCount, "roll")}.",
        RoundPhase.Resolved => $"{Pluralise(State.PlayerCount, "roll")} recorded. Start another whenever you are ready.",
        RoundPhase.Recovered => $"{State.PlayerCount} rolled. The clock is stopped until you resolve or discard it.",
        _ => IdleDetail(),
    };

    private string CollectingDetail()
    {
        var entry = config.Settings.RequireJoin
            ? $"Players type {config.Settings.TriggerPrefix}join, then roll"
            : "Entry open";

        return $"{entry} · {State.PlayerCount} rolled · first roll counts";
    }

    private string IdleDetail()
    {
        return config.Settings.EnableChatTriggers
            ? $"Start a round to open entry, or type {config.Settings.TriggerPrefix}tod in a watched channel."
            : "Start a round to open entry. Chat triggers are off.";
    }

    private string JoinedDetail()
    {
        if (!config.Settings.RequireJoin || !State.IsActive)
            return "";

        return State.IsCollecting
            ? $" · {State.Joined.Count} joined"
            : $" {State.Joined.Count} joined.";
    }

    private bool ShowsCountdown() =>
        State.Phase is RoundPhase.Collecting or RoundPhase.Closing or RoundPhase.Resolved;

    private float EntryFraction()
    {
        var total = Math.Max(1, config.Settings.EntryWindowSeconds);
        return (float)Math.Clamp(State.SecondsRemaining / total, 0d, 1d);
    }
}
