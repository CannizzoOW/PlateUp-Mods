using System.Reflection;
using KitchenLib;
using KitchenMods;
using UnityEngine;

namespace CannizzoChaosBridge;

public sealed class Main : BaseMod
{
    internal const string ModId = "cannizzo.chaos.bridge";
    internal new const string ModName = "Cannizzo Chaos Bridge";
    internal new const string ModVersion = "0.2.0";

    public Main() : base(
        ModId,
        ModName,
        "Cannizzo",
        ModVersion,
        ">=1.5.0",
        Assembly.GetExecutingAssembly())
    {
    }

    protected override void OnPostActivate(Mod mod)
    {
        GameAdapterServer.Start();
        JavaScriptHost.Start();
        Application.quitting -= Shutdown;
        Application.quitting += Shutdown;
        Debug.Log($"[{ModName}] v{ModVersion} loaded. JavaScript API: http://127.0.0.1:{JavaScriptHost.HttpPort}/");
    }

    private static void Shutdown()
    {
        JavaScriptHost.Stop();
        GameAdapterServer.Stop();
    }
}
