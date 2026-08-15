using System;
using System.Numerics;
using System.Text;
using Dalamud.Bindings.ImGui;
using Dalamud.Interface.Utility;
using TruthOrDare.Services;

namespace TruthOrDare.UI.Components;

/// <summary>Draws a logo banner with a caption beneath it.</summary>

internal static class LogoBanner
{
    private const float DefaultSide = 160f;

    internal static void Draw(ImageService images, string fileName, string caption, float side = DefaultSide)
    {
        var size = new Vector2(side, side) * ImGuiHelpers.GlobalScale;
        CentreForWidth(size.X);

        var texture = images.GetBundled(fileName);
        if (texture != null)
            ImGui.Image(texture.Handle, size);
        else
            DrawPlaceholder(size);

        if (string.IsNullOrEmpty(caption))
            return;

        ImGuiHelpers.ScaledDummy(4f);
        CentreForWidth(ImGui.CalcTextSize(caption).X);
        ImGui.TextUnformatted(caption);
    }

    internal static void CentreForWidth(float width)
    {
        var available = ImGui.GetContentRegionAvail().X;
        ImGui.SetCursorPosX(ImGui.GetCursorPosX() + Math.Max(0f, (available - width) * 0.5f));
    }

    internal static void CentreWrapped(string text, float maxWidth)
    {
        var spaceWidth = ImGui.CalcTextSize(" ").X;
        var line = new StringBuilder();
        var lineWidth = 0f;

        foreach (var word in text.Split(' ', StringSplitOptions.RemoveEmptyEntries))
        {
            var wordWidth = ImGui.CalcTextSize(word).X;
            var withWord = line.Length == 0 ? wordWidth : lineWidth + spaceWidth + wordWidth;

            if (line.Length > 0 && withWord > maxWidth)
            {
                CentreLine(line.ToString(), lineWidth);
                line.Clear();
                withWord = wordWidth;
            }

            if (line.Length > 0)
                line.Append(' ');

            line.Append(word);
            lineWidth = withWord;
        }

        if (line.Length > 0)
            CentreLine(line.ToString(), lineWidth);
    }

    private static void CentreLine(string line, float width)
    {
        CentreForWidth(width);
        ImGui.TextUnformatted(line);
    }

    private static void DrawPlaceholder(Vector2 size)
    {
        var position = ImGui.GetCursorScreenPos();

        ImGui.GetWindowDrawList().AddRectFilled(
            position,
            position + size,
            ImGui.GetColorU32(new Vector4(0.18f, 0.18f, 0.18f, 1f)),
            4f * ImGuiHelpers.GlobalScale);

        ImGui.Dummy(size);
    }
}
