using System;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using Kitchen;
using KitchenData;
using Unity.Entities;

namespace KitchenChickenAlfredo
{
    [HarmonyPatch]
    internal static class DoubleIngredientMergePatch
    {
        private static readonly HashSet<int> SupportedContainers = new();
        private static int _flour;
        private static int _butter;
        private static int _cream;
        private static int _secondFlour;
        private static int _secondButter;
        private static int _secondCream;
        private static bool _configured;
        private static bool _configurationWarningLogged;

        private static MethodBase TargetMethod()
        {
            return AccessTools.Method(
                typeof(ItemExtensions),
                nameof(ItemExtensions.AttemptItemMerge),
                new[]
                {
                    typeof(EntityContext),
                    typeof(Entity).MakeByRefType(),
                    typeof(int),
                    typeof(int),
                    typeof(ItemList),
                    typeof(ItemList),
                    typeof(MergeCondition),
                    typeof(MergeCondition),
                    typeof(bool)
                });
        }

        internal static void Configure()
        {
            try
            {
                _flour = Refs.Flour.ID;
                _butter = Refs.ButterPortion.ID;
                _cream = Refs.HeavyCreamPortion.ID;
                _secondFlour = Refs.SecondFlourPortion.ID;
                _secondButter = Refs.SecondButterPortion.ID;
                _secondCream = Refs.SecondHeavyCreamPortion.ID;

                SupportedContainers.Clear();
                SupportedContainers.Add(Refs.UncookedWhiteSaucePot.ID);
                SupportedContainers.Add(Refs.UncookedRouxPot.ID);
                SupportedContainers.Add(Refs.UnfinishedDoubleRouxCreamPot.ID);

                _configured = _flour != 0 && _butter != 0 && _cream != 0 &&
                              _secondFlour != 0 && _secondButter != 0 && _secondCream != 0 &&
                              SupportedContainers.Count == 3;
                if (_configured)
                {
                    Main.LogInfo($"Duplicate-ingredient merge patch configured: flour={_flour}->{_secondFlour}, butter={_butter}->{_secondButter}, cream={_cream}->{_secondCream}; supportedContainers={string.Join(",", SupportedContainers)}.");
                }
            }
            catch (Exception exception)
            {
                _configured = false;
                if (!_configurationWarningLogged)
                {
                    _configurationWarningLogged = true;
                    Main.LogWarning($"Duplicate-ingredient merge patch is waiting for game data: {exception.GetType().Name}: {exception.Message}");
                }
            }
        }

        private static void Prefix(
            ref int item1_id,
            ref int item2_id,
            ItemList item1_components,
            ItemList item2_components,
            bool only_test)
        {
            if (!_configured)
            {
                Configure();
                if (!_configured)
                {
                    return;
                }
            }

            ReplaceSecondIngredient(ref item1_id, item2_id, item2_components, only_test);
            ReplaceSecondIngredient(ref item2_id, item1_id, item1_components, only_test);
        }

        private static void ReplaceSecondIngredient(
            ref int incomingItemID,
            int containerItemID,
            ItemList containerComponents,
            bool onlyTest)
        {
            if (!SupportedContainers.Contains(containerItemID))
            {
                return;
            }

            if (!onlyTest)
            {
                Main.LogInfo($"Recipe merge observed: container={containerItemID}, incoming={incomingItemID}, components=[{FormatComponents(containerComponents)}].");
            }

            int replacement = GetReplacement(incomingItemID);
            if (replacement == 0 ||
                !containerComponents.Contains(incomingItemID) ||
                containerComponents.Contains(replacement))
            {
                return;
            }

            int source = incomingItemID;
            incomingItemID = replacement;
            if (!onlyTest)
            {
                Main.LogInfo($"Accepted second recipe ingredient via internal alias: container={containerItemID}, source={source}, alias={replacement}, componentCount={containerComponents.Count}.");
            }
        }

        private static string FormatComponents(ItemList components)
        {
            var values = new List<string>(components.Count);
            for (int index = 0; index < components.Count; index++)
            {
                values.Add(components[index].ToString());
            }

            return string.Join(",", values);
        }

        private static int GetReplacement(int incomingItemID)
        {
            if (incomingItemID == _flour)
            {
                return _secondFlour;
            }

            if (incomingItemID == _butter)
            {
                return _secondButter;
            }

            if (incomingItemID == _cream)
            {
                return _secondCream;
            }

            return 0;
        }
    }
}
