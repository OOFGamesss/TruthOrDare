using System;
using Dalamud.Game.ClientState.Objects.SubKinds;
using Dalamud.Plugin.Services;
using TruthOrDare.Config;
using TruthOrDare.Models;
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

    public IPlayerCharacter? FindNearby(PlayerIdentity player)
    {
        foreach (var gameObject in objectTable)
        {
            if (gameObject is not IPlayerCharacter character)
                continue;

            if (IdentityOf(character).IsSamePlayer(player))
                return character;
        }

        return null;
    }

    public PlayerIdentity WithKnownWorld(PlayerIdentity player)
    {
        if (player.World.Length > 0)
            return player;

        var character = FindNearby(player);
        return character == null ? player : IdentityOf(character);
    }

    public static PlayerIdentity IdentityOf(IPlayerCharacter character) =>
        new(character.Name.TextValue, WorldNames.NameOf(character.HomeWorld));
}
