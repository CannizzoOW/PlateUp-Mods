using System;
using System.Reflection;
using HarmonyLib;
using Kitchen;
using Kitchen.Modules;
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
        "1.2.0",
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
        if (instance == null || !instance.TryGetSingleton(out SKitchenStatus status))
        {
            Debug.LogWarning("[Restart Day - Soft Opening] Restart was requested before kitchen status was available.");
            return false;
        }

        instance.Set(new SKitchenStatus
        {
            RemainingLives = status.TotalLives,
            TotalLives = status.TotalLives
        });
        instance.World.Add(new COfferRestartDay { Reason = LossReason.Patience });
        Debug.Log("[Restart Day - Soft Opening] Restart requested and lives restored for the current day.");
        return true;
    }
}

[HarmonyPatch(typeof(MainMenu), "Setup")]
internal static class AddRestartButtonPatch
{
    private static void Postfix(MainMenu __instance)
    {
        if (GameInfo.CurrentScene != SceneType.Kitchen || GameInfo.IsPreparationTime ||
            (int)Session.NetworkedPlayState == 3)
            return;

        int continueIndex = __instance.ModuleList.Modules.Count - 1;
        if (continueIndex < 0)
            return;

        var continueModule = __instance.ModuleList.Modules[continueIndex];
        Vector2 continuePosition = continueModule.Position;

        MethodInfo addSubmenu = __instance.GetType().GetMethod(
            "AddSubmenuButton",
            BindingFlags.Instance | BindingFlags.NonPublic,
            null,
            new[] { typeof(string), typeof(Type), typeof(bool) },
            null);
        if (addSubmenu == null)
        {
            Debug.LogError("[Restart Day - Soft Opening] Could not add the restart button to the pause menu.");
            return;
        }

        addSubmenu.Invoke(__instance, new object[] { "Restart Day", typeof(RestartDayConfirmationMenu), false });

        int restartIndex = __instance.ModuleList.Modules.Count - 1;
        if (restartIndex > continueIndex)
        {
            var restartModule = __instance.ModuleList.Modules[restartIndex];
            Vector2 restartPosition = restartModule.Position;
            restartModule.Position = continuePosition;
            continueModule.Position = restartPosition;
            __instance.ModuleList.Modules.RemoveAt(restartIndex);
            __instance.ModuleList.Modules.Insert(continueIndex, restartModule);
        }
        __instance.ModuleList.RefreshFocus();
    }
}

[HarmonyPatch(typeof(PlayerPauseView), "SetupMenus")]
internal static class RegisterRestartMenuPatch
{
    private static void Postfix(PlayerPauseView __instance)
    {
        FieldInfo moduleListField = FindField(__instance.GetType(), "ModuleList");
        MethodInfo addMenu = FindMethod(__instance.GetType(), "AddMenu");
        ModuleList moduleList = moduleListField?.GetValue(__instance) as ModuleList;
        if (moduleList == null || addMenu == null)
        {
            Debug.LogError("[Restart Day - Soft Opening] Could not register the confirmation menu.");
            return;
        }

        addMenu.Invoke(__instance, new object[]
        {
            typeof(RestartDayConfirmationMenu),
            new RestartDayConfirmationMenu(__instance.ButtonContainer, moduleList)
        });
    }

    private static FieldInfo FindField(Type type, string name)
    {
        while (type != null)
        {
            FieldInfo field = type.GetField(name,
                BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly);
            if (field != null)
                return field;
            type = type.BaseType;
        }
        return null;
    }

    private static MethodInfo FindMethod(Type type, string name)
    {
        while (type != null)
        {
            MethodInfo method = type.GetMethod(name,
                BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly);
            if (method != null)
                return method;
            type = type.BaseType;
        }
        return null;
    }
}

public sealed class RestartDayConfirmationMenu : Menu<MenuAction>
{
    public RestartDayConfirmationMenu(Transform container, ModuleList moduleList) : base(container, moduleList)
    {
    }

    public override void Setup(int _)
    {
        AddLabel("Restart the current day?");
        AddInfo("The restaurant returns to preparation and all progress made during the current day is discarded.");
        AddButton("Restart Day", _ =>
        {
            if (RestartDayController.TryRestart())
                RequestAction(new MenuAction(PauseMenuAction.CloseMenu));
        }, 0, 1f, 0.2f);
        AddButton("Cancel", _ => RequestPreviousMenu(), 0, 1f, 0.2f);
    }
}
