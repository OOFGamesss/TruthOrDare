using System;
using System.IO;
using Dalamud.Interface.Textures.TextureWraps;
using Dalamud.Plugin;
using ECommons.ImGuiMethods;

namespace TruthOrDare.Services;

/// <summary>Loads images shipped alongside the plugin.</summary>

public sealed class ImageService : IDisposable
{
    private readonly string bundledDirectory;

    public ImageService(IDalamudPluginInterface pluginInterface)
    {
        var assemblyDirectory =
            pluginInterface.AssemblyLocation.DirectoryName ?? pluginInterface.AssemblyLocation.FullName;

        bundledDirectory = Path.Combine(assemblyDirectory, "Images");
    }

    public IDalamudTextureWrap? GetBundled(string fileName)
    {
        if (string.IsNullOrWhiteSpace(fileName))
            return null;

        var path = Path.Combine(bundledDirectory, fileName.Trim());
        return ThreadLoadImageHandler.TryGetTextureWrap(path, out var texture) ? texture : null;
    }

    public void Dispose() => ThreadLoadImageHandler.ClearAll();
}
