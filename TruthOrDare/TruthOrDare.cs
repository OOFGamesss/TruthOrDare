using Dalamud.Game.Command;
using Dalamud.Interface.Windowing;
using Dalamud.IoC;
using Dalamud.Plugin;
using Dalamud.Plugin.Services;
using ECommons;
using PluginUI;
using TruthOrDare.Actions;
using TruthOrDare.Config;
using TruthOrDare.Events;
using TruthOrDare.IPC;
using TruthOrDare.Services;
using TruthOrDare.State;
using TruthOrDare.UI;
using TruthOrDare.UI.Tabs;

namespace TruthOrDare;

/// <summary>Plugin entry point that builds the service graph, registers commands and windows, and takes it all back down again.</summary>

public sealed class TruthOrDare : IDalamudPlugin
{
    [PluginService] internal static IDalamudPluginInterface PluginInterface { get; private set; } = null!;
    [PluginService] internal static ICommandManager CommandManager { get; private set; } = null!;
    [PluginService] internal static IChatGui ChatGui { get; private set; } = null!;
    [PluginService] internal static IClientState ClientState { get; private set; } = null!;
    [PluginService] internal static IObjectTable ObjectTable { get; private set; } = null!;
    [PluginService] internal static ITargetManager TargetManager { get; private set; } = null!;
    [PluginService] internal static IFramework Framework { get; private set; } = null!;
    [PluginService] internal static IPluginLog Log { get; private set; } = null!;
    [PluginService] internal static ITextureProvider TextureProvider { get; private set; } = null!;

    private const string MainCommand = "/tod";
    private const string StartCommand = "/todstart";
    private const string StopCommand = "/todstop";
    private const string StatusCommand = "/todstatus";

    private readonly WindowSystem windowSystem = new("TruthOrDare");

    private readonly Configuration configuration;
    private readonly MessageQueue messageQueue;
    private readonly RoundPersistence roundPersistence;
    private readonly RoundService roundService;
    private readonly ChatListener chatListener;
    private readonly MainWindow mainWindow;
    private readonly GambaWhereRules gambaWhereRules;
    private readonly GambaWhereWindowOpened gambaWhereWindowOpened;

    public TruthOrDare()
    {
        ECommonsMain.Init(PluginInterface, this);

        configuration = PluginInterface.GetPluginConfig() as Configuration ?? new Configuration();
        configuration.Initialize(PluginInterface);

        UiKit.Initialise(PluginInterface.UiBuilder, configuration.ThemeOverrides);

        var state = new RoundState();
        var profileStore = new ProfileStore(configuration);
        var chatSender = new ChatSender(ChatGui, Log);
        messageQueue = new MessageQueue(chatSender, Framework);
        var imageService = new ImageService(PluginInterface, TextureProvider);

        var announcements = new AnnouncementService(configuration, messageQueue);
        var resolver = new WinnerResolver(configuration);
        var prompts = new PromptService(configuration);
        var playerInfo = new PlayerInfoService(ObjectTable, configuration);
        var targeter = new PlayerTargeter(TargetManager, playerInfo, ChatGui);

        roundPersistence = new RoundPersistence(
            configuration, state, prompts, messageQueue, Framework, Log);

        roundService = new RoundService(
            configuration, state, resolver, announcements, prompts, playerInfo,
            roundPersistence, messageQueue, Framework, ChatGui, Log);

        roundPersistence.RestoreSavedRound();

        chatListener = new ChatListener(ChatGui, configuration, roundService, Log);

        mainWindow = new MainWindow(
            new RoundTab(configuration, roundService, announcements, targeter),
            new PromptsTab(configuration, prompts),
            new SettingsTab(configuration, profileStore),
            new SupportTab(imageService, configuration),
            new GuideTab(configuration),
            roundService,
            imageService);

        mainWindow.Opened += chatListener.Enable;
        mainWindow.Closed += chatListener.Disable;

        gambaWhereRules = new GambaWhereRules(PluginInterface, Framework, Log, configuration, mainWindow);
        gambaWhereWindowOpened = new GambaWhereWindowOpened(PluginInterface, Log, mainWindow);

        windowSystem.AddWindow(mainWindow);

        RegisterCommands();

        PluginInterface.UiBuilder.Draw += windowSystem.Draw;
        PluginInterface.UiBuilder.OpenMainUi += ToggleMainUi;
        PluginInterface.UiBuilder.OpenConfigUi += OpenConfigUi;
    }

    private void RegisterCommands()
    {
        CommandManager.AddHandler(MainCommand, new CommandInfo(OnMainCommand)
        {
            HelpMessage = "Opens the Truth or Dare window. Use /tod config for the settings.",
        });

        CommandManager.AddHandler(StartCommand, new CommandInfo(OnStartCommand)
        {
            HelpMessage = "Starts a Truth or Dare round.",
        });

        CommandManager.AddHandler(StopCommand, new CommandInfo(OnStopCommand)
        {
            HelpMessage = "Cancels the Truth or Dare round in progress.",
        });

        CommandManager.AddHandler(StatusCommand, new CommandInfo(OnStatusCommand)
        {
            HelpMessage = "Prints the current Truth or Dare round state.",
        });
    }

    private void OnMainCommand(string command, string args)
    {
        if (args.Trim().Equals("config", System.StringComparison.OrdinalIgnoreCase))
            mainWindow.OpenSettings();
        else
            mainWindow.Toggle();
    }

    private void OnStartCommand(string command, string args) => roundService.Start();
    private void OnStopCommand(string command, string args) => roundService.Stop();
    private void OnStatusCommand(string command, string args) => roundService.PrintStatus();

    private void ToggleMainUi() => mainWindow.Toggle();
    private void OpenConfigUi() => mainWindow.OpenSettings();

    public void Dispose()
    {
        PluginInterface.UiBuilder.Draw -= windowSystem.Draw;
        PluginInterface.UiBuilder.OpenMainUi -= ToggleMainUi;
        PluginInterface.UiBuilder.OpenConfigUi -= OpenConfigUi;

        CommandManager.RemoveHandler(MainCommand);
        CommandManager.RemoveHandler(StartCommand);
        CommandManager.RemoveHandler(StopCommand);
        CommandManager.RemoveHandler(StatusCommand);

        mainWindow.Opened -= chatListener.Enable;
        mainWindow.Closed -= chatListener.Disable;

        gambaWhereWindowOpened.Dispose();
        gambaWhereRules.Dispose();

        chatListener.Dispose();
        roundService.Dispose();

        roundPersistence.Dispose();

        messageQueue.Dispose();

        windowSystem.RemoveAllWindows();
        mainWindow.Dispose();

        UiKit.Dispose();
        ECommonsMain.Dispose();
    }
}
