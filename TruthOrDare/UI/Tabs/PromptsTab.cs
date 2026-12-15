using System.Collections.Generic;
using System.Linq;
using Dalamud.Bindings.ImGui;
using Dalamud.Interface;
using Dalamud.Interface.Utility.Raii;
using PluginUI.Components;
using PluginUI.Fonts;
using PluginUI.Layout;
using PluginUI.Theme;
using TruthOrDare.Config;
using TruthOrDare.Models;
using TruthOrDare.Services;

namespace TruthOrDare.UI.Tabs;

/// <summary>Draws the truth and dare lists, covering the shipped prompts and the host's own.</summary>

public sealed class PromptsTab
{
    private const int MostRepeatsAvoided = 200;
    private const int LongestPrompt = 512;
    private const int RowsBeforeScrolling = 6;
    private const float ListHeight = 380f;
    private const float AddRowStackWidth = 300f;

    private static readonly PromptRating[] PoolRatings = [PromptRating.Tame, PromptRating.Spicy, PromptRating.Both];
    private static readonly PromptRating[] PromptRatings = [PromptRating.Tame, PromptRating.Spicy];

    private readonly Configuration config;
    private readonly PromptService prompts;

    private string newTruth = "";
    private string newDare = "";
    private PromptRating newTruthRating = PromptRating.Tame;
    private PromptRating newDareRating = PromptRating.Tame;

    private string editingId = "";
    private string editingText = "";

    public PromptsTab(Configuration config, PromptService prompts)
    {
        this.config = config;
        this.prompts = prompts;
    }

    public void Draw()
    {
        DrawSettings();

        using var columns = UiColumns.Begin("prompts", [1f, 1f]);
        DrawList(PromptKind.Truth, "Truths", ref newTruth, ref newTruthRating);
        columns.Next();
        DrawList(PromptKind.Dare, "Dares", ref newDare, ref newDareRating);
    }

    private void DrawSettings()
    {
        using var card = UiCard.Begin("settings", CardStyle.Panel, "Prompt Settings");
        if (!card.Success)
            return;

        DrawDrawingRules();
        DrawAutoPost();
        DrawBulkActions();
    }

    private void DrawDrawingRules()
    {
        const string ratingTooltip =
            "Which pool !truth and !dare draw from. Both mixes the tame and spicy lists together.";
        const string repeatTooltip =
            "How many recently drawn prompts are held back before they can come up again.";

        using var columns = UiColumns.Begin("drawingRules", [1f, 1f]);
        var rating = config.Settings.PromptRating;
        if (DrawRatingCombo("pool", "Rating drawn from", PoolRatings, ref rating, ratingTooltip))
        {
            config.Settings.PromptRating = rating;
            config.Save();
        }

        columns.Next();
        var noRepeat = config.Settings.PromptNoRepeatCount;
        if (UiNumberField.Draw("noRepeat", "Avoid repeating the last", ref noRepeat, 0, MostRepeatsAvoided, repeatTooltip))
        {
            config.Settings.PromptNoRepeatCount = noRepeat;
            config.Save();
        }
    }

    private void DrawAutoPost()
    {
        const string tooltip = "When off, a drawn prompt is only shown in this window.";
        var autoPost = config.Settings.AutoPostPrompts;
        if (!UiCheckbox.Draw("autoPost", "Post drawn prompts to chat", ref autoPost, tooltip))
            return;

        config.Settings.AutoPostPrompts = autoPost;
        config.Save();
    }

    private void DrawBulkActions()
    {
        using var columns = UiColumns.Begin("bulkActions", [0f, 0f], 0f);
        DrawRestoreButton();
        columns.Next();
        DrawClearButton();
    }

    private void DrawRestoreButton()
    {
        const string tooltip = "Brings back every shipped prompt you have hidden. Your own prompts are untouched.";
        var label = $"Restore {prompts.SuppressedCount} Hidden";

        using var disabled = ImRaii.Disabled(prompts.SuppressedCount == 0);
        if (UiButton.Draw("restore", FontAwesomeIcon.Undo, label, Variant.Secondary, tooltip: tooltip))
            prompts.RestoreDefaults();
    }

    private void DrawClearButton()
    {
        const string tooltip = "Deletes every prompt you have added. The shipped list is untouched.";
        var label = $"Delete {config.CustomPrompts.Count} Custom";

        using var disabled = ImRaii.Disabled(config.CustomPrompts.Count == 0);
        if (UiGuardedButton.Draw("clear", FontAwesomeIcon.TrashAlt, label, tooltip))
            prompts.ClearCustom();
    }

