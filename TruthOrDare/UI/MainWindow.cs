using System;
using System.Numerics;
using Dalamud.Bindings.ImGui;
using Dalamud.Interface;
using Dalamud.Interface.Windowing;
using PluginUI.Layout;
using PluginUI.Theme;
using TruthOrDare.Services;
using TruthOrDare.UI.Tabs;

namespace TruthOrDare.UI;

/// <summary>Draws the main plugin window.</summary>

public sealed class MainWindow : UiWindow, IDisposable
{
    private const string PluginImage = "truthordare-small.png";
    private const string StudioImage = "oofgames-small.png";

    private enum Tab
    {
        Guide,
        Round,
        Prompts,
        Profiles,
        Settings,
        Support,
    }

    private enum SettingsSection
    {
        Game,
        Channels,
        Announcements,
        Extras,
        Ui,
    }

    private readonly RoundTab roundTab;
    private readonly PromptsTab promptsTab;
    private readonly SettingsTab settingsTab;
    private readonly SupportTab supportTab;
    private readonly GuideTab guideTab;
    private readonly RoundService rounds;
    private readonly ImageService images;

    private Tab selected = Tab.Round;
    private SettingsSection settingsSection = SettingsSection.Game;
    private bool settingsExpanded;

    public MainWindow(
        RoundTab roundTab,
        PromptsTab promptsTab,
        SettingsTab settingsTab,
        SupportTab supportTab,
        GuideTab guideTab,
        RoundService rounds,
        ImageService images)
        : base("Truth or Dare##TruthOrDareMain")
    {
        Size = new Vector2(1180f, 900f);
        SizeCondition = ImGuiCond.FirstUseEver;
        SizeConstraints = new WindowSizeConstraints
        {
            MinimumSize = new Vector2(536f, 460f),
            MaximumSize = new Vector2(float.MaxValue, float.MaxValue),
        };

        this.roundTab = roundTab;
        this.promptsTab = promptsTab;
        this.settingsTab = settingsTab;
        this.supportTab = supportTab;
        this.guideTab = guideTab;
        this.rounds = rounds;
        this.images = images;

        this.guideTab.RoundRequested += ShowRound;
    }

    public event Action? Opened;

    public event Action? Closed;

    public override void OnOpen() => Opened?.Invoke();

    public override void OnClose() => Closed?.Invoke();

    public void OpenSettings()
    {
        IsOpen = true;
        selected = Tab.Settings;
        settingsExpanded = true;
        settingsSection = SettingsSection.Game;
    }

    protected override void DrawContents()
    {
        var pluginImage = images.GetBundled(PluginImage);
        var studioImage = images.GetBundled(StudioImage);

        using (var sidebar = UiSidebar.Begin("sidebar", pluginImage, "Truth or Dare", "OOF GAMES", studioImage))
        {
            if (sidebar.Success)
                DrawSidebar(sidebar);
        }

        DrawSelectedTab();
    }

    private void ShowRound() => selected = Tab.Round;

    private void DrawSidebar(in UiSidebar.Scope sidebar)
    {
        using (var rows = sidebar.BeginRows())
        {
            if (rows.Success)
                DrawNavigation();
        }

        using var footer = sidebar.BeginFooter();
        if (footer.Success)
            DrawNavItem(Tab.Support, FontAwesomeIcon.QuestionCircle, "Support");
    }

    private void DrawNavigation()
    {
        DrawNavItem(Tab.Round, FontAwesomeIcon.DiceFive, "Round");
        DrawNavItem(Tab.Prompts, FontAwesomeIcon.CommentDots, "Prompts");
        DrawNavItem(Tab.Profiles, FontAwesomeIcon.IdBadge, "Profiles");
        DrawNavItem(Tab.Guide, FontAwesomeIcon.BookOpen, "Guide");
        DrawSettingsNav();
    }

    private void DrawNavItem(Tab tab, FontAwesomeIcon icon, string label)
    {
        if (UiSidebar.Row($"tab_{tab}", icon, label, selected == tab))
            selected = tab;
    }

