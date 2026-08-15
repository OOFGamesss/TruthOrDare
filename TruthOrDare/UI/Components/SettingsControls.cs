using System;
using System.Collections.Generic;
using System.Numerics;
using Dalamud.Bindings.ImGui;
using Dalamud.Interface.Utility;
using Dalamud.Interface.Utility.Raii;
using TruthOrDare.Models;
using TruthOrDare.Utility;

namespace TruthOrDare.UI.Components;

/// <summary>Draws small labelled controls shared by the settings sections.</summary>

internal static class SettingsControls
{

    internal static void Heading(string text, Vector4 secondary)
    {
        ImGui.TextColored(ThemeColours.AccentText(secondary), text);
        ImGuiHelpers.ScaledDummy(2f);
    }

    internal static bool Toggle(string label, ref bool value, string? tooltip = null)
    {
        var changed = ImGui.Checkbox(label, ref value);
        Tooltip(tooltip);
        return changed;
    }

    internal static bool Switch(string label, ref bool value, Vector4 onColour, string? tooltip = null)
    {
        var changed = ToggleSwitch.Draw($"##switch_{label}", ref value, onColour);
        Tooltip(tooltip);

        ImGui.SameLine(0f, ImGui.GetStyle().ItemInnerSpacing.X);
        ImGui.AlignTextToFramePadding();
        ImGui.TextUnformatted(label);
        Tooltip(tooltip);

        return changed;
    }

    internal static bool IntField(string label, ref int value, int min, int max, string? tooltip = null, float width = 120f)
    {
        ImGui.SetNextItemWidth(width * ImGuiHelpers.GlobalScale);
        var changed = ImGui.InputInt(label, ref value);
        Tooltip(tooltip);

        if (changed)
            value = Math.Clamp(value, min, max);

        return changed;
    }

    private const float TextWidthFraction = 0.75f;

    internal static float TextWidth(float? available = null) =>
        (available ?? ImGui.GetContentRegionAvail().X) * TextWidthFraction;

    internal static bool TextField(string label, ref string value, int maxLength = 256, string? tooltip = null, float width = 0f)
    {
        ImGui.SetNextItemWidth(width > 0f ? width * ImGuiHelpers.GlobalScale : TextWidth());
        var changed = ImGui.InputText(label, ref value, maxLength);
        Tooltip(tooltip);
        return changed;
    }

    internal static bool EnumCombo<T>(string label, ref T value, Func<T, string> nameOf, string? tooltip = null, float width = 200f)
        where T : struct, Enum
    {
        var changed = false;

        ImGui.SetNextItemWidth(width * ImGuiHelpers.GlobalScale);
        using (var combo = ImRaii.Combo(label, nameOf(value)))
        {
            if (combo.Success)
            {
                foreach (var option in Enum.GetValues<T>())
                {
                    if (!ImGui.Selectable(nameOf(option), option.Equals(value)))
                        continue;

                    value = option;
                    changed = true;
                }
            }
        }

        Tooltip(tooltip);
        return changed;
    }

    internal static bool ChannelCombo(string label, ref ChatChannelType value, string? tooltip = null) =>
        EnumCombo(label, ref value, ChatChannelSettings.GetChannelLabel, tooltip, 220f);

    internal static bool ChannelChecklist(string id, List<ChatChannelType> selection, int columns = 3)
    {
        var changed = false;

        using var table = ImRaii.Table(id, columns, ImGuiTableFlags.None);
        if (!table.Success)
            return false;

        foreach (var channel in Enum.GetValues<ChatChannelType>())
        {
            ImGui.TableNextColumn();

            var ticked = selection.Contains(channel);
            if (!ImGui.Checkbox(ChatChannelSettings.GetChannelLabel(channel), ref ticked))
                continue;

            if (ticked)
                selection.Add(channel);
            else
                selection.Remove(channel);

            changed = true;
        }

        return changed;
    }

    private static void Tooltip(string? tooltip)
    {
        if (!string.IsNullOrEmpty(tooltip) && ImGui.IsItemHovered(ImGuiHoveredFlags.AllowWhenDisabled))
            ImGui.SetTooltip(tooltip);
    }
}
