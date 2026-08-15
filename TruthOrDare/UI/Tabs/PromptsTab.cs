using System;
using System.Linq;
using System.Numerics;
using Dalamud.Bindings.ImGui;
using Dalamud.Interface;
using Dalamud.Interface.Utility;
using Dalamud.Interface.Utility.Raii;
using TruthOrDare.Config;
using TruthOrDare.Models;
using TruthOrDare.Services;
using TruthOrDare.UI.Components;
using TruthOrDare.Utility;

namespace TruthOrDare.UI.Tabs;

/// <summary>Draws the truth and dare lists, covering the shipped prompts and the host's own.</summary>

public sealed class PromptsTab
{
    private readonly Configuration config;
    private readonly PromptService prompts;
    private readonly ThemedCard card = new();

    private string newTruth = "";
    private string newDare = "";
    private PromptRating newRating = PromptRating.Tame;

    private string editingId = "";
    private string editingText = "";

    public PromptsTab(Configuration config, PromptService prompts)
    {
        this.config = config;
        this.prompts = prompts;
    }

    private Vector4 Primary => config.PrimaryColour;
    private Vector4 Secondary => config.SecondaryColour;

    public void Draw()
    {
        ImGuiHelpers.ScaledDummy(4f);

        card.Draw("##PromptSettingsCard", "Prompt Settings", Primary, Secondary, DrawSettings);
        card.Draw("##TruthCard", "Truths", Primary, Secondary, () => DrawList(PromptKind.Truth, ref newTruth));
        card.Draw("##DareCard", "Dares", Primary, Secondary, () => DrawList(PromptKind.Dare, ref newDare));
    }

    private void DrawSettings()
    {
        var rating = config.Settings.PromptRating;
        if (SettingsControls.EnumCombo("Rating drawn from", ref rating, RatingLabel,
                "Which pool !truth and !dare draw from. Both mixes the tame and spicy lists together."))
        {
            config.Settings.PromptRating = rating;
            config.Save();
        }

        var noRepeat = config.Settings.PromptNoRepeatCount;
        if (SettingsControls.IntField("Avoid repeating the last", ref noRepeat, 0, 200,
                "How many recently drawn prompts are held back before they can come up again."))
        {
            config.Settings.PromptNoRepeatCount = noRepeat;
            config.Save();
        }

        var autoPost = config.Settings.AutoPostPrompts;
        if (SettingsControls.Toggle("Post drawn prompts to chat", ref autoPost,
                "When off, a drawn prompt is only shown in this window."))
        {
            config.Settings.AutoPostPrompts = autoPost;
            config.Save();
        }

        ImGuiHelpers.ScaledDummy(4f);
        DrawBulkActions();
    }

    private void DrawBulkActions()
    {
        using (ImRaii.Disabled(prompts.SuppressedCount == 0))
        {
            if (UIHelper.IconTextButton(FontAwesomeIcon.Undo, $"Restore {prompts.SuppressedCount} Hidden", "##RestoreDefaults"))
                prompts.RestoreDefaults();
        }

        if (ImGui.IsItemHovered(ImGuiHoveredFlags.AllowWhenDisabled))
            ImGui.SetTooltip("Brings back every shipped prompt you have hidden. Your own prompts are untouched.");

        ImGui.SameLine();

        using (ImRaii.Disabled(config.CustomPrompts.Count == 0))
        {
            if (UIHelper.DestructiveButton(FontAwesomeIcon.TrashAlt, $"Delete {config.CustomPrompts.Count} Custom", "##ClearCustom",
                    "Deletes every prompt you have added. The shipped list is untouched."))
                prompts.ClearCustom();
        }
    }

    private void DrawList(PromptKind kind, ref string draft)
    {
        DrawAddRow(kind, ref draft);
        ImGuiHelpers.ScaledDummy(4f);

        var entries = prompts.All().Where(p => p.Kind == kind).ToList();
        if (entries.Count == 0)
        {
            ImGui.TextUnformatted("This list is empty.");
            return;
        }

        var height = Math.Min(260f, entries.Count * 26f + 12f) * ImGuiHelpers.GlobalScale;

        using var scroll = ImRaii.Child($"##list_{kind}", new Vector2(0f, height), false);
        if (!scroll.Success)
            return;

        foreach (var entry in entries)
            DrawRow(entry);
    }

