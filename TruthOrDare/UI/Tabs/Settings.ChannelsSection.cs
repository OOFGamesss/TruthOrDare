using Dalamud.Bindings.ImGui;
using Dalamud.Interface.Utility;
using Dalamud.Interface.Utility.Raii;
using TruthOrDare.Models;
using TruthOrDare.UI.Components;

namespace TruthOrDare.UI.Tabs;

/// <summary>Draws the chat channel settings.</summary>

public sealed partial class SettingsTab
{
    public void DrawChannelsSection()
    {
        ImGuiHelpers.ScaledDummy(4f);

        card.Draw("##OutputCard", "Where Messages Go", Primary, Secondary, DrawOutputChannels);
        card.Draw("##PostingCard", "Posting", Primary, Secondary, DrawPosting);
        card.Draw("##PerWinnerCard", "Per-Pick Channels", Primary, Secondary, DrawPerWinnerChannels);
        card.Draw("##TriggerCard", "Where Triggers Are Read From", Primary, Secondary, DrawTriggerChannels);
    }

    private void DrawPosting()
    {
        var rules = Settings.AutoPostRules;
        if (SettingsControls.Toggle("Announce the rules and countdown", ref rules,
                "When off, entry opens immediately and nothing is posted to the room."))
        {
            Settings.AutoPostRules = rules;
            config.Save();
        }

        var results = Settings.AutoPostResults;
        if (SettingsControls.Toggle("Announce the result", ref results,
                "When off, use the Copy Result button on the round panel instead."))
        {
            Settings.AutoPostResults = results;
            config.Save();
        }
    }

    private void DrawOutputChannels()
    {
        var channels = Settings.ChatChannels;

        var rules = channels.RulesChannel;
        SaveIf(SettingsControls.ChannelCombo("Rules", ref rules, "The rules block posted as a round opens.") && Set(() => channels.RulesChannel = rules));

        var countdown = channels.CountdownChannel;
        SaveIf(SettingsControls.ChannelCombo("Countdown", ref countdown, "The opening countdown, the entry warning, and the closing countdown.") && Set(() => channels.CountdownChannel = countdown));

        var status = channels.StatusChannel;
        SaveIf(SettingsControls.ChannelCombo("Status", ref status, "Rolls closed, and the notice when too few players rolled.") && Set(() => channels.StatusChannel = status));

        var results = channels.ResultsChannel;
        SaveIf(SettingsControls.ChannelCombo("Results", ref results, "Who was picked.") && Set(() => channels.ResultsChannel = results));

        var prompt = channels.PromptChannel;
        SaveIf(SettingsControls.ChannelCombo("Prompts", ref prompt, "Truths and dares drawn from your list.") && Set(() => channels.PromptChannel = prompt));

        var jackpot = channels.JackpotChannel;
        SaveIf(SettingsControls.ChannelCombo("Jackpot", ref jackpot) && Set(() => channels.JackpotChannel = jackpot));

        var bonus = channels.BonusPrizesChannel;
        SaveIf(SettingsControls.ChannelCombo("Bonus prizes", ref bonus) && Set(() => channels.BonusPrizesChannel = bonus));
    }

    private void DrawPerWinnerChannels()
    {
        var channels = Settings.ChatChannels;

        var perWinner = channels.UseWinnerSpecificChannels;
        if (SettingsControls.Toggle("Announce each pick separately", ref perWinner,
                "Sends one message per picked player instead of a single summary line,\n" +
                "so each can go to a different channel."))
        {
            channels.UseWinnerSpecificChannels = perWinner;
            config.Save();
        }

        using (ImRaii.Disabled(!channels.UseWinnerSpecificChannels))
        {
            ImGui.Indent();

            var first = channels.Winner1Channel;
            SaveIf(SettingsControls.ChannelCombo("First pick", ref first) && Set(() => channels.Winner1Channel = first));

            var second = channels.Winner2Channel;
            SaveIf(SettingsControls.ChannelCombo("Second pick", ref second) && Set(() => channels.Winner2Channel = second));

            ImGui.Unindent();
        }
    }

    private void DrawTriggerChannels()
    {
        ImGui.TextWrapped(
            $"The plugin only acts on {Settings.TriggerPrefix}tod, {Settings.TriggerPrefix}join, " +
            $"{Settings.TriggerPrefix}truth and {Settings.TriggerPrefix}dare in the channels ticked here.");

        ImGuiHelpers.ScaledDummy(4f);

        using (ImRaii.Disabled(!Settings.EnableChatTriggers))
        {
            if (SettingsControls.ChannelChecklist("##TriggerChannels", Settings.ChatChannels.TriggerChannels))
                config.Save();
        }

        if (Settings.EnableChatTriggers)
            return;

        ImGuiHelpers.ScaledDummy(4f);
        ImGui.TextDisabled("Chat triggers are switched off under Settings, Game.");
    }

    private static bool Set(System.Action apply)
    {
        apply();
        return true;
    }
}