    private void DrawSettingsNav()
    {
        if (UiSidebar.Group("tab_Settings", FontAwesomeIcon.Cog, "Settings", selected == Tab.Settings, settingsExpanded))
            ToggleSettings();

        if (!settingsExpanded)
            return;

        DrawSettingsSubItem(SettingsSection.Game, FontAwesomeIcon.SlidersH, "Game");
        DrawSettingsSubItem(SettingsSection.Channels, FontAwesomeIcon.Comments, "Chat Channels");
        DrawSettingsSubItem(SettingsSection.Announcements, FontAwesomeIcon.Bullhorn, "Announcements");
        DrawSettingsSubItem(SettingsSection.Extras, FontAwesomeIcon.Gem, "Extras");
        DrawSettingsSubItem(SettingsSection.Ui, FontAwesomeIcon.Palette, "UI");
    }

    private void ToggleSettings()
    {
        settingsExpanded = !settingsExpanded;
        if (settingsExpanded)
            selected = Tab.Settings;
    }

    private void DrawSettingsSubItem(SettingsSection section, FontAwesomeIcon icon, string label)
    {
        var isSelected = selected == Tab.Settings && settingsSection == section;
        if (!UiSidebar.SubRow($"settings_{section}", icon, label, isSelected))
            return;

        selected = Tab.Settings;
        settingsSection = section;
    }

    private void DrawSelectedTab()
    {
        switch (selected)
        {
            case Tab.Guide:
                DrawSessionPage("guide", "Guide", "Everything you need to get the game going.", guideTab.Draw);
                break;
            case Tab.Round:
                DrawSessionPage("round", "Round", "", roundTab.Draw);
                break;
            case Tab.Prompts:
                DrawPage("prompts", "Prompts", "Manage your truth and dare collections.", promptsTab.Draw);
                break;
            case Tab.Profiles:
                DrawPage("profiles", "Profiles", "Save, load, import and export session presets.", settingsTab.DrawProfilesSection);
                break;
            case Tab.Settings:
                DrawSettingsContent();
                break;
            case Tab.Support:
                DrawPage("support", "Support", "Truth or Dare / Support", supportTab.Draw);
                break;
        }
    }

    private void DrawSettingsContent()
    {
        switch (settingsSection)
        {
            case SettingsSection.Game:
                DrawSettingsPage("game", "Game", settingsTab.DrawGameSection);
                break;
            case SettingsSection.Channels:
                DrawSettingsPage("channels", "Chat Channels", settingsTab.DrawChannelsSection);
                break;
            case SettingsSection.Announcements:
                DrawSettingsPage("announcements", "Announcements", settingsTab.DrawAnnouncementsSection);
                break;
            case SettingsSection.Extras:
                DrawSettingsPage("extras", "Extras", settingsTab.DrawExtrasSection);
                break;
            case SettingsSection.Ui:
                DrawSettingsPage("ui", "UI", settingsTab.DrawUiSection);
                break;
        }
    }

    private void DrawSessionPage(string id, string title, string subtitle, Action drawContents)
    {
        var hasSession = rounds.HasSessionData;
        var badge = hasSession ? "Session in progress" : "No session yet";
        var badgeTone = hasSession ? Tone.Success : Tone.Muted;

        using var page = UiPage.Begin(id, title, subtitle, badge, badgeTone);
        if (page.Success)
            drawContents();
    }

    private static void DrawPage(string id, string title, string subtitle, Action drawContents)
    {
        using var page = UiPage.Begin(id, title, subtitle);
        if (page.Success)
            drawContents();
    }

    private static void DrawSettingsPage(string id, string name, Action drawContents) =>
        DrawPage($"settings_{id}", $"Settings / {name}", $"Truth or Dare / Settings / {name}", drawContents);

    public void Dispose() => guideTab.RoundRequested -= ShowRound;
}
