using System;
using System.Numerics;
using Dalamud.Bindings.ImGui;
using Dalamud.Interface;
using Dalamud.Interface.Utility;
using Dalamud.Interface.Utility.Raii;
using Dalamud.Interface.Windowing;
using TruthOrDare.Config;
using TruthOrDare.UI.Tabs;
using TruthOrDare.Utility;

namespace TruthOrDare.UI;

/// <summary>Draws the main plugin window.</summary>

public sealed class MainWindow : Window, IDisposable
{

    private const float BottomPadding = 12f;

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
    private readonly Configuration config;

    private Tab selected = Tab.Round;
    private SettingsSection settingsSection = SettingsSection.Game;
    private bool settingsExpanded;
    private int pushedColours;

    public MainWindow(
        RoundTab roundTab,
        PromptsTab promptsTab,
        SettingsTab settingsTab,
        SupportTab supportTab,
        GuideTab guideTab,
        Configuration config)
        : base("Truth or Dare##TruthOrDareMain")
    {
        SizeConstraints = new WindowSizeConstraints
        {
            MinimumSize = new Vector2(720, 460),
            MaximumSize = new Vector2(float.MaxValue, float.MaxValue),
        };

        this.roundTab = roundTab;
        this.promptsTab = promptsTab;
        this.settingsTab = settingsTab;
        this.supportTab = supportTab;
        this.guideTab = guideTab;
        this.config = config;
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

    public override void PreDraw()
    {
        pushedColours = 0;
        var p = config.PrimaryColour;
        var s = config.SecondaryColour;

        ImGui.PushStyleColor(ImGuiCol.WindowBg, ThemeColours.TintedWindowBg(p));
        ImGui.PushStyleColor(ImGuiCol.PopupBg, ThemeColours.TintedPopupBg(p));
        ImGui.PushStyleColor(ImGuiCol.FrameBg, ThemeColours.ActiveFrameBg(p));
        ImGui.PushStyleColor(ImGuiCol.FrameBgHovered, ThemeColours.ActiveFrameBgHovered(p));
        ImGui.PushStyleColor(ImGuiCol.FrameBgActive, ThemeColours.ActiveFrameBgActive(p));
        ImGui.PushStyleColor(ImGuiCol.Tab, ThemeColours.TabNormal(p));
        ImGui.PushStyleColor(ImGuiCol.TabHovered, ThemeColours.TabHovered(p));
        ImGui.PushStyleColor(ImGuiCol.TabActive, ThemeColours.TabSelected(p));
        ImGui.PushStyleColor(ImGuiCol.TabUnfocused, ThemeColours.TabUnfocused(p));
        ImGui.PushStyleColor(ImGuiCol.TabUnfocusedActive, ThemeColours.TabSelected(p));
        ImGui.PushStyleColor(ImGuiCol.Button, ThemeColours.ButtonNormal(p));
        ImGui.PushStyleColor(ImGuiCol.ButtonHovered, ThemeColours.ButtonHovered(p));
        ImGui.PushStyleColor(ImGuiCol.ButtonActive, ThemeColours.ButtonPressed(p));
        ImGui.PushStyleColor(ImGuiCol.Header, ThemeColours.CardBackground(p));
        ImGui.PushStyleColor(ImGuiCol.HeaderHovered, ThemeColours.FaqHeaderHovered(p));
        ImGui.PushStyleColor(ImGuiCol.HeaderActive, ThemeColours.FaqHeaderActive(p));
        ImGui.PushStyleColor(ImGuiCol.ScrollbarGrab, ThemeColours.ScrollbarGrab(p));
        ImGui.PushStyleColor(ImGuiCol.ScrollbarGrabHovered, ThemeColours.ScrollbarGrabHovered(p));
        ImGui.PushStyleColor(ImGuiCol.ScrollbarGrabActive, ThemeColours.ScrollbarGrabActive(p));
        ImGui.PushStyleColor(ImGuiCol.Border, ThemeColours.InactiveBorder(p));
        ImGui.PushStyleColor(ImGuiCol.Separator, ThemeColours.SectionSeparator(p));
        ImGui.PushStyleColor(ImGuiCol.TitleBg, ThemeColours.TitleBg(p));
        ImGui.PushStyleColor(ImGuiCol.TitleBgActive, ThemeColours.TitleBgActive(p));
        ImGui.PushStyleColor(ImGuiCol.TitleBgCollapsed, ThemeColours.TitleBg(p));
        ImGui.PushStyleColor(ImGuiCol.CheckMark, ThemeColours.ActiveCheckMark(s));
        ImGui.PushStyleColor(ImGuiCol.SliderGrab, s);
        ImGui.PushStyleColor(ImGuiCol.SliderGrabActive, s);
        pushedColours = 27;
    }

    public override void PostDraw()
    {
        if (pushedColours > 0)
            ImGui.PopStyleColor(pushedColours);
    }

    public override void Draw()
    {
        var sidebarWidth = 170f * ImGuiHelpers.GlobalScale;

        using (var sidebar = ImRaii.Child("##TruthOrDareSidebar", new Vector2(sidebarWidth, 0f), true))
        {
            if (sidebar.Success)
                DrawSidebar();
        }

        ImGui.SameLine();

        using var content = ImRaii.Child("##TruthOrDareContent", Vector2.Zero, false);
        if (!content.Success)
            return;

        DrawSelectedTab();
        DrawBottomPadding();
    }

    /// <summary>Adds breathing room below the page, but only once it already scrolls.</summary>
    private static void DrawBottomPadding()
    {
        if (ImGui.GetCursorPosY() <= ImGui.GetWindowHeight())
            return;

        ImGuiHelpers.ScaledDummy(BottomPadding);
    }

    private void DrawSidebar()
    {
        ImGuiHelpers.ScaledDummy(4f);
        DrawNavItem(Tab.Guide, FontAwesomeIcon.BookOpen, "Guide");

        ImGuiHelpers.ScaledDummy(4f);
        ImGui.Separator();
        ImGuiHelpers.ScaledDummy(4f);

        DrawNavItem(Tab.Round, FontAwesomeIcon.Dice, "Round");
        DrawNavItem(Tab.Prompts, FontAwesomeIcon.CommentDots, "Prompts");

        ImGuiHelpers.ScaledDummy(4f);
        ImGui.Separator();
        ImGuiHelpers.ScaledDummy(4f);

        DrawNavItem(Tab.Profiles, FontAwesomeIcon.Save, "Profiles");
        DrawSettingsNav();

        ImGuiHelpers.ScaledDummy(4f);
        ImGui.Separator();
        ImGuiHelpers.ScaledDummy(4f);

        DrawNavItem(Tab.Support, FontAwesomeIcon.QuestionCircle, "Support");
    }

    private void DrawNavItem(Tab tab, FontAwesomeIcon icon, string label)
    {
        if (!DrawSidebarRow($"tab_{tab}", icon, label, selected == tab))
            return;

        selected = tab;
    }

    private void DrawSettingsNav()
    {
        var chevron = settingsExpanded ? FontAwesomeIcon.ChevronDown : FontAwesomeIcon.ChevronRight;

        if (DrawSidebarRow("tab_Settings", FontAwesomeIcon.Cog, "Settings", selected == Tab.Settings, 0f, chevron))
        {
            settingsExpanded = !settingsExpanded;
            if (settingsExpanded)
                selected = Tab.Settings;
        }

        if (!settingsExpanded)
            return;

        var indent = 18f * ImGuiHelpers.GlobalScale;
        DrawSettingsSubItem(SettingsSection.Game, FontAwesomeIcon.SlidersH, "Game", indent);
        DrawSettingsSubItem(SettingsSection.Channels, FontAwesomeIcon.Comments, "Chat Channels", indent);
        DrawSettingsSubItem(SettingsSection.Announcements, FontAwesomeIcon.Bullhorn, "Announcements", indent);
        DrawSettingsSubItem(SettingsSection.Extras, FontAwesomeIcon.Gem, "Extras", indent);
        DrawSettingsSubItem(SettingsSection.Ui, FontAwesomeIcon.Palette, "UI", indent);
    }

    private void DrawSettingsSubItem(SettingsSection section, FontAwesomeIcon icon, string label, float indent)
    {
        var isSelected = selected == Tab.Settings && settingsSection == section;
        if (!DrawSidebarRow($"settings_{section}", icon, label, isSelected, indent))
            return;

        selected = Tab.Settings;
        settingsSection = section;
    }

    private bool DrawSidebarRow(string id, FontAwesomeIcon icon, string label, bool isSelected, float indent = 0f, FontAwesomeIcon? trailingIcon = null)
    {
        var style = ImGui.GetStyle();
        var scale = ImGuiHelpers.GlobalScale;

        var width = ImGui.GetContentRegionAvail().X;
        var height = ImGui.GetTextLineHeight() + style.FramePadding.Y * 2f + 6f * scale;

        var origin = ImGui.GetCursorScreenPos();
        var clicked = ImGui.Selectable($"##sidebar_{id}", isSelected, ImGuiSelectableFlags.None, new Vector2(width, height));

        var dl = ImGui.GetWindowDrawList();
        var iconFont = UiBuilder.IconFont;
        var fontSize = ImGui.GetFontSize();
        var iconStr = icon.ToIconString();

        ImGui.PushFont(iconFont);
        var iconSize = ImGui.CalcTextSize(iconStr);
        ImGui.PopFont();

        var contentColour = isSelected
            ? ImGui.GetColorU32(config.SecondaryColour)
            : ImGui.GetColorU32(ImGuiCol.Text);

        var iconBoxWidth = 26f * scale;
        var padX = 8f * scale + indent;

        var iconPos = new Vector2(
            origin.X + padX + (iconBoxWidth - iconSize.X) * 0.5f,
            origin.Y + (height - iconSize.Y) * 0.5f);
        dl.AddText(iconFont, fontSize, iconPos, contentColour, iconStr);

        var labelSize = ImGui.CalcTextSize(label);
        var labelPos = new Vector2(
            origin.X + padX + iconBoxWidth + style.ItemInnerSpacing.X,
            origin.Y + (height - labelSize.Y) * 0.5f);
        dl.AddText(labelPos, contentColour, label);

        if (trailingIcon.HasValue)
        {
            var trailingStr = trailingIcon.Value.ToIconString();
            ImGui.PushFont(iconFont);
            var trailingSize = ImGui.CalcTextSize(trailingStr);
            ImGui.PopFont();

            var trailingPos = new Vector2(
                origin.X + width - trailingSize.X - 8f * scale,
                origin.Y + (height - trailingSize.Y) * 0.5f);
            dl.AddText(iconFont, fontSize, trailingPos, contentColour, trailingStr);
        }

        return clicked;
    }

    private void DrawSelectedTab()
    {
        switch (selected)
        {
            case Tab.Guide: guideTab.Draw(); break;
            case Tab.Round: roundTab.Draw(); break;
            case Tab.Prompts: promptsTab.Draw(); break;
            case Tab.Profiles: settingsTab.DrawProfilesSection(); break;
            case Tab.Settings: DrawSettingsContent(); break;
            case Tab.Support: supportTab.Draw(); break;
        }
    }

    private void DrawSettingsContent()
    {
        switch (settingsSection)
        {
            case SettingsSection.Game: settingsTab.DrawGameSection(); break;
            case SettingsSection.Channels: settingsTab.DrawChannelsSection(); break;
            case SettingsSection.Announcements: settingsTab.DrawAnnouncementsSection(); break;
            case SettingsSection.Extras: settingsTab.DrawExtrasSection(); break;
            case SettingsSection.Ui: settingsTab.DrawUiSection(); break;
        }
    }

    public void Dispose()
    {
    }
}
