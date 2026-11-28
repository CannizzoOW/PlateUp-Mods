using System;
using System.Collections.Generic;
using System.Reflection;
using System.Reflection.Emit;
using HarmonyLib;
using Kitchen;
using KitchenLib;
using KitchenMods;
using UnityEngine;

namespace KitchenCannizzoRestartDay;

public sealed class Main : BaseMod
{
    public const string ModId = "cannizzo.restart.day";

    public Main() : base(
        ModId,
        "Restart Day - Soft Opening",
        "Cannizzo",
        "1.3.0",
        ">=1.5.0",
        Assembly.GetExecutingAssembly())
    {
    }

    protected override void OnPostActivate(Mod mod)
    {
        Debug.Log("[Restart Day - Soft Opening] Loaded. Hosts can restart an active day from the pause menu.");
    }
}

public sealed class RestartDayController : GameSystemBase, IModSystem
{
    private static RestartDayController instance;

    protected override void Initialise()
    {
        base.Initialise();
        instance = this;
    }

    protected override void OnUpdate()
    {
    }

    internal static bool TryRestart()
    {
        if (instance == null)
        {
            Debug.LogWarning("[Restart Day - Soft Opening] Restart was requested before the controller was available.");
            return false;
        }

        instance.World.Add(new CRestartDayEvent());
        Debug.Log("[Restart Day - Soft Opening] Clean restart event requested for the current day.");
        return true;
    }
}

[HarmonyPatch(typeof(MainMenu), "Setup")]
internal static class AddRestartButtonPatch
{
    private static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
    {
        MethodInfo addRestart = AccessTools.Method(typeof(AddRestartButtonPatch), nameof(AddRestartButton));
        foreach (CodeInstruction instruction in instructions)
        {
            if (instruction.opcode == OpCodes.Ldstr && instruction.operand as string == "MENU_CONTINUE")
            {
                var loadMenu = new CodeInstruction(OpCodes.Ldarg_0);
                loadMenu.labels.AddRange(instruction.labels);
                loadMenu.blocks.AddRange(instruction.blocks);
                instruction.labels.Clear();
                instruction.blocks.Clear();
                yield return loadMenu;
                yield return new CodeInstruction(OpCodes.Call, addRestart);
            }
            yield return instruction;
        }
    }

    private static void AddRestartButton(MainMenu menu)
    {
        if (GameInfo.CurrentScene != SceneType.Kitchen || GameInfo.IsPreparationTime ||
            (int)Session.NetworkedPlayState == 3)
            return;

        MethodInfo addButton = menu.GetType().GetMethod(
            "AddButton",
            BindingFlags.Instance | BindingFlags.NonPublic,
            null,
            new[] { typeof(string), typeof(Action<int>), typeof(int), typeof(float), typeof(float) },
            null);
        if (addButton == null)
        {
            Debug.LogError("[Restart Day - Soft Opening] Could not add Restart Day before Continue.");
            return;
        }

        addButton.Invoke(menu, new object[]
        {
            "Restart Day",
            new Action<int>(_ => RestartDayController.TryRestart()),
            0,
            1f,
            0.2f
        });
    }
}
