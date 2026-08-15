using System.Numerics;
using TruthOrDare.Config;
using TruthOrDare.Models;
using TruthOrDare.UI.Components;

namespace TruthOrDare.UI.Tabs;

/// <summary>Draws the settings tab.</summary>

public sealed partial class SettingsTab
{
    private readonly Configuration config;
    private readonly ProfileStore profiles;
    private readonly ThemedCard card = new();

    public SettingsTab(Configuration config, ProfileStore profiles)
    {
        this.config = config;
        this.profiles = profiles;
    }

    private GameSettings Settings => config.Settings;
    private Vector4 Primary => config.PrimaryColour;
    private Vector4 Secondary => config.SecondaryColour;

    private void SaveIf(bool changed)
    {
        if (changed)
            config.Save();
    }
}
