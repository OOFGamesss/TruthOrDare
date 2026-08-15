using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using TruthOrDare.Models;

namespace TruthOrDare.Config;

/// <summary>Saves, loads and transfers named settings profiles by file and clipboard text.</summary>

public sealed class ProfileStore
{
    private const string DefaultName = "Default";

    private static readonly JsonSerializerOptions WriteOptions = new()
    {
        WriteIndented = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
    };

    private static readonly JsonSerializerOptions ReadOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        PropertyNameCaseInsensitive = true,
    };

    private readonly Configuration config;

    public ProfileStore(Configuration config) => this.config = config;

    public List<string> GetProfileNames()
    {
        var names = new List<string> { DefaultName };
        names.AddRange(config.SavedProfiles.Select(p => p.Name));
        return names.Distinct(StringComparer.OrdinalIgnoreCase).ToList();
    }

    public bool ProfileExists(string name) =>
        IsDefault(name) || Find(name) != null;

    public bool SaveCurrentAs(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            return false;

        Replace(new GameProfile(name, config.Settings, config.CustomPrompts, config.SuppressedDefaultPromptIds));
        config.CurrentProfileName = name;
        config.Save();
        return true;
    }

    public bool Load(string name)
    {
        var profile = Find(name);
        if (profile == null)
            return false;

        config.Settings = profile.Settings.Clone();
        config.CustomPrompts = profile.CustomPrompts.Select(p => p.Clone()).ToList();
        config.SuppressedDefaultPromptIds = new List<string>(profile.SuppressedDefaultPromptIds);
        config.CurrentProfileName = name;
        config.Save();
        return true;
    }

    public bool Delete(string name)
    {
        if (string.IsNullOrWhiteSpace(name) || IsDefault(name))
            return false;

        var profile = Find(name);
        if (profile == null)
            return false;

        config.SavedProfiles.Remove(profile);
        if (config.CurrentProfileName.Equals(name, StringComparison.OrdinalIgnoreCase))
            config.CurrentProfileName = DefaultName;

        config.Save();
        return true;
    }

    public string ExportToString(string name) =>
        JsonSerializer.Serialize(Snapshot(name), WriteOptions);

    public string ExportAllToString() =>
        JsonSerializer.Serialize(AllProfiles(), WriteOptions);

    public bool ExportToFile(string name, string filePath) =>
        TryWrite(filePath, () => ExportToString(name));

    public bool ExportAllToFile(string filePath) =>
        TryWrite(filePath, ExportAllToString);

    public bool ImportFromString(string json, string newName = "")
    {
        try
        {
            var profile = JsonSerializer.Deserialize<GameProfile>(json, ReadOptions);
            if (profile == null)
                return false;

            if (!string.IsNullOrWhiteSpace(newName))
                profile.Name = newName;
            if (string.IsNullOrWhiteSpace(profile.Name))
                profile.Name = "Imported Profile";

            Replace(profile);
            config.Save();
            return true;
        }
        catch (Exception)
        {
            return false;
        }
    }

    public bool ImportAllFromString(string json, bool overwriteExisting = true)
    {
        try
        {
            var profiles = JsonSerializer.Deserialize<List<GameProfile>>(json, ReadOptions);
            if (profiles == null || profiles.Count == 0)
                return false;

            foreach (var profile in profiles.Where(p => !IsDefault(p.Name)))
            {
                if (string.IsNullOrWhiteSpace(profile.Name))
                    profile.Name = "Imported Profile";

                var existing = Find(profile.Name);
                if (existing != null && !overwriteExisting)
                    continue;

                Replace(profile);
            }

            config.Save();
            return true;
        }
        catch (Exception)
        {
            return false;
        }
    }

    public bool ImportFromFile(string filePath, string newName = "") =>
        TryRead(filePath, json => ImportFromString(json, newName));

    public bool ImportAllFromFile(string filePath, bool overwriteExisting = true) =>
        TryRead(filePath, json => ImportAllFromString(json, overwriteExisting));

    private GameProfile Snapshot(string name)
    {
        if (IsDefault(name))
            return new GameProfile(DefaultName, config.Settings, config.CustomPrompts, config.SuppressedDefaultPromptIds);

        return Find(name)?.Clone()
               ?? throw new ArgumentException($"Profile '{name}' not found");
    }

    private List<GameProfile> AllProfiles()
    {
        var all = new List<GameProfile>
        {
            new(DefaultName, config.Settings, config.CustomPrompts, config.SuppressedDefaultPromptIds),
        };
        all.AddRange(config.SavedProfiles.Select(p => p.Clone()));
        return all;
    }

    private void Replace(GameProfile profile)
    {
        var existing = Find(profile.Name);
        if (existing != null)
            config.SavedProfiles.Remove(existing);

        config.SavedProfiles.Add(profile);
    }

    private GameProfile? Find(string name) =>
        config.SavedProfiles.FirstOrDefault(p => p.Name.Equals(name, StringComparison.OrdinalIgnoreCase));

    private static bool IsDefault(string name) =>
        DefaultName.Equals(name, StringComparison.OrdinalIgnoreCase);

    private static bool TryWrite(string filePath, Func<string> produce)
    {
        try
        {
            File.WriteAllText(filePath, produce());
            return true;
        }
        catch (Exception)
        {
            return false;
        }
    }

    private static bool TryRead(string filePath, Func<string, bool> consume)
    {
        try
        {
            return File.Exists(filePath) && consume(File.ReadAllText(filePath));
        }
        catch (Exception)
        {
            return false;
        }
    }
}
