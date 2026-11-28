using System;
using System.Collections.Generic;
using System.Reflection;
using System.Reflection.Emit;
using HarmonyLib;
using Kitchen;
using KitchenData;
using KitchenLib;
using KitchenMods;
using PreferenceSystem;
using UnityEngine;

namespace KitchenCannizzoRestartDay;

public sealed class Main : BaseMod
{
    public const string ModId = "cannizzo.restart.day";

    public Main() : base(
        ModId,
        "Restart Day - Soft Opening",
        "Cannizzo",
        "1.4.0",
        ">=1.5.0",
        Assembly.GetExecutingAssembly())
    {
        RestartDayPreferences.Initialise();
    }

    protected override void OnPostActivate(Mod mod)
    {
        Debug.Log("[Restart Day - Soft Opening] Loaded. Hosts can restart an active day from the pause menu; the optional game-over offer is controlled in Mod Preferences.");
    }
}

internal static class RestartDayPreferences
{
    private const string OfferOnGameOver = "OfferRestartOnGameOver";
    private static readonly bool[] ToggleValues = { false, true };
    private static readonly string[] ToggleNames = { "Disabled", "Enabled" };
    private static PreferenceSystemManager preferences;

    internal static void Initialise()
    {
        if (preferences != null)
            return;

        preferences = new PreferenceSystemManager(Main.ModId, "Restart Day - Soft Opening")
            .AddLabel("Game-over restart offer")
            .AddOption(OfferOnGameOver, false, ToggleValues, ToggleNames)
            .AddInfo("Enabled: after a failed run, asks whether to restart the current day. Works on every day and applies immediately.");

        preferences.RegisterMenu(PreferenceSystemManager.MenuType.MainMenu);
        preferences.RegisterMenu(PreferenceSystemManager.MenuType.PauseMenu);
    }

    internal static bool IsGameOverOfferEnabled()
    {
        return preferences != null &&
               preferences.TryGet(OfferOnGameOver, out bool enabled) &&
               enabled;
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
            new Action<int>(_ => RestartAndCloseMenu(menu)),
            0,
            1f,
            0.2f
        });
    }

    private static void RestartAndCloseMenu(MainMenu menu)
    {
        if (!RestartDayController.TryRestart())
            return;

        MethodInfo requestAction = AccessTools.Method(
            menu.GetType(),
            "RequestAction",
            new[] { typeof(MenuAction) });
        if (requestAction == null)
        {
            Debug.LogWarning("[Restart Day - Soft Opening] Restart was requested, but the pause menu could not be closed automatically.");
            return;
        }

        requestAction.Invoke(menu, new object[]
        {
            new MenuAction(PauseMenuAction.CloseMenu)
        });
    }
}

[HarmonyPatch(typeof(CheckGameOverFromLife), "RescuedByDay")]
internal static class OptionalGameOverRestartPatch
{
    private static bool Prefix(ref bool __result)
    {
        if (!RestartDayPreferences.IsGameOverOfferEnabled())
        {
            Debug.Log("[Restart Day - Soft Opening] Game-over restart offer is disabled; continuing to the normal game-over flow.");
            __result = false;
            return false;
        }

        UseShortRestartText();
        Debug.Log("[Restart Day - Soft Opening] Game-over restart offer enabled; offering a clean restart of the current day.");
        return true;
    }

    private static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
    {
        var list = new List<CodeInstruction>(instructions);
        bool replacedLimit = false;

        for (int i = 0; i < list.Count - 1; i++)
        {
            if (list[i].LoadsConstant(3) &&
                (list[i + 1].opcode == OpCodes.Bgt || list[i + 1].opcode == OpCodes.Bgt_S))
            {
                list[i].opcode = OpCodes.Ldc_I4;
                list[i].operand = int.MaxValue;
                replacedLimit = true;
                break;
            }
        }

        if (!replacedLimit)
            Debug.LogError("[Restart Day - Soft Opening] Could not remove PlateUp's day-3 limit from the optional game-over restart offer.");

        return list;
    }

    private static void UseShortRestartText()
    {
        PopupTextLocalisation localisation = GameData.Main?.GlobalLocalisation?.PopupTextLocalisation;
        if (localisation?.Text == null ||
            !localisation.Text.TryGetValue(PopupType.RestartRestaurantAfterFailure, out PopupDetails details))
            return;

        details.Description = "Restart the current day?";
        localisation.Text[PopupType.RestartRestaurantAfterFailure] = details;
    }
}
