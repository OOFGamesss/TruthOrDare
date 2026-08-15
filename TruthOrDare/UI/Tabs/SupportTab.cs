using Dalamud.Bindings.ImGui;
using Dalamud.Interface;
using Dalamud.Interface.Components;
using Dalamud.Interface.Utility;
using TruthOrDare.Config;
using TruthOrDare.Services;
using TruthOrDare.UI.Components;
using TruthOrDare.Utility;

namespace TruthOrDare.UI.Tabs;

/// <summary>Draws the support page: Answers to the questions that come up most, and contact links.</summary>

public sealed class SupportTab
{
    private const string DiscordUrl = "https://discord.gg/vM6ff4h5Ym";
    private const string WebsiteUrl = "https://oofgames.fyi";
    private const string OpenToDUrl = "https://github.com/kirin-xiv/OpenToD";
    private const string KirinUrl = "https://github.com/kirin-xiv";
    private const string NilahUrl = "https://github.com/nilah-xiv";

    private const string DiscordJoinLine = "Join the OOF Games Discord ";
    private const string WebsiteVisitLine = "Visit the OOF Games Website ";
    private const string OpenToDLine = "OpenToD by Kirin and Nilah ";
    private const string KirinLine = "kirin-xiv on GitHub ";
    private const string NilahLine = "nilah-xiv on GitHub ";

    private readonly ImageService imageService;
    private readonly Configuration config;

    public SupportTab(ImageService imageService, Configuration config)
    {
        this.imageService = imageService;
        this.config = config;
    }

    public void Draw()
    {
        LogoBanner.Draw(imageService, "oofgames.png", "Created by OOF Games");
        ImGuiHelpers.ScaledDummy(6f);
        ImGui.Separator();
        ImGuiHelpers.ScaledDummy(8f);
        DrawFaq();
        DrawLinks();
        DrawCredits();
    }

    private void DrawCredits()
    {
        ImGuiHelpers.ScaledDummy(4f);
        ImGui.Separator();
        ImGuiHelpers.ScaledDummy(8f);

        const string heading = "Built on the work of";
        LogoBanner.CentreForWidth(ImGui.CalcTextSize(heading).X);
        ImGui.TextColored(ThemeColours.AccentText(config.SecondaryColour), heading);

        ImGuiHelpers.ScaledDummy(4f);

        DrawLinkRow("##openOpenToD", OpenToDLine, OpenToDUrl);
        DrawLinkRow("##openKirin", KirinLine, KirinUrl);
        DrawLinkRow("##openNilah", NilahLine, NilahUrl);

        const string thanks =
            "The round logic here is derived from OpenToD, released under the MIT licence and left " +
            "open for others to build on. Thanks to Kirin and Nilah for that.";

        ImGuiHelpers.ScaledDummy(4f);
        LogoBanner.CentreWrapped(thanks, ImGui.GetContentRegionAvail().X);
    }

    private void DrawFaq()
    {
        var prefix = config.Settings.TriggerPrefix;

        DrawFaqSection(
            "##faq_start",
            "How do I start a round?",
            $"Open Round and press Start Round, or type {prefix}tod in a channel the plugin is watching. " +
            "Only you can start one while host only is ticked under Settings -> Game. " +
            "You can also start a round from anywhere by typing /todstart or /todstop.");

        DrawFaqSection(
            "##faq_ignored",
            "Why are rolls being ignored?",
            "Rolls only count while entry is open, and only the first roll from each player is kept. " +
            "If Require a join is on, anyone who has not typed " + prefix + "join is skipped. " +
            "Check that /random and /dice are ticked under Settings, Game.");

        DrawFaqSection(
            "##faq_overlap",
            "A bingo is running at the same time and their rolls are landing in my round.",
            $"Turn on Require a join under Settings, Game. Players then have to type {prefix}join before rolling, " +
            "so anything from a game running alongside yours is left out.");

        DrawFaqSection(
            "##faq_prompts",
            "How do I change the truths and dares?",
            "Open Prompts. You can add your own, edit or hide any of the ones the plugin ships with, " +
            "and switch between the tame and spicy pools. Hiding a shipped prompt never touches the ones you wrote, " +
            "and Restore Hidden brings them all back.");

        DrawFaqSection(
            "##faq_channels",
            "Can each message go to a different channel?",
            "Yes. Settings, Chat Channels sets a channel per message type, so rules can shout while results yell. " +
            "The same page picks which channels chat triggers are read from.");

        DrawFaqSection(
            "##faq_test",
            "How do I test without spamming the room?",
            "Set every channel to Echo under Settings, Chat Channels so nothing leaves your own log, " +
            "then start a round and roll /random yourself. A round with one roller resolves normally.");

        DrawFaqSection(
            "##faq_venues",
            "I host at more than one venue with different rules.",
            "The Profiles page saves everything, including your prompt list, under a name you choose. " +
            "Load a profile before you start and the whole setup switches over. Profiles copy as plain text, " +
            "so you can paste one to another character or send it to a co-host.");

        DrawFaqSection(
            "##faq_bug",
            "How do I report a bug or ask for a feature?",
            "Post in #report_bugs with what you were doing when it went wrong, screenshots if you have them. " +
            "Feature ideas go in #request_features. Both are in the Discord below.");
    }

    private void DrawFaqSection(string idSuffix, string heading, string body)
    {
        var p = config.PrimaryColour;
        var s = config.SecondaryColour;

        ImGui.PushStyleColor(ImGuiCol.Header, ThemeColours.FaqHeaderNormal(p));
        ImGui.PushStyleColor(ImGuiCol.HeaderHovered, ThemeColours.FaqHeaderHovered(p));
        ImGui.PushStyleColor(ImGuiCol.HeaderActive, ThemeColours.FaqHeaderActive(p));
        ImGui.PushStyleColor(ImGuiCol.Text, ThemeColours.AccentText(s));

        var open = ImGui.CollapsingHeader($"{heading}{idSuffix}");
        ImGui.PopStyleColor(4);

        if (open)
            ImGui.TextWrapped(body);

        ImGuiHelpers.ScaledDummy(6f);
    }

    private static void DrawLinks()
    {
        ImGuiHelpers.ScaledDummy(4f);
        ImGui.Separator();
        ImGuiHelpers.ScaledDummy(8f);

        DrawLinkRow("##openDiscord", DiscordJoinLine, DiscordUrl);
        DrawLinkRow("##openWebsite", WebsiteVisitLine, WebsiteUrl);
    }

    private static void DrawLinkRow(string id, string label, string url)
    {
        var style = ImGui.GetStyle();
        var buttonWidth = ImGui.GetFrameHeight();
        var rowWidth = ImGui.CalcTextSize(label).X + style.ItemSpacing.X + buttonWidth;
        LogoBanner.CentreForWidth(rowWidth);

        ImGui.BeginGroup();
        ImGui.AlignTextToFramePadding();
        ImGui.TextUnformatted(label);
        ImGui.SameLine();

        if (ImGuiComponents.IconButton(id, FontAwesomeIcon.Globe))
            OpenBrowser.TryOpen(url);

        if (ImGui.IsItemHovered())
            ImGui.SetTooltip($"Open in browser:\n{url}");

        ImGui.EndGroup();
    }
}
