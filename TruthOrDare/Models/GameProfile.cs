using System;
using System.Collections.Generic;
using System.Linq;

namespace TruthOrDare.Models;

/// <summary>A named snapshot of the game settings and prompt list.</summary>

[Serializable]
public class GameProfile
{
    public string Name { get; set; } = "";
    public GameSettings Settings { get; set; } = new();

    public List<PromptEntry> CustomPrompts { get; set; } = new();

    public List<string> SuppressedDefaultPromptIds { get; set; } = new();

    public GameProfile() { }

    public GameProfile(string name, GameSettings settings, IEnumerable<PromptEntry> customPrompts, IEnumerable<string> suppressedIds)
    {
        Name = name;
        Settings = settings.Clone();
        CustomPrompts = customPrompts.Select(p => p.Clone()).ToList();
        SuppressedDefaultPromptIds = suppressedIds.ToList();
    }

    public GameProfile Clone() => new()
    {
        Name = Name,
        Settings = Settings.Clone(),
        CustomPrompts = CustomPrompts.Select(p => p.Clone()).ToList(),
        SuppressedDefaultPromptIds = new List<string>(SuppressedDefaultPromptIds),
    };
}
