using System.Numerics;
using Dalamud.Interface;
using PluginUI.Components;
using PluginUI.Fonts;
using PluginUI.Layout;
using PluginUI.Theme;
using TruthOrDare.Config;
using TruthOrDare.Services;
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

    private const float CreatorStackWidth = 560f;
    private const float LinksStackWidth = 400f;

    private static readonly Vector2 LogoSize = new(186f, 186f);

    private readonly ImageService imageService;
    private readonly Configuration config;

    public SupportTab(ImageService imageService, Configuration config)
    {
        this.imageService = imageService;
        this.config = config;
    }

    public void Draw()
    {
        DrawCreator();
        DrawFaq();
        DrawCredits();
    }

    private void DrawCreator()
    {
        using var card = UiCard.Begin("creator", CardStyle.Panel, "Created by OOF Games");
        if (!card.Success)
            return;

        using var columns = UiColumns.Begin("creatorColumns", [0f, 1f], CreatorStackWidth);
        UiImage.Draw(imageService.GetBundled("oofgames.png"), LogoSize);

        columns.Next();
        UiText.Draw("PLAY HARD, WIN BIG", Tone.Primary, TextSize.Heading);
        UiText.Draw("Truth or Dare is an OOF Games experience. Get support, updates, and community resources below.");
        DrawLinks();
        UiText.Draw("Connect with the OOF Games community, or browse the official site.", Tone.Muted, TextSize.Small);
    }

    private void DrawLinks()
    {
        var discordLogo = imageService.GetBundled("discordlogo.png");

        using var columns = UiColumns.Begin("links", [1f, 1f], LinksStackWidth);
        if (UiButton.Draw("discord", discordLogo, "Join the Discord", Variant.Primary, ButtonSize.Large, true, LinkTooltip(DiscordUrl)))
            OpenBrowser.TryOpen(DiscordUrl);

        columns.Next();
        if (UiButton.Draw("website", FontAwesomeIcon.Globe, "OOF Games Website", Variant.Secondary, ButtonSize.Large, true, LinkTooltip(WebsiteUrl)))
            OpenBrowser.TryOpen(WebsiteUrl);
    }

    private void DrawFaq()
    {
        using var card = UiCard.Begin("faq", CardStyle.Panel, "Frequently Asked Questions");
        if (!card.Success)
            return;

        using var list = UiList.Begin();
        DrawRoundQuestions();
        DrawSetupQuestions();
        DrawHelpQuestions();
    }

    private void DrawRoundQuestions()
    {
        var prefix = config.Settings.TriggerPrefix;

        DrawQuestion(
            "start",
            "How do I start a round?",
            $"Open Round and press Start Round, or type {prefix}tod in a channel the plugin is watching. " +
            "Only you can start one unless Allow anyone to start a round is ticked under Settings, Game. " +
            "You can also start or stop a round from anywhere by typing /todstart or /todstop.");

        DrawQuestion(
            "ignored",
            "Why are rolls being ignored?",
            "Rolls only count while entry is open, and only the first roll from each player is kept. " +
            $"If joining is required, anyone who has not typed {prefix}join is skipped. " +
            "Check that /random and /dice are ticked under Settings, Game.");

        DrawQuestion(
            "overlap",
            "A bingo is running at the same time and their rolls are landing in my round.",
            $"Tick Requires \"{prefix}join\" in chat before rolling under Settings, Game. Players then have to type " +
            $"{prefix}join before rolling, so anything from a game running alongside yours is left out.");
    }

    private static void DrawSetupQuestions()
    {
        DrawQuestion(
            "prompts",
            "How do I change the truths and dares?",
            "Open Prompts. You can add your own, edit or hide any of the ones the plugin ships with, " +
            "and switch between the tame and spicy pools. Hiding a shipped prompt never touches the ones you wrote, " +
            "and Restore Hidden brings them all back.");

        DrawQuestion(
            "channels",
            "Can each message go to a different channel?",
            "Yes. Settings, Chat Channels sets a channel per message type, so rules can shout while results yell. " +
            "The same page picks which channels chat triggers are read from.");

        DrawQuestion(
            "test",
            "How do I test without spamming the room?",
            "Set every channel to Echo under Settings, Chat Channels so nothing leaves your own log, " +
            "then start a round and roll /random yourself. A round with one roller resolves normally " +
            "once Minimum players is set to 1 under Settings, Game.");

        DrawQuestion(
            "venues",
            "I host at more than one venue with different rules.",
            "The Profiles page saves everything, including your prompt list, under a name you choose. " +
            "Load a profile before you start and the whole setup switches over. Profiles copy as plain text, " +
            "so you can paste one to another character or send it to a co-host.");
    }

    private static void DrawHelpQuestions()
    {
        DrawQuestion(
            "bug",
            "How do I report a bug or ask for a feature?",
            "Post in #report_bugs with what you were doing when it went wrong, screenshots if you have them. " +
            "Feature ideas go in #request_features. Both are in the Discord above.");
    }

    private static void DrawQuestion(string id, string question, string answer)
    {
        using var entry = UiDisclosure.Begin(id, question);
        if (entry.Success)
            UiText.Draw(answer, Tone.Secondary, TextSize.Small);
    }

    private static void DrawCredits()
    {
        using var card = UiCard.Begin("credits", CardStyle.Panel, "Built on the work of");
        if (!card.Success)
            return;

        using (UiList.Begin())
        {
            DrawCredit("openToD", "OpenToD by Kirin and Nilah", OpenToDUrl);
            DrawCredit("kirin", "kirin-xiv on GitHub", KirinUrl);
            DrawCredit("nilah", "nilah-xiv on GitHub", NilahUrl);
        }

        UiText.Draw(
            "The round logic here is derived from OpenToD, released under the MIT licence and left " +
            "open for others to build on. Thanks to Kirin and Nilah for that.",
            Tone.Muted);
    }

    private static void DrawCredit(string id, string label, string url)
    {
        using var row = UiRow.Begin(id);
        if (row.Action("open", FontAwesomeIcon.Globe, LinkTooltip(url)))
            OpenBrowser.TryOpen(url);

        row.FittedText(label, Tone.Secondary);
    }

    private static string LinkTooltip(string url) => $"Open in browser:\n{url}";
}