    private void DrawList(PromptKind kind, string title, ref string draft, ref PromptRating rating)
    {
        var entries = prompts.All().Where(prompt => prompt.Kind == kind).ToList();
        var count = entries.Count == 1 ? "1 prompt" : $"{entries.Count} prompts";

        using var card = UiCard.Begin(title, CardStyle.Panel, title, "", count, stretch: true);
        if (!card.Success)
            return;

        DrawAddRow(kind, ref draft, ref rating);
        DrawEntries(entries);

        if (entries.Count > RowsBeforeScrolling)
            UiText.Draw($"Scroll to browse all {entries.Count} {title.ToLowerInvariant()}.", Tone.Muted, TextSize.Small);
    }

    private void DrawAddRow(PromptKind kind, ref string draft, ref PromptRating rating)
    {
        var name = kind.ToString().ToLowerInvariant();

        using var columns = UiColumns.Begin("add", [5f, 2f, 0f], AddRowStackWidth);
        UiTextField.Draw("draft", "", ref draft, LongestPrompt, $"Add a new {name}");

        columns.Next();
        DrawRatingCombo("rating", "", PromptRatings, ref rating, $"The rating your new {name} is saved with.");

        columns.Next();
        var canAdd = !string.IsNullOrWhiteSpace(draft);
        using var disabled = ImRaii.Disabled(!canAdd);
        if (!UiButton.Draw("add", FontAwesomeIcon.Plus, "Add", Variant.Positive))
            return;

        prompts.Add(kind, rating, draft);
        draft = "";
    }

    private void DrawEntries(List<PromptEntry> entries)
    {
        using var list = UiScrollArea.Begin("list", ListHeight);
        if (!list.Success)
            return;

        if (entries.Count == 0)
            UiText.Draw("This list is empty.", Tone.Muted);

        foreach (var entry in entries)
            DrawEntry(entry);
    }

    private void DrawEntry(PromptEntry entry)
    {
        if (editingId == entry.Id)
        {
            DrawEditRow(entry);
            return;
        }

        var isSpicy = entry.Rating == PromptRating.Spicy;
        var removeTooltip = entry.IsDefault ? "Hides this shipped prompt" : "Deletes this prompt";

        using var row = UiRow.Begin(entry.Id);
        row.Letter(isSpicy ? "S" : "T", isSpicy ? Tone.Error : Tone.Strong, RatingLabel(entry.Rating));

        var action = row.StackedActions("manage", FontAwesomeIcon.Pen, "Edits this prompt", FontAwesomeIcon.Times, removeTooltip);
        if (row.Action("copy", FontAwesomeIcon.Copy, "Copies this prompt"))
            ImGui.SetClipboardText(entry.Text);

        row.Text(entry.Text, Tone.Primary);

        if (action == RowAction.Top)
            BeginEdit(entry);

        if (action == RowAction.Bottom)
            prompts.Remove(entry);
    }

    private void BeginEdit(PromptEntry entry)
    {
        editingId = entry.Id;
        editingText = entry.Text;
    }

    private void DrawEditRow(PromptEntry entry)
    {
        using var id = ImRaii.PushId(entry.Id);
        using var columns = UiColumns.Begin("edit", [1f, 0f, 0f], 0f);
        UiTextField.Draw("text", "", ref editingText, LongestPrompt);

        columns.Next();
        if (UiIconButton.Draw("save", FontAwesomeIcon.Check, "Saves your changes", Variant.Positive))
        {
            prompts.Update(entry, editingText, entry.Rating);
            editingId = "";
        }

        columns.Next();
        if (UiIconButton.Draw("cancel", FontAwesomeIcon.Undo, "Keeps the prompt as it was"))
            editingId = "";
    }

    private static bool DrawRatingCombo(string id, string label, PromptRating[] options, ref PromptRating rating, string tooltip)
    {
        var hasChanged = false;

        using var combo = UiCombo.Begin(id, label, RatingLabel(rating), ComboStyle.Filled, tooltip);
        if (!combo.Success)
            return false;

        foreach (var option in options)
        {
            if (!combo.Option(RatingLabel(option), option == rating))
                continue;

            rating = option;
            hasChanged = true;
        }

        return hasChanged;
    }

    private static string RatingLabel(PromptRating rating) => rating switch
    {
        PromptRating.Tame => "Tame",
        PromptRating.Spicy => "Spicy",
        _ => "Both",
    };
}
