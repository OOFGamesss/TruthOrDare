using System;
using System.Collections.Generic;
using Dalamud.Plugin.Services;

namespace TruthOrDare.Actions;

/// <summary>Spaces outbound chat lines so the client does not silently drop them, one message leaves per interval, drained on the framework tick.</summary>

public sealed class MessageQueue : IDisposable
{
    private const double IntervalMilliseconds = 2000d;
    public const double IntervalSeconds = IntervalMilliseconds / 1000d;

    private readonly Queue<string> pending = new();
    private readonly ChatSender sender;
    private readonly IFramework framework;

    private DateTime lastSent = DateTime.MinValue;

    public event Action<string>? MessageSent;

    public MessageQueue(ChatSender sender, IFramework framework)
    {
        this.sender = sender;
        this.framework = framework;
        this.framework.Update += OnFrameworkUpdate;
    }

    public int Count => pending.Count;

    public bool Paused { get; set; }

    public IReadOnlyCollection<string> Pending => pending;

    public void Enqueue(string message)
    {
        if (!string.IsNullOrWhiteSpace(message))
            pending.Enqueue(message);
    }

    public void Restore(IEnumerable<string> messages)
    {
        pending.Clear();

        foreach (var message in messages)
            Enqueue(message);

        Paused = pending.Count > 0;
    }

    public void Clear()
    {
        pending.Clear();
        Paused = false;
    }

    public double EstimatedDrainSeconds => pending.Count * IntervalSeconds;

    private void OnFrameworkUpdate(IFramework _)
    {
        if (Paused || pending.Count == 0)
            return;

        if ((DateTime.Now - lastSent).TotalMilliseconds < IntervalMilliseconds)
            return;

        var message = pending.Dequeue();
        sender.Send(message);
        lastSent = DateTime.Now;
        MessageSent?.Invoke(message);
    }

    public void Dispose()
    {
        framework.Update -= OnFrameworkUpdate;
        pending.Clear();
        MessageSent = null;
    }
}
