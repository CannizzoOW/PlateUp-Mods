using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using UnityEngine;
using Debug = UnityEngine.Debug;

namespace CannizzoChaosBridge;

internal static class JavaScriptHost
{
    internal const int HttpPort = 43384;

    private static Process process;

    internal static void Start()
    {
        if (process != null && !process.HasExited)
            return;

        string script = FindScript();
        if (!File.Exists(script))
        {
            Debug.LogError($"[{Main.ModName}] JavaScript bridge is missing: {script}");
            return;
        }

        try
        {
            var startInfo = new ProcessStartInfo
            {
                FileName = "node",
                Arguments = $"\"{script}\"",
                WorkingDirectory = Path.GetDirectoryName(script),
                UseShellExecute = false,
                CreateNoWindow = true,
                RedirectStandardOutput = true,
                RedirectStandardError = true
            };
            startInfo.EnvironmentVariables["CANNIZZO_CHAOS_PARENT_PID"] = Process.GetCurrentProcess().Id.ToString();
            startInfo.EnvironmentVariables["CANNIZZO_CHAOS_HTTP_PORT"] = HttpPort.ToString();
            startInfo.EnvironmentVariables["CANNIZZO_CHAOS_ADAPTER_PORT"] = GameAdapterServer.Port.ToString();

            process = new Process { StartInfo = startInfo, EnableRaisingEvents = true };
            process.OutputDataReceived += (_, args) => Relay("JS", args.Data, false);
            process.ErrorDataReceived += (_, args) => Relay("JS", args.Data, true);
            process.Exited += (_, __) => Debug.Log($"[{Main.ModName}] JavaScript bridge exited.");
            process.Start();
            process.BeginOutputReadLine();
            process.BeginErrorReadLine();
            Debug.Log($"[{Main.ModName}] Started JavaScript bridge from {script}.");
        }
        catch (Exception ex)
        {
            process = null;
            Debug.LogError($"[{Main.ModName}] Could not start Node.js. Install Node.js or use the future bundled bridge executable. {ex}");
        }
    }

    private static string FindScript()
    {
        string gameDirectory = Directory.GetParent(Application.dataPath)?.FullName;
        string modsDirectory = string.IsNullOrWhiteSpace(gameDirectory)
            ? null
            : Path.Combine(gameDirectory, "Mods");
        if (string.IsNullOrWhiteSpace(modsDirectory) || !Directory.Exists(modsDirectory))
            return string.Empty;

        string preferred = Path.Combine(modsDirectory, "CannizzoChaosBridge", "bridge", "server.js");
        if (File.Exists(preferred))
            return preferred;

        return Directory.EnumerateDirectories(modsDirectory)
            .Select(folder => Path.Combine(folder, "bridge", "server.js"))
            .FirstOrDefault(File.Exists) ?? string.Empty;
    }

    internal static void Stop()
    {
        try
        {
            if (process != null && !process.HasExited)
                process.Kill();
        }
        catch { }
        finally
        {
            process?.Dispose();
            process = null;
        }
    }

    private static void Relay(string source, string message, bool error)
    {
        if (string.IsNullOrWhiteSpace(message))
            return;
        string line = $"[{Main.ModName}/{source}] {message}";
        if (error)
            Debug.LogError(line);
        else
            Debug.Log(line);
    }
}
