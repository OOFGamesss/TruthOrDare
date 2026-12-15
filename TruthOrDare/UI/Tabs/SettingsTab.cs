using System;
using PluginUI.Components;
using TruthOrDare.Config;
using TruthOrDare.Models;

namespace TruthOrDare.UI.Tabs;

/// <summary>Draws the settings tab.</summary>

public sealed partial class SettingsTab
{
    private const float FieldStackWidth = 260f;

    private readonly Configuration config;
    private readonly ProfileStore profiles;

    public SettingsTab(Configuration config, ProfileStore profiles)
    {
        this.config = config;
        this.profiles = profiles;
    }

    private GameSettings Settings => config.Settings;

    private void DrawToggle(string id, string label, bool current, Action<bool> apply, string tooltip = "")
    {
        var value = current;
        if (!UiCheckbox.Draw(id, label, ref value, tooltip))
            return;

        apply(value);
        config.Save();
    }

    private void DrawNumber(string id, string label, int current, int min, int max, Action<int> apply, string tooltip = "")
    {
        var value = current;
        if (!UiNumberField.Draw(id, label, ref value, min, max, tooltip))
            return;

        apply(value);
        config.Save();
    }

    private void DrawTextField(string id, string label, string current, int maxLength, Action<string> apply, string tooltip = "")
    {
        var value = current;
        if (!UiTextField.Draw(id, label, ref value, maxLength, "", tooltip))
            return;

        apply(value);
        config.Save();
    }
}
