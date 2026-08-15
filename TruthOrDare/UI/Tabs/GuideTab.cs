using System.Numerics;
using Dalamud.Bindings.ImGui;
using Dalamud.Interface.Utility;
using TruthOrDare.Config;
using TruthOrDare.Services;
using TruthOrDare.UI.Components;
using TruthOrDare.Utility;

namespace TruthOrDare.UI.Tabs;

/// <summary>Draws the guide: how a round runs, the slash commands, and the chat triggers.</summary>

public sealed class GuideTab
{
    private readonly Configuration config;
    private readonly ImageService imageService;
    private readonly ThemedCard card = new();

    public GuideTab(Configuration config, ImageService imageService)
    {
        this.config = config;
        this.imageService = imageService;
    }

    private Vector4 Primary => config.PrimaryColour;
    private Vector4 Secondary => config.SecondaryColour;

    public void Draw()
    {
        ImGuiHelpers.ScaledDummy(4f);
        LogoBanner.Draw(imageService, "truthordare.png", "", 200f);
        ImGuiHelpers.ScaledDummy(8f);

        card.Draw("##HowCard", "How a Round Runs", Primary, Secondary, DrawHowItWorks);
        card.Draw("##CommandsCard", "Commands", Primary, Secondary, DrawCommands);
        card.Draw("##TriggersCard", "Chat Triggers", Primary, Secondary, DrawTriggers);
    }

    private void DrawHowItWorks()
    {
        var prefix = config.Settings.TriggerPrefix;
        var seconds = config.Settings.EntryWindowSeconds;
        var warning = config.Settings.WarningAtSeconds;

        ImGui.BulletText($"The host starts a round here or by typing {prefix}tod in chat.");
        ImGui.BulletText($"The plugin announces the game and opens entry for {seconds} seconds.");

        ImGui.Bullet();
        ImGui.TextWrapped(config.Settings.RequireJoin
            ? $"Players type {prefix}join, then /random. Rolls without a join are ignored."
            : "Players enter with /random. Every roll during the window counts.");

        ImGui.BulletText("Only the first roll from each player is recorded.");

        if (config.Settings.EnableEntryWarning)
            ImGui.BulletText($"With {warning} seconds left, the plugin posts a warning.");

        ImGui.BulletText("When entry closes, the lowest roller picks truth or dare.");
        ImGui.BulletText("The highest roller sets the question or the dare.");
        ImGui.BulletText($"Stuck for an idea? {prefix}truth or {prefix}dare draws one from your list.");
    }

    private void DrawCommands()
    {
        DrawRow("/tod", "Opens this window");
        DrawRow("/tod config", "Opens this window on the settings section");
        DrawRow("/todstart", "Starts a round");
        DrawRow("/todstop", "Cancels the round in progress");
        DrawRow("/todstatus", "Prints the current state to your own chat log");
    }

    private void DrawTriggers()
    {
        var prefix = config.Settings.TriggerPrefix;

        DrawRow($"{prefix}tod", config.Settings.HostOnlyStart ? "Starts a round, host only" : "Starts a round");
        DrawRow($"{prefix}join", config.Settings.RequireJoin ? "Enters the round" : "Enters the round, currently not required");
        DrawRow($"{prefix}truth", "The asker draws a random truth");
        DrawRow($"{prefix}dare", "The asker draws a random dare");

        ImGuiHelpers.ScaledDummy(4f);
        ImGui.TextWrapped(config.Settings.EnableChatTriggers
            ? "Triggers are on. Choose which channels are watched under Settings, Chat Channels."
            : "Triggers are switched off under Settings, Game.");
    }

    private void DrawRow(string name, string description)
    {
        ImGui.TextColored(ThemeColours.AccentText(Secondary), name);
        ImGui.SameLine(150f * ImGuiHelpers.GlobalScale);
        ImGui.TextUnformatted(description);
    }
}
