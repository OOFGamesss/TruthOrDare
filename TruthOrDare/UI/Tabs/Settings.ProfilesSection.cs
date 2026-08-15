using System;
using Dalamud.Bindings.ImGui;
using Dalamud.Interface;
using Dalamud.Interface.Utility;
using Dalamud.Interface.Utility.Raii;
using TruthOrDare.UI.Components;
using TruthOrDare.Utility;

namespace TruthOrDare.UI.Tabs;

/// <summary>Draws the profile management: save, load, delete, and move settings between characters via the clipboard.</summary>

public sealed partial class SettingsTab
{
    private string newProfileName = "";
    private string selectedProfile = "Default";
    private string profileFeedback = "";

    public void DrawProfilesSection()
    {
        ImGuiHelpers.ScaledDummy(4f);

        card.Draw("##SaveProfileCard", "Save a Profile", Primary, Secondary, DrawSaveProfile);
        card.Draw("##ManageProfileCard", "Saved Profiles", Primary, Secondary, DrawManageProfiles);
        card.Draw("##TransferProfileCard", "Import and Export", Primary, Secondary, DrawTransferProfiles);
    }

    private void DrawSaveProfile()
    {
        ImGui.TextWrapped(
            "A profile stores every game setting, every announcement, and your prompt list. " +
            "Handy when you host at more than one venue.");

        ImGuiHelpers.ScaledDummy(4f);
        ImGui.TextUnformatted($"Currently loaded: {config.CurrentProfileName}");
        ImGuiHelpers.ScaledDummy(4f);

        var buttonSize = UIHelper.CalcButtonSize(FontAwesomeIcon.Save, "Save");
        var spacing = ImGui.GetStyle().ItemSpacing.X;

        var available = ImGui.GetContentRegionAvail().X;
        ImGui.SetNextItemWidth(Math.Min(available - buttonSize.X - spacing, SettingsControls.TextWidth(available)));
        ImGui.InputTextWithHint("##profileName", "Profile name", ref newProfileName, 64);

        ImGui.SameLine();

        var canSave = !string.IsNullOrWhiteSpace(newProfileName);
        using (ImRaii.Disabled(!canSave))
        using (UIHelper.PushGreenButtonColours())
        {
            if (UIHelper.IconTextButton(FontAwesomeIcon.Save, "Save", buttonSize, "##saveProfile") && canSave)
            {
                var name = newProfileName.Trim();
                profiles.SaveCurrentAs(name);
                selectedProfile = name;
                newProfileName = "";
                profileFeedback = $"Saved '{name}'.";
            }
        }
    }

    private void DrawManageProfiles()
    {
        var names = profiles.GetProfileNames();

        ImGui.SetNextItemWidth(240f * ImGuiHelpers.GlobalScale);
        using (var combo = ImRaii.Combo("##profileSelect", selectedProfile))
        {
            if (combo.Success)
            {
                foreach (var name in names)
                {
                    if (ImGui.Selectable(name, name == selectedProfile))
                        selectedProfile = name;
                }
            }
        }

        ImGuiHelpers.ScaledDummy(4f);

        var isDefault = selectedProfile.Equals("Default", StringComparison.OrdinalIgnoreCase);

        using (ImRaii.Disabled(isDefault))
        {
            if (UIHelper.IconTextButton(FontAwesomeIcon.FolderOpen, "Load", "##loadProfile"))
            {
                profileFeedback = profiles.Load(selectedProfile)
                    ? $"Loaded '{selectedProfile}'."
                    : $"Could not load '{selectedProfile}'.";
            }
        }

        if (isDefault && ImGui.IsItemHovered(ImGuiHoveredFlags.AllowWhenDisabled))
            ImGui.SetTooltip("Default is your live settings, so there is nothing to load.");

        ImGui.SameLine();

        using (ImRaii.Disabled(isDefault))
        {
            if (UIHelper.DestructiveButton(FontAwesomeIcon.TrashAlt, "Delete", "##deleteProfile",
                    $"Deletes the profile '{selectedProfile}' and everything saved in it."))
            {
                profileFeedback = profiles.Delete(selectedProfile)
                    ? $"Deleted '{selectedProfile}'."
                    : $"Could not delete '{selectedProfile}'.";

                selectedProfile = "Default";
            }
        }

        DrawFeedback();
    }

    private void DrawTransferProfiles()
    {
        ImGui.TextWrapped("Profiles move as plain text, so you can paste one to another character or share it with a co-host.");
        ImGuiHelpers.ScaledDummy(4f);

        if (UIHelper.IconTextButton(FontAwesomeIcon.Copy, "Copy Selected", "##exportProfile"))
            CopyProfile(selectedProfile);

        ImGui.SameLine();

        if (UIHelper.IconTextButton(FontAwesomeIcon.Copy, "Copy All", "##exportAllProfiles"))
        {
            ImGui.SetClipboardText(profiles.ExportAllToString());
            profileFeedback = "Copied every profile to the clipboard.";
        }

        ImGuiHelpers.ScaledDummy(4f);

        if (UIHelper.IconTextButton(FontAwesomeIcon.Paste, "Paste One", "##importProfile"))
        {
            profileFeedback = profiles.ImportFromString(ImGui.GetClipboardText())
                ? "Imported a profile from the clipboard."
                : "The clipboard did not contain a profile.";
        }

        ImGui.SameLine();

        if (UIHelper.DestructiveButton(FontAwesomeIcon.Paste, "Paste All", "##importAllProfiles",
                "Reads a whole profile list from the clipboard, replacing any profile of the same name."))
        {
            profileFeedback = profiles.ImportAllFromString(ImGui.GetClipboardText())
                ? "Imported profiles from the clipboard."
                : "The clipboard did not contain a profile list.";
        }

        DrawFeedback();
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

    private void DrawFeedback()
    {
        if (profileFeedback.Length == 0)
            return;

        ImGuiHelpers.ScaledDummy(4f);
        ImGui.TextColored(ThemeColours.AccentTextMuted(Secondary), profileFeedback);
    }
}
