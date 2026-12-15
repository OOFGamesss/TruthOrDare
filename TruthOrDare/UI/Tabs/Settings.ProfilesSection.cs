using System;
using Dalamud.Bindings.ImGui;
using Dalamud.Interface;
using Dalamud.Interface.Utility.Raii;
using PluginUI.Components;
using PluginUI.Layout;
using PluginUI.Theme;

namespace TruthOrDare.UI.Tabs;

/// <summary>Draws the profile management: save, load, delete, and move settings between characters via the clipboard.</summary>

public sealed partial class SettingsTab
{
    private const string DefaultProfile = "Default";
    private const int LongestProfileName = 64;
    private const float SaveRowStackWidth = 300f;

    private string newProfileName = "";
    private string selectedProfile = DefaultProfile;
    private string profileFeedback = "";

    public void DrawProfilesSection()
    {
        DrawSaveProfile();

        using var columns = UiColumns.Begin("profiles", [1f, 1f]);
        DrawManageProfiles();
        columns.Next();
        DrawTransferProfiles();
    }

    private void DrawSaveProfile()
    {
        using var card = UiCard.Begin("save", CardStyle.Panel, "Save a Profile");
        if (!card.Success)
            return;

        UiText.Draw(
            "A profile stores every game setting, every announcement, and your prompt list. " +
            "Handy when you host at more than one venue.");

        UiNotice.DrawValue("CURRENTLY LOADED", config.CurrentProfileName);
        DrawSaveRow();
    }

    private void DrawSaveRow()
    {
        var canSave = !string.IsNullOrWhiteSpace(newProfileName);

        using var columns = UiColumns.Begin("saveRow", [1f, 0f], SaveRowStackWidth);
        UiTextField.Draw("name", "Profile name", ref newProfileName, LongestProfileName, "Profile name");

        columns.NextBelowLabel();
        using var disabled = ImRaii.Disabled(!canSave);
        if (!UiButton.Draw("save", FontAwesomeIcon.Save, "Save profile", Variant.Positive))
            return;

        var name = newProfileName.Trim();
        profiles.SaveCurrentAs(name);
        selectedProfile = name;
        newProfileName = "";
        profileFeedback = $"Saved '{name}'.";
    }

    private void DrawManageProfiles()
    {
        using var card = UiCard.Begin("manage", CardStyle.Panel, "Saved Profiles", "Choose a profile to load or remove.", stretch: true);
        if (!card.Success)
            return;

        DrawProfileCombo();

        var isDefault = selectedProfile.Equals(DefaultProfile, StringComparison.OrdinalIgnoreCase);
        using (var columns = UiColumns.Begin("manageButtons", [0f, 0f], 0f))
        {
            DrawLoadButton(isDefault);
            columns.Next();
            DrawDeleteButton(isDefault);
        }

        DrawFeedback();
    }

    private void DrawProfileCombo()
    {
        using var combo = UiCombo.Begin("selected", "Saved profile", selectedProfile);
        if (!combo.Success)
            return;

        foreach (var name in profiles.GetProfileNames())
        {
            if (combo.Option(name, name == selectedProfile))
                selectedProfile = name;
        }
    }

    private void DrawLoadButton(bool isDefault)
    {
        var tooltip = isDefault
            ? "Default is your live settings, so there is nothing to load."
            : "Replaces your settings, announcements and prompts with this profile.";

        using var disabled = ImRaii.Disabled(isDefault);
        if (!UiButton.Draw("load", FontAwesomeIcon.Download, "Load", Variant.Secondary, tooltip: tooltip))
            return;

        profileFeedback = profiles.Load(selectedProfile)
            ? $"Loaded '{selectedProfile}'."
            : $"Could not load '{selectedProfile}'.";
    }

    private void DrawDeleteButton(bool isDefault)
    {
        var tooltip = $"Deletes the profile '{selectedProfile}' and everything saved in it.";

        using var disabled = ImRaii.Disabled(isDefault);
        if (!UiGuardedButton.Draw("delete", FontAwesomeIcon.TrashAlt, "Delete", tooltip))
            return;

        profileFeedback = profiles.Delete(selectedProfile)
            ? $"Deleted '{selectedProfile}'."
            : $"Could not delete '{selectedProfile}'.";

        selectedProfile = DefaultProfile;
    }

    private void DrawTransferProfiles()
    {
        using var card = UiCard.Begin("transfer", CardStyle.Panel, "Import and Export", stretch: true);
        if (!card.Success)
            return;

        UiText.Draw("Profiles move as plain text, so you can paste one to another character or share it with a co-host.");

        using (var columns = UiColumns.Begin("copyButtons", [1f, 1f], FieldStackWidth))
        {
            if (UiButton.Draw("copySelected", FontAwesomeIcon.Copy, "Copy Selected", Variant.Secondary, fill: true))
                CopyProfile(selectedProfile);

            columns.Next();
            if (UiButton.Draw("copyAll", FontAwesomeIcon.Copy, "Copy All", Variant.Secondary, fill: true))
                CopyAllProfiles();
        }

        using (var columns = UiColumns.Begin("pasteButtons", [1f, 1f], FieldStackWidth))
        {
            if (UiButton.Draw("pasteOne", FontAwesomeIcon.Paste, "Paste One", Variant.Secondary, fill: true))
                PasteProfile();

            columns.Next();
            DrawPasteAllButton();
        }

        DrawFeedback();
    }

    private void DrawPasteAllButton()
    {
        const string tooltip = "Reads a whole profile list from the clipboard, replacing any profile of the same name.";
        if (!UiGuardedButton.Draw("pasteAll", FontAwesomeIcon.Paste, "Paste All", tooltip, fill: true))
            return;

        profileFeedback = profiles.ImportAllFromString(ImGui.GetClipboardText())
            ? "Imported profiles from the clipboard."
            : "The clipboard did not contain a profile list.";
    }

    private void CopyProfile(string name)
    {
        try
        {
            ImGui.SetClipboardText(profiles.ExportToString(name));
            profileFeedback = $"Copied '{name}' to the clipboard.";
        }
        catch (ArgumentException)
        {
            profileFeedback = $"Could not find '{name}'.";
        }
    }

    private void CopyAllProfiles()
    {
        ImGui.SetClipboardText(profiles.ExportAllToString());
        profileFeedback = "Copied every profile to the clipboard.";
    }

    private void PasteProfile()
    {
        profileFeedback = profiles.ImportFromString(ImGui.GetClipboardText())
            ? "Imported a profile from the clipboard."
            : "The clipboard did not contain a profile.";
    }

    private void DrawFeedback()
    {
        if (profileFeedback.Length == 0)
            return;

        UiText.Draw(profileFeedback, Tone.Accent);
    }
}
