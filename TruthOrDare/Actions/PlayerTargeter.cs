using Dalamud.Game.ClientState.Objects.SubKinds;
using Dalamud.Plugin.Services;
using TruthOrDare.Models;
using TruthOrDare.Services;

namespace TruthOrDare.Actions;

public sealed class PlayerTargeter
{
    private readonly ITargetManager targetManager;
    private readonly PlayerInfoService playerInfo;
    private readonly IChatGui chatGui;

    public PlayerTargeter(ITargetManager targetManager, PlayerInfoService playerInfo, IChatGui chatGui)
    {
        this.targetManager = targetManager;
        this.playerInfo = playerInfo;
        this.chatGui = chatGui;
    }

    public PlayerIdentity? CurrentTarget()
    {
        if (targetManager.Target is not IPlayerCharacter character)
            return null;

        return PlayerInfoService.IdentityOf(character);
    }

    public void Target(PlayerIdentity player)
    {
        var character = playerInfo.FindNearby(player);
        if (character == null)
        {
            chatGui.PrintError($"[ToD] {player.Name} is not close enough to target.");
            return;
        }

        targetManager.Target = character;
    }
}
