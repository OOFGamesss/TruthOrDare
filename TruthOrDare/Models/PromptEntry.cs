using System;

namespace TruthOrDare.Models;

/// <summary>A single truth or dare line, either one shipped with the plugin or one the host added.</summary>

[Serializable]
public class PromptEntry
{

    public string Id { get; set; } = Guid.NewGuid().ToString("N");

    public PromptKind Kind { get; set; } = PromptKind.Truth;
    public PromptRating Rating { get; set; } = PromptRating.Tame;
    public string Text { get; set; } = "";

    public bool IsDefault { get; set; }

    public PromptEntry Clone() => new()
    {
        Id = Id,
        Kind = Kind,
        Rating = Rating,
        Text = Text,
        IsDefault = IsDefault,
    };
}
