using System;
using System.Collections.Generic;
using System.IO;
using Kitchen;
using KitchenLib;
using KitchenMods;
using Newtonsoft.Json;
using Unity.Collections;
using Unity.Entities;
using UnityEngine;

namespace CannizzoChaosBridge;

public sealed class ChaosBridgeSystem : GameSystemBase, IModSystem
{
    private EntityQuery players;
    private EntityQuery patience;
    private readonly Dictionary<int, float> originalPlayerSpeeds = new();
    private string activeMovementEffect;
    private float movementMultiplier = 1f;
    private float movementEndTime;
    private string lastScene;

    protected override void Initialise()
    {
        base.Initialise();
        players = GetEntityQuery(typeof(CPlayer));
        patience = GetEntityQuery(typeof(CPatience));
        BridgeRuntime.SetSystemReady(true);
        Debug.Log($"[{Main.ModName}] Main-thread effect system ready.");
    }

    protected override void OnUpdate()
    {
        string scene = GameInfo.CurrentScene.ToString();
        if (!string.Equals(scene, lastScene, StringComparison.Ordinal))
        {
            if (GameInfo.CurrentScene != SceneType.Kitchen)
                StopMovementEffect();
            lastScene = scene;
        }

        UpdateMovementEffect();
        int processed = 0;
        while (processed++ < 16 && BridgeRuntime.TryDequeue(out BridgeCommand command))
            Process(command);

        int? money = HasSingleton<SMoney>() ? GetSingleton<SMoney>().Amount : null;
        float remaining = string.IsNullOrEmpty(activeMovementEffect) ? 0f : Mathf.Max(0f, movementEndTime - UnityEngine.Time.time);
        BridgeRuntime.SetSnapshot(new BridgeSnapshot
        {
            Status = "ok",
            GameState = GameInfo.CurrentScene == SceneType.Kitchen ? (GameInfo.IsPreparationTime ? "preparation" : "day") : scene.ToLowerInvariant(),
            AcceptingEffects = GameInfo.CurrentScene == SceneType.Kitchen,
            PreparationTime = GameInfo.IsPreparationTime,
            PlayerCount = players.CalculateEntityCount(),
            Money = money,
            ActiveTimedEffect = activeMovementEffect,
            RemainingDuration = remaining,
            PendingRequests = BridgeRuntime.PendingCount
        });
    }

    private void Process(BridgeCommand command)
    {
        EffectResult result;
        try
        {
            result = command.Type switch
            {
                BridgeCommandType.StopAll => StopAll(command),
                BridgeCommandType.Stop => Stop(command),
                _ => Start(command)
            };
        }
        catch (Exception ex)
        {
            Debug.LogError($"[{Main.ModName}] Effect '{command.EffectId}' failed: {ex}");
            result = EffectResult.Create(command, "failed", "The effect caused an internal PlateUp error.", CurrentGameState());
        }

        command.Completion.TrySetResult(result);
        WritePilotLog(command, result);
        Debug.Log($"[{Main.ModName}] {result.Status.ToUpperInvariant()} effect={command.EffectId ?? "all"} viewer={command.Viewer} message={result.Message}");
    }

    private EffectResult Start(BridgeCommand command)
    {
        EffectDefinition definition = BridgeRuntime.FindEffect(command.EffectId);
        if (definition == null)
            return EffectResult.Create(command, "failed", "Unknown effect ID.", CurrentGameState());

        if (GameInfo.CurrentScene != SceneType.Kitchen)
            return EffectResult.Create(command, "retry", "No restaurant run is currently active.", CurrentGameState());

        return command.EffectId switch
        {
            "add_money" => ChangeMoney(command, 10 * command.Quantity),
            "remove_money" => ChangeMoney(command, -10 * command.Quantity),
            "speed_up_players" => StartMovement(command, 1.5f),
            "slow_players" => StartMovement(command, 0.55f),
            "restore_patience" => ChangePatience(command, 10f * command.Quantity),
            "drain_patience" => ChangePatience(command, -5f * command.Quantity),
            _ => EffectResult.Create(command, "failed", "The effect is listed but has no executor.", CurrentGameState())
        };
    }

    private EffectResult Stop(BridgeCommand command)
    {
        if (!string.IsNullOrEmpty(activeMovementEffect) &&
            string.Equals(activeMovementEffect, command.EffectId, StringComparison.OrdinalIgnoreCase))
        {
            StopMovementEffect();
            return EffectResult.Create(command, "success", "Timed effect stopped.", CurrentGameState());
        }

        return EffectResult.Create(command, "failed", "That effect is not currently active.", CurrentGameState());
    }

    private EffectResult StopAll(BridgeCommand command)
    {
        StopMovementEffect();
        return EffectResult.Create(command, "success", "All active timed effects were stopped.", CurrentGameState());
    }

