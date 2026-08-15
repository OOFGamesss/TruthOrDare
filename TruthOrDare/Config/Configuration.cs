using System;
using System.Collections.Generic;
using System.Numerics;
using Dalamud.Configuration;
using Dalamud.Plugin;
using TruthOrDare.Models;

namespace TruthOrDare.Config;

/// <summary>Saved settings and persistent state. Round settings live in Settings so profiles can snapshot them in one step.</summary>

[Serializable]
public class Configuration : IPluginConfiguration
{
    public int Version { get; set; } = 2;

    public GameSettings Settings { get; set; } = new();

    public List<PromptEntry> CustomPrompts { get; set; } = new();

    public List<string> SuppressedDefaultPromptIds { get; set; } = new();

    public List<GameProfile> SavedProfiles { get; set; } = new();
    public string CurrentProfileName { get; set; } = "Default";

    public string LocalPlayerName { get; set; } = "";

    public string LastWinner { get; set; } = "";
    public List<string> LastWinners { get; set; } = new();

    public RoundStatistics Statistics { get; set; } = new();

    public RoundSnapshot? SavedRound { get; set; }

    public static readonly Vector4 DefaultPrimaryColour = new(0.24f, 0.455f, 0.996f, 1f);
    public static readonly Vector4 DefaultSecondaryColour = new(1f, 0.33f, 0.37f, 1f);

    public Vector4 PrimaryColour { get; set; } = DefaultPrimaryColour;
    public Vector4 SecondaryColour { get; set; } = DefaultSecondaryColour;

    [NonSerialized]
    private IDalamudPluginInterface? pluginInterface;

    public void Initialize(IDalamudPluginInterface pluginInterface)
    {
        this.pluginInterface = pluginInterface;

        EnsureDefaults();

        if (TidyTriggerChannels())
            Save();
    }

    private void EnsureDefaults()
    {
        Settings ??= new GameSettings();
        Statistics ??= new RoundStatistics();
        CustomPrompts ??= new List<PromptEntry>();
        SuppressedDefaultPromptIds ??= new List<string>();
        SavedProfiles ??= new List<GameProfile>();
        LastWinners ??= new List<string>();

        Settings.ChatChannels ??= new ChatChannelSettings();
    }

    private bool TidyTriggerChannels()
    {
        var tidied = Settings.ChatChannels.RemoveDuplicateTriggerChannels();

        foreach (var profile in SavedProfiles)
            tidied |= profile.Settings?.ChatChannels?.RemoveDuplicateTriggerChannels() ?? false;

        return tidied;
    }

    public void Save() => pluginInterface?.SavePluginConfig(this);

    public void ClearLastWinners()
    {
        LastWinner = "";
        LastWinners.Clear();
        Save();
    }
}
