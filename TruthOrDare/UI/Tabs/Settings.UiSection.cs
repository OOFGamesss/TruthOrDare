using System.Numerics;
using Dalamud.Bindings.ImGui;
using Dalamud.Interface;
using Dalamud.Interface.Utility;
using TruthOrDare.Config;
using TruthOrDare.UI.Components;
using TruthOrDare.Utility;

namespace TruthOrDare.UI.Tabs;

/// <summary>Draws the UI settings.</summary>

public sealed partial class SettingsTab
{
    public void DrawUiSection()
    {
        ImGuiHelpers.ScaledDummy(4f);
        card.Draw("##ThemeCard", "Theme Colours", Primary, Secondary, DrawThemeColours);
    }

    private void DrawThemeColours()
    {
        ImGui.TextWrapped(
            "The primary colour tints the window, panels, and buttons. " +
            "The secondary colour is used for headings, highlights, and the selected sidebar row.");

        ImGuiHelpers.ScaledDummy(6f);

        var primary = config.PrimaryColour;
        if (ImGui.ColorEdit4("Primary", ref primary, ImGuiColorEditFlags.NoInputs | ImGuiColorEditFlags.AlphaPreview))
        {
            config.PrimaryColour = primary;
            config.Save();
        }

        var secondary = config.SecondaryColour;
        if (ImGui.ColorEdit4("Secondary", ref secondary, ImGuiColorEditFlags.NoInputs | ImGuiColorEditFlags.AlphaPreview))
        {
            config.SecondaryColour = secondary;
            config.Save();
        }

        ImGuiHelpers.ScaledDummy(6f);

        if (!UIHelper.IconTextButton(FontAwesomeIcon.Undo, "Reset Colours", "##ResetColours"))
            return;

        config.PrimaryColour = Configuration.DefaultPrimaryColour;
        config.SecondaryColour = Configuration.DefaultSecondaryColour;
        config.Save();
    }
}
