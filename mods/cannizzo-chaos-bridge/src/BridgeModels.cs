using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;

namespace CannizzoChaosBridge;

internal sealed class EffectDefinition
{
    public string Id { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public string Category { get; set; }
    public int DefaultDuration { get; set; }
    public bool SupportsQuantity { get; set; }
}

internal sealed class TriggerPayload
{
    [JsonProperty("requestId")]
    public string RequestId { get; set; }

    [JsonProperty("viewer")]
    public string Viewer { get; set; }

    [JsonProperty("duration")]
    public int Duration { get; set; }

    [JsonProperty("quantity")]
    public int Quantity { get; set; } = 1;
}

internal enum BridgeCommandType
{
    Start,
    Stop,
    StopAll
}

internal sealed class BridgeCommand
{
    public BridgeCommandType Type { get; set; }
    public string EffectId { get; set; }
    public string RequestId { get; set; }
    public string Viewer { get; set; }
    public int Duration { get; set; }
    public int Quantity { get; set; }
    public TaskCompletionSource<EffectResult> Completion { get; } =
        new(TaskCreationOptions.RunContinuationsAsynchronously);
}

internal sealed class EffectResult
{
    public string Status { get; set; }
    public string RequestId { get; set; }
    public string Effect { get; set; }
    public string Viewer { get; set; }
    public string Message { get; set; }
    public int Duration { get; set; }
    public int Quantity { get; set; }
    public string GameState { get; set; }

    internal static EffectResult Create(BridgeCommand command, string status, string message, string gameState) => new()
    {
        Status = status,
        RequestId = command.RequestId,
        Effect = command.EffectId,
        Viewer = command.Viewer,
        Message = message,
        Duration = command.Duration,
        Quantity = command.Quantity,
        GameState = gameState
    };
}

internal sealed class BridgeSnapshot
{
    public string Status { get; set; }
    public string GameState { get; set; }
    public bool AcceptingEffects { get; set; }
    public bool PreparationTime { get; set; }
    public int PlayerCount { get; set; }
    public int? Money { get; set; }
    public string ActiveTimedEffect { get; set; }
    public float RemainingDuration { get; set; }
    public int PendingRequests { get; set; }
}

internal static class BridgeRuntime
{
    internal static readonly EffectDefinition[] Effects =
    {
        new() { Id = "add_money", Name = "Add Money", Description = "Adds 10 coins per quantity.", Category = "Money", SupportsQuantity = true },
        new() { Id = "remove_money", Name = "Remove Money", Description = "Removes 10 coins per quantity without going below zero.", Category = "Money", SupportsQuantity = true },
        new() { Id = "speed_up_players", Name = "Speed Up Players", Description = "Increases all player movement speed temporarily.", Category = "Players", DefaultDuration = 15 },
        new() { Id = "slow_players", Name = "Slow Players", Description = "Reduces all player movement speed temporarily.", Category = "Players", DefaultDuration = 15 },
        new() { Id = "restore_patience", Name = "Restore Patience", Description = "Restores 10 seconds of active customer patience per quantity.", Category = "Customers", SupportsQuantity = true },
        new() { Id = "drain_patience", Name = "Drain Patience", Description = "Removes 5 seconds of active customer patience per quantity.", Category = "Customers", SupportsQuantity = true }
    };

    internal static readonly JsonSerializerSettings JsonSettings = new()
    {
        ContractResolver = new CamelCasePropertyNamesContractResolver(),
        NullValueHandling = NullValueHandling.Ignore
    };

    private static readonly ConcurrentQueue<BridgeCommand> Commands = new();
    private static int pendingCount;
    private static volatile bool systemReady;
    private static BridgeSnapshot snapshot = new()
    {
        Status = "starting",
        GameState = "unknown",
        AcceptingEffects = false
    };

    internal static int PendingCount => Volatile.Read(ref pendingCount);
    internal static bool SystemReady => systemReady;
    internal static BridgeSnapshot Snapshot => snapshot;

    internal static bool TryEnqueue(BridgeCommand command)
    {
        if (!systemReady)
            return false;

        if (Interlocked.Increment(ref pendingCount) > 64)
        {
            Interlocked.Decrement(ref pendingCount);
            return false;
        }

        Commands.Enqueue(command);
        return true;
    }

    internal static bool TryDequeue(out BridgeCommand command)
    {
        if (!Commands.TryDequeue(out command))
            return false;

        Interlocked.Decrement(ref pendingCount);
        return true;
    }

    internal static void SetSystemReady(bool ready) => systemReady = ready;
    internal static void SetSnapshot(BridgeSnapshot value) => snapshot = value;

    internal static EffectDefinition FindEffect(string id)
    {
        foreach (EffectDefinition effect in Effects)
            if (string.Equals(effect.Id, id, StringComparison.OrdinalIgnoreCase))
                return effect;
        return null;
    }
}
