using PluginUI.Components;
using PluginUI.Theme;

namespace TruthOrDare.UI.Tabs;

/// <summary>Draws the UI settings.</summary>

public sealed partial class SettingsTab
{
    public void DrawUiSection()
    {
        var result = UiThemeEditor.Draw("theme");
        if (result == ThemeEditorResult.None)
            return;

        config.ThemeOverrides = Palette.ExportChanges();
        config.Save();
    }
}
