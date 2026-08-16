using System;
using Dalamud.Plugin;
using Dalamud.Plugin.Ipc;
using Dalamud.Plugin.Services;
using TruthOrDare.UI;

namespace TruthOrDare.IPC;

/// <summary>Notifies GambaWhere when the Truth or Dare window opens, so it can offer to start a session.</summary>

public sealed class GambaWhereWindowOpened : IDisposable
{
    private const string PluginName = "Truth or Dare";
    private const string Category = "Mini Games";
    private const string Gate = "GambaWhere.WindowOpened";

    private readonly ICallGateSubscriber<string, string, bool> windowOpened;
    private readonly IPluginLog log;
    private readonly MainWindow mainWindow;

    public GambaWhereWindowOpened(
        IDalamudPluginInterface pluginInterface,
        IPluginLog log,
        MainWindow mainWindow)
    {
        this.log = log;
        this.mainWindow = mainWindow;
        windowOpened = pluginInterface.GetIpcSubscriber<string, string, bool>(Gate);

        this.mainWindow.Opened += OnWindowOpened;
    }

    private void OnWindowOpened()
    {
        try
        {
            windowOpened.InvokeFunc(PluginName, Category);
        }
        catch (Exception ex)
        {
            log.Debug($"GambaWhere WindowOpened IPC unavailable: {ex.Message}");
        }
    }

    public void Dispose()
    {
        mainWindow.Opened -= OnWindowOpened;
    }
}