    private EffectResult ChangeMoney(BridgeCommand command, int delta)
    {
        if (!HasSingleton<SMoney>())
            return EffectResult.Create(command, "retry", "Money is not available in the current game state.", CurrentGameState());

        SMoney money = GetSingleton<SMoney>();
        int oldAmount = money.Amount;
        long requested = (long)oldAmount + delta;
        money.Amount = (int)Math.Max(0L, Math.Min(int.MaxValue, requested));
        SetSingleton(money);
        int actualChange = money.Amount - oldAmount;
        return EffectResult.Create(command, "success", $"Money changed by {actualChange}; new balance is {money.Amount}.", CurrentGameState());
    }

    private EffectResult ChangePatience(BridgeCommand command, float delta)
    {
        if (GameInfo.IsPreparationTime)
            return EffectResult.Create(command, "retry", "Customer patience is unavailable during preparation.", CurrentGameState());

        int changed = 0;
        using NativeArray<Entity> entities = patience.ToEntityArray(Allocator.Temp);
        foreach (Entity entity in entities)
        {
            CPatience value = EntityManager.GetComponentData<CPatience>(entity);
            if (!value.Active)
                continue;
            value.RemainingTime = Mathf.Max(1f, value.RemainingTime + delta);
            EntityManager.SetComponentData(entity, value);
            changed++;
        }

        if (changed == 0)
            return EffectResult.Create(command, "retry", "No active customer patience timers were found.", CurrentGameState());

        return EffectResult.Create(command, "success", $"Changed {changed} active patience timer(s) by {delta:0.#} seconds.", CurrentGameState());
    }

    private EffectResult StartMovement(BridgeCommand command, float multiplier)
    {
        if (!string.IsNullOrEmpty(activeMovementEffect))
            return EffectResult.Create(command, "retry", $"{activeMovementEffect} is already active.", CurrentGameState());
        if (players.IsEmptyIgnoreFilter)
            return EffectResult.Create(command, "retry", "No active players were found.", CurrentGameState());

        activeMovementEffect = command.EffectId;
        movementMultiplier = multiplier;
        movementEndTime = UnityEngine.Time.time + Mathf.Clamp(command.Duration > 0 ? command.Duration : 15, 1, 180);
        originalPlayerSpeeds.Clear();
        ApplyMovementMultiplier();
        return EffectResult.Create(command, "success", $"Player speed modifier started for {command.Duration} seconds.", CurrentGameState());
    }

    private void UpdateMovementEffect()
    {
        if (string.IsNullOrEmpty(activeMovementEffect))
            return;
        if (UnityEngine.Time.time >= movementEndTime)
        {
            StopMovementEffect();
            return;
        }
        ApplyMovementMultiplier();
    }

    private void ApplyMovementMultiplier()
    {
        using NativeArray<Entity> entities = players.ToEntityArray(Allocator.Temp);
        foreach (Entity entity in entities)
        {
            CPlayer player = EntityManager.GetComponentData<CPlayer>(entity);
            if (!originalPlayerSpeeds.TryGetValue(player.ID, out float baseSpeed))
            {
                baseSpeed = player.Speed;
                originalPlayerSpeeds[player.ID] = baseSpeed;
            }
            player.Speed = baseSpeed * movementMultiplier;
            EntityManager.SetComponentData(entity, player);
        }
    }

    private void StopMovementEffect()
    {
        if (string.IsNullOrEmpty(activeMovementEffect))
            return;

        using NativeArray<Entity> entities = players.ToEntityArray(Allocator.Temp);
        foreach (Entity entity in entities)
        {
            CPlayer player = EntityManager.GetComponentData<CPlayer>(entity);
            if (originalPlayerSpeeds.TryGetValue(player.ID, out float baseSpeed))
            {
                player.Speed = baseSpeed;
                EntityManager.SetComponentData(entity, player);
            }
        }

        Debug.Log($"[{Main.ModName}] Timed movement effect '{activeMovementEffect}' ended.");
        activeMovementEffect = null;
        movementMultiplier = 1f;
        movementEndTime = 0f;
        originalPlayerSpeeds.Clear();
    }

    private static string CurrentGameState()
    {
        if (GameInfo.CurrentScene != SceneType.Kitchen)
            return GameInfo.CurrentScene.ToString().ToLowerInvariant();
        return GameInfo.IsPreparationTime ? "preparation" : "day";
    }

    private static void WritePilotLog(BridgeCommand command, EffectResult result)
    {
        try
        {
            string folder = Path.Combine(Application.persistentDataPath, "CannizzoChaosBridge");
            Directory.CreateDirectory(folder);
            string line = JsonConvert.SerializeObject(new
            {
                timestampUtc = DateTime.UtcNow.ToString("O"),
                requestId = command.RequestId,
                command = command.Type.ToString(),
                effect = command.EffectId,
                viewer = command.Viewer,
                duration = command.Duration,
                quantity = command.Quantity,
                result.Status,
                result.Message,
                result.GameState
            }, BridgeRuntime.JsonSettings);
            File.AppendAllText(Path.Combine(folder, "pilot-events.jsonl"), line + Environment.NewLine);
        }
        catch (Exception ex)
        {
            Debug.LogWarning($"[{Main.ModName}] Could not write pilot log: {ex.Message}");
        }
    }
}
