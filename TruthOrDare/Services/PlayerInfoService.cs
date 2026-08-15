using System;
using Dalamud.Plugin.Services;
using TruthOrDare.Config;
using TruthOrDare.Utility;

namespace TruthOrDare.Services;

/// <summary>Resolves the local character, so the plugin can tell the host apart from everyone else.</summary>

public sealed class PlayerInfoService
{
    private readonly IObjectTable objectTable;
    private readonly Configuration config;

    public PlayerInfoService(IObjectTable objectTable, Configuration config)
    {
        this.objectTable = objectTable;
        this.config = config;
    }

    public string LocalPlayerName
    {
        get
        {
            var name = objectTable.LocalPlayer?.Name.TextValue;
            return string.IsNullOrWhiteSpace(name) ? config.LocalPlayerName : name;
        }
    }

    public void RememberLocalPlayer()
    {
        var name = objectTable.LocalPlayer?.Name.TextValue;
        if (string.IsNullOrWhiteSpace(name) || name == config.LocalPlayerName)
            return;

        config.LocalPlayerName = name;
        config.Save();
    }

    public bool IsLocalPlayer(string senderName)
    {
        var local = LocalPlayerName;
        return local.Length > 0 &&
               PlayerNameNormaliser.Normalise(senderName).Equals(local, StringComparison.OrdinalIgnoreCase);
    }
}
