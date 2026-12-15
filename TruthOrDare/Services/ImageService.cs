using System.IO;
using Dalamud.Interface.Textures;
using Dalamud.Plugin;
using Dalamud.Plugin.Services;

namespace TruthOrDare.Services;

/// <summary>Loads images shipped alongside the plugin.</summary>

public sealed class ImageService
{
    private readonly ITextureProvider textureProvider;
    private readonly string bundledDirectory;

    public ImageService(IDalamudPluginInterface pluginInterface, ITextureProvider textureProvider)
    {
        this.textureProvider = textureProvider;

        var assemblyDirectory =
            pluginInterface.AssemblyLocation.DirectoryName ?? pluginInterface.AssemblyLocation.FullName;

        bundledDirectory = Path.Combine(assemblyDirectory, "Images");
    }

    public ISharedImmediateTexture GetBundled(string fileName)
    {
        var path = Path.Combine(bundledDirectory, fileName);
        return textureProvider.GetFromFile(path);
    }
}
