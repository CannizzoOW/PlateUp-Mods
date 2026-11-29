using System;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Newtonsoft.Json;
using UnityEngine;

namespace CannizzoChaosBridge;

internal sealed class AdapterRequest
{
    [JsonProperty("type")]
    public string Type { get; set; }

    [JsonProperty("effect")]
    public string Effect { get; set; }

    [JsonProperty("requestId")]
    public string RequestId { get; set; }

    [JsonProperty("viewer")]
    public string Viewer { get; set; }

    [JsonProperty("duration")]
    public int Duration { get; set; }

    [JsonProperty("quantity")]
    public int Quantity { get; set; } = 1;
}

internal static class GameAdapterServer
{
    internal const int Port = 43385;

    private static readonly object Sync = new();
    private static TcpListener listener;
    private static CancellationTokenSource cancellation;
    private static Task acceptLoop;

    internal static void Start()
    {
        lock (Sync)
        {
            if (listener != null)
                return;

            try
            {
                cancellation = new CancellationTokenSource();
                listener = new TcpListener(IPAddress.Loopback, Port);
                listener.Start();
                acceptLoop = Task.Run(() => AcceptLoop(cancellation.Token));
                Debug.Log($"[{Main.ModName}] Game adapter listening on 127.0.0.1:{Port}.");
            }
            catch (Exception ex)
            {
                listener = null;
                Debug.LogError($"[{Main.ModName}] Could not start the local game adapter: {ex}");
            }
        }
    }

    internal static void Stop()
    {
        lock (Sync)
        {
            try { cancellation?.Cancel(); } catch { }
            try { listener?.Stop(); } catch { }
            listener = null;
            cancellation?.Dispose();
            cancellation = null;
            acceptLoop = null;
        }
    }

    private static async Task AcceptLoop(CancellationToken token)
    {
        while (!token.IsCancellationRequested)
        {
            try
            {
                TcpClient client = await listener.AcceptTcpClientAsync().ConfigureAwait(false);
                _ = Task.Run(() => HandleClient(client), token);
            }
            catch (ObjectDisposedException) when (token.IsCancellationRequested)
            {
                return;
            }
            catch (SocketException) when (token.IsCancellationRequested)
            {
                return;
            }
            catch (Exception ex)
            {
                Debug.LogError($"[{Main.ModName}] Game adapter accept error: {ex.Message}");
                await Task.Delay(250).ConfigureAwait(false);
            }
        }
    }

    private static async Task HandleClient(TcpClient client)
    {
        using (client)
        using (NetworkStream stream = client.GetStream())
        using (var reader = new StreamReader(stream, Encoding.UTF8, false, 4096, true))
        using (var writer = new StreamWriter(stream, new UTF8Encoding(false), 4096, true) { AutoFlush = true })
        {
            try
            {
                string line = await reader.ReadLineAsync().ConfigureAwait(false);
                AdapterRequest request = JsonConvert.DeserializeObject<AdapterRequest>(line ?? string.Empty);
                object response = await Dispatch(request).ConfigureAwait(false);
                await writer.WriteLineAsync(JsonConvert.SerializeObject(response, BridgeRuntime.JsonSettings)).ConfigureAwait(false);
            }
            catch (Exception ex)
            {
                var response = new
                {
                    status = "failed",
                    message = "The PlateUp adapter rejected the request.",
                    error = ex.Message
                };
                try
                {
                    await writer.WriteLineAsync(JsonConvert.SerializeObject(response, BridgeRuntime.JsonSettings)).ConfigureAwait(false);
                }
                catch { }
                Debug.LogError($"[{Main.ModName}] Game adapter request error: {ex}");
            }
        }
    }

    private static async Task<object> Dispatch(AdapterRequest request)
    {
        if (request == null)
            return new { status = "failed", message = "Request body was not valid JSON." };

        if (string.Equals(request.Type, "state", StringComparison.OrdinalIgnoreCase))
            return BridgeRuntime.Snapshot;

        BridgeCommandType type;
        if (string.Equals(request.Type, "stop-all", StringComparison.OrdinalIgnoreCase))
            type = BridgeCommandType.StopAll;
        else if (string.Equals(request.Type, "stop", StringComparison.OrdinalIgnoreCase))
            type = BridgeCommandType.Stop;
        else if (string.Equals(request.Type, "trigger", StringComparison.OrdinalIgnoreCase))
            type = BridgeCommandType.Start;
        else
            return new { status = "failed", message = "Unknown adapter command type." };

        var command = new BridgeCommand
        {
            Type = type,
            EffectId = request.Effect,
            RequestId = string.IsNullOrWhiteSpace(request.RequestId) ? Guid.NewGuid().ToString("N") : request.RequestId,
            Viewer = string.IsNullOrWhiteSpace(request.Viewer) ? "anonymous" : request.Viewer,
            Duration = Math.Max(0, Math.Min(180, request.Duration)),
            Quantity = Math.Max(1, Math.Min(100, request.Quantity))
        };

        if (!BridgeRuntime.TryEnqueue(command))
            return EffectResult.Create(command, "retry", "The PlateUp effect queue is not ready or is full.", BridgeRuntime.Snapshot.GameState);

        Task completed = await Task.WhenAny(command.Completion.Task, Task.Delay(4500)).ConfigureAwait(false);
        if (completed != command.Completion.Task)
            return EffectResult.Create(command, "retry", "PlateUp did not process the effect before the timeout.", BridgeRuntime.Snapshot.GameState);

        return await command.Completion.Task.ConfigureAwait(false);
    }
}
