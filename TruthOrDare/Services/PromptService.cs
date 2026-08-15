using System;
using System.Collections.Generic;
using System.Linq;
using TruthOrDare.Config;
using TruthOrDare.Models;

namespace TruthOrDare.Services;

/// <summary>Owns the truth and dare lists, combining shipped and host-added prompts on the way out.</summary>

public sealed class PromptService
{
    private readonly Configuration config;
    private readonly Queue<string> recentIds = new();
    private readonly Random random = new();

    public PromptService(Configuration config) => this.config = config;

    public int Revision { get; private set; }

    public IReadOnlyCollection<string> RecentIds => recentIds;

    public void RestoreRecent(IEnumerable<string> ids)
    {
        recentIds.Clear();

        foreach (var id in ids)
            recentIds.Enqueue(id);

        Revision++;
    }

    public IReadOnlyList<PromptEntry> All()
    {
        var suppressed = new HashSet<string>(config.SuppressedDefaultPromptIds, StringComparer.OrdinalIgnoreCase);

        return DefaultPrompts.All
            .Where(p => !suppressed.Contains(p.Id))
            .Concat(config.CustomPrompts)
            .ToList();
    }

    public IReadOnlyList<PromptEntry> Pool(PromptKind kind)
    {
        var rating = config.Settings.PromptRating;

        return All()
            .Where(p => p.Kind == kind)
            .Where(p => rating == PromptRating.Both || p.Rating == rating)
            .ToList();
    }

    public PromptEntry? Draw(PromptKind kind)
    {
        var pool = Pool(kind);
        if (pool.Count == 0)
            return null;

        var fresh = pool.Where(p => !recentIds.Contains(p.Id)).ToList();
        var choice = fresh.Count > 0 ? fresh[random.Next(fresh.Count)] : pool[random.Next(pool.Count)];

        Remember(choice.Id, pool.Count);
        return choice;
    }

    public void Add(PromptKind kind, PromptRating rating, string text)
    {
        if (string.IsNullOrWhiteSpace(text))
            return;

        config.CustomPrompts.Add(new PromptEntry
        {
            Kind = kind,
            Rating = rating == PromptRating.Both ? PromptRating.Tame : rating,
            Text = text.Trim(),
            IsDefault = false,
        });

        config.Save();
    }

    public void Update(PromptEntry entry, string text, PromptRating rating)
    {
        if (string.IsNullOrWhiteSpace(text))
            return;

        if (entry.IsDefault)
        {
            Suppress(entry);
            Add(entry.Kind, rating, text);
            return;
        }

        var custom = config.CustomPrompts.FirstOrDefault(p => p.Id == entry.Id);
        if (custom == null)
            return;

        custom.Text = text.Trim();
        custom.Rating = rating == PromptRating.Both ? custom.Rating : rating;
        config.Save();
    }

    public void Remove(PromptEntry entry)
    {
        if (entry.IsDefault)
        {
            Suppress(entry);
            return;
        }

        config.CustomPrompts.RemoveAll(p => p.Id == entry.Id);
        config.Save();
    }

    public void RestoreDefaults()
    {
        config.SuppressedDefaultPromptIds.Clear();
        config.Save();
    }

    public void ClearCustom()
    {
        config.CustomPrompts.Clear();
        config.Save();
    }

    public int SuppressedCount => config.SuppressedDefaultPromptIds.Count;

    private void Suppress(PromptEntry entry)
    {
        if (!config.SuppressedDefaultPromptIds.Contains(entry.Id))
            config.SuppressedDefaultPromptIds.Add(entry.Id);

        config.Save();
    }

    private void Remember(string id, int poolSize)
    {
        var limit = Math.Max(0, Math.Min(config.Settings.PromptNoRepeatCount, poolSize - 1));

        recentIds.Enqueue(id);
        while (recentIds.Count > limit)
            recentIds.Dequeue();

        Revision++;
    }
}