    private void DrawAddRow(PromptKind kind, ref string draft)
    {
        var buttonSize = UIHelper.CalcButtonSize(FontAwesomeIcon.Plus, "Add");
        var ratingWidth = 90f * ImGuiHelpers.GlobalScale;
        var spacing = ImGui.GetStyle().ItemSpacing.X;

        var available = ImGui.GetContentRegionAvail().X;
        ImGui.SetNextItemWidth(Math.Min(
            available - buttonSize.X - ratingWidth - spacing * 2f,
            SettingsControls.TextWidth(available)));
        ImGui.InputTextWithHint($"##new_{kind}", $"Add a new {kind.ToString().ToLowerInvariant()}", ref draft, 512);

        ImGui.SameLine();
        ImGui.SetNextItemWidth(ratingWidth);

        using (var combo = ImRaii.Combo($"##rating_{kind}", RatingLabel(newRating)))
        {
            if (combo.Success)
            {
                foreach (var option in new[] { PromptRating.Tame, PromptRating.Spicy })
                {
                    if (ImGui.Selectable(RatingLabel(option), option == newRating))
                        newRating = option;
                }
            }
        }

        ImGui.SameLine();

        var canAdd = !string.IsNullOrWhiteSpace(draft);
        using (ImRaii.Disabled(!canAdd))
        using (UIHelper.PushGreenButtonColours())
        {
            if (UIHelper.IconTextButton(FontAwesomeIcon.Plus, "Add", buttonSize, $"##add_{kind}") && canAdd)
            {
                prompts.Add(kind, newRating, draft);
                draft = "";
            }
        }
    }

    private void DrawRow(PromptEntry entry)
    {
        using var id = ImRaii.PushId(entry.Id);

        if (editingId == entry.Id)
        {
            DrawEditRow(entry);
            return;
        }

        var buttons = ImGui.GetFrameHeight() * 2f + ImGui.GetStyle().ItemSpacing.X;

        ImGui.TextColored(RatingColour(entry.Rating), entry.Rating == PromptRating.Spicy ? "S" : "T");
        if (ImGui.IsItemHovered())
            ImGui.SetTooltip(entry.Rating == PromptRating.Spicy ? "Spicy" : "Tame");

        ImGui.SameLine();

        using (ImRaii.TextWrapPos(ImGui.GetContentRegionAvail().X - buttons))
            ImGui.TextWrapped(entry.Text);

        ImGui.SameLine(ImGui.GetContentRegionMax().X - buttons);

        if (UIHelper.IconTextButton(FontAwesomeIcon.Pen, "", "##edit"))
        {
            editingId = entry.Id;
            editingText = entry.Text;
        }

        ImGui.SameLine();

        if (UIHelper.IconTextButton(FontAwesomeIcon.Times, "", "##delete"))
            prompts.Remove(entry);

        if (ImGui.IsItemHovered())
            ImGui.SetTooltip(entry.IsDefault ? "Hides this shipped prompt" : "Deletes this prompt");
    }

    private void DrawEditRow(PromptEntry entry)
    {
        var buttons = ImGui.GetFrameHeight() * 2f + ImGui.GetStyle().ItemSpacing.X;

        var available = ImGui.GetContentRegionAvail().X;
        ImGui.SetNextItemWidth(Math.Min(available - buttons, SettingsControls.TextWidth(available)));
        ImGui.InputText("##editText", ref editingText, 512);

        ImGui.SameLine();

        if (UIHelper.IconTextButton(FontAwesomeIcon.Check, "", "##saveEdit"))
        {
            prompts.Update(entry, editingText, entry.Rating);
            editingId = "";
        }

        ImGui.SameLine();

        if (UIHelper.IconTextButton(FontAwesomeIcon.Undo, "", "##cancelEdit"))
            editingId = "";
    }

    private Vector4 RatingColour(PromptRating rating) =>
        rating == PromptRating.Spicy
            ? new Vector4(0.95f, 0.45f, 0.45f, 1f)
            : ThemeColours.AccentTextMuted(Secondary);

    private static string RatingLabel(PromptRating rating) => rating switch
    {
        PromptRating.Tame => "Tame",
        PromptRating.Spicy => "Spicy",
        _ => "Both",
    };
}
