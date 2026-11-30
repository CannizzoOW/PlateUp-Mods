using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using IngredientLib.Ingredient.Items;
using Kitchen;
using KitchenData;
using KitchenLib.Customs;
using KitchenLib.Utils;
using UnityEngine;
using Object = UnityEngine.Object;
using KLItemReferences = KitchenLib.References.ItemReferences;

namespace KitchenChickenAlfredo
{
    internal static class PrefabFactory
    {
        private static readonly Color FinishedSoupColour = new Color(0.95f, 0.76f, 0.12f, 1f);

        private static GameObject _uncookedWhiteSaucePot;
        private static GameObject _cookedWhiteSaucePot;
        private static GameObject _uncookedRouxPot;
        private static GameObject _cookedRouxPot;
        private static GameObject _cookedRouxCreamPot;
        private static GameObject _uncookedDoublePastaPot;
        private static GameObject _cookedDoublePastaPot;
        private static GameObject _drainedDoublePastaPot;
        private static GameObject _drainedPastaBatch;
        private static GameObject _uncookedPot;
        private static GameObject _cookedPot;
        private static GameObject _servedSoup;
        private static GameObject _dishDisplay;
        private static GameObject _secondFlourPortion;
        private static GameObject _secondButterPortion;
        private static GameObject _secondHeavyCreamPortion;
        internal static GameObject UncookedWhiteSaucePot => _uncookedWhiteSaucePot ??= CreateUncookedWhiteSaucePot();
        internal static GameObject CookedWhiteSaucePot => _cookedWhiteSaucePot ??= CreateCookedWhiteSaucePot();
        internal static GameObject UncookedRouxPot => _uncookedRouxPot ??= CreateUncookedRouxPot();
        internal static GameObject CookedRouxPot => _cookedRouxPot ??= CreateCookedRouxPot();
        internal static GameObject CookedRouxCreamPot => _cookedRouxCreamPot ??= CreateCookedRouxCreamPot();
        internal static GameObject UncookedDoublePastaPot => _uncookedDoublePastaPot ??= CreateUncookedDoublePastaPot();
        internal static GameObject CookedDoublePastaPot => _cookedDoublePastaPot ??= CreateCookedDoublePastaPot();
        internal static GameObject DrainedDoublePastaPot => _drainedDoublePastaPot ??= CreateDrainedDoublePastaPot();
        internal static GameObject DrainedPastaBatch => _drainedPastaBatch ??= CreateDrainedPastaBatch();
        internal static GameObject UncookedPot => _uncookedPot ??= CreateUncookedPot();
        internal static GameObject CookedPot => _cookedPot ??= CreateCookedPot();
        internal static GameObject ServedSoup => _servedSoup ??= CreateServedSoup();
        internal static GameObject DishDisplay => _dishDisplay ??= CreateDishDisplay();
        internal static GameObject SecondFlourPortion => _secondFlourPortion ??= CreateIngredientAlias(Refs.Flour, "Second Flour Portion");
        internal static GameObject SecondButterPortion => _secondButterPortion ??= CreateIngredientAlias(Refs.ButterPortion, "Second Butter Portion");
        internal static GameObject SecondHeavyCreamPortion => _secondHeavyCreamPortion ??= CreateIngredientAlias(Refs.HeavyCreamPortion, "Second Heavy Cream Portion");

        private static GameObject CreateIngredientAlias(Item source, string name)
        {
            if (source?.Prefab == null)
            {
                throw new InvalidOperationException($"Cannot create ingredient alias '{name}' because its source prefab is missing.");
            }

            GameObject prefab = Object.Instantiate(source.Prefab);
            prefab.name = name;
            return HidePrefabTemplate(prefab);
        }

        private static GameObject CreateUncookedRouxPot()
        {
            GameObject prefab = CloneVanillaItem(
                KLItemReferences.Pot,
                KLItemReferences.Pot,
                "Uncooked Butter Roux Pot");
            RemoveComponent<ItemGroupView>(prefab);
            RemoveComponent<PositionSplittableView>(prefab);

            var view = prefab.AddComponent<UncookedRouxPotView>();
            view.ButterVisual = AddVisual<Butter>(prefab, "Slice", "Butter Visual", new Vector3(-0.10f, 0.20f, 0.02f), 0.50f);
            view.FlourStageVisual = AddStage(prefab, "Flour Ready Stage");
            view.FlourVisual = AddFlatSurface(view.FlourStageVisual, "Flour Visual", new Vector3(0f, 0.135f, 0f), 0.27f, new Color(0.94f, 0.91f, 0.80f, 1f));
            view.RouxSurfaceVisual = AddFlatSurface(prefab, "Uncooked Roux Surface", new Vector3(0f, 0.18f, 0f), 0.42f, new Color(0.86f, 0.68f, 0.38f, 1f));

            Main.LogInfo($"Created uncooked butter roux pot prefab with {prefab.GetComponentsInChildren<Renderer>(true).Length} renderers.");
            return HidePrefabTemplate(prefab);
        }

        private static GameObject CreateCookedRouxPot()
        {
            GameObject prefab = CloneVanillaItem(
                KLItemReferences.Pot,
                KLItemReferences.Pot,
                "Cooked Butter Roux Pot");
            RemoveComponent<ItemGroupView>(prefab);
            RemoveComponent<PositionSplittableView>(prefab);
            AddFlatSurface(prefab, "Cooked Roux Surface", new Vector3(0f, 0.18f, 0f), 0.42f, new Color(0.72f, 0.47f, 0.20f, 1f));

            Main.LogInfo($"Created cooked butter roux pot prefab with {prefab.GetComponentsInChildren<Renderer>(true).Length} renderers.");
            return HidePrefabTemplate(prefab);
        }

        private static GameObject CreateCookedRouxCreamPot()
        {
            GameObject prefab = CloneVanillaItem(
                KLItemReferences.Pot,
                KLItemReferences.Pot,
                "Cooked Roux Cream Pot");
            RemoveComponent<ItemGroupView>(prefab);
            RemoveComponent<PositionSplittableView>(prefab);

            var view = prefab.AddComponent<CookedRouxCreamPotView>();
            view.CreamVisual = AddFlatSurface(prefab, "White Sauce", new Vector3(0f, 0.18f, 0f), 0.42f, new Color(0.94f, 0.88f, 0.70f, 1f));

            Main.LogInfo($"Created cooked roux cream pot prefab with {prefab.GetComponentsInChildren<Renderer>(true).Length} renderers.");
            return HidePrefabTemplate(prefab);
        }

        private static GameObject CreateUncookedWhiteSaucePot()
        {
            GameObject prefab = CloneVanillaItem(
                KLItemReferences.Pot,
                KLItemReferences.Pot,
                "Uncooked White Sauce Pot");
            RemoveComponent<ItemGroupView>(prefab);
            RemoveComponent<PositionSplittableView>(prefab);

            var view = prefab.AddComponent<UncookedWhiteSaucePotView>();
            view.ButterVisual = AddVisual<Butter>(prefab, "Slice", "Butter Visual", new Vector3(-0.13f, 0.20f, 0.03f), 0.46f);
            view.FlourVisual = AddFlatSurface(prefab, "Flour Visual", new Vector3(0f, 0.135f, 0f), 0.27f, new Color(0.94f, 0.91f, 0.80f, 1f));
            view.CreamStageVisual = AddStage(prefab, "Cream Ready Stage");
            view.CreamVisual = AddFlatSurface(view.CreamStageVisual, "Cream Visual", new Vector3(0f, 0.18f, 0f), 0.42f, new Color(0.94f, 0.88f, 0.70f, 1f));

            Main.LogInfo($"Created uncooked white sauce pot prefab with {prefab.GetComponentsInChildren<Renderer>(true).Length} renderers.");
            return HidePrefabTemplate(prefab);
        }

        private static GameObject CreateCookedWhiteSaucePot()
        {
            GameObject prefab = CloneVanillaItem(
                KLItemReferences.Pot,
                KLItemReferences.Pot,
                "Cooked White Sauce Pot");
            RemoveComponent<ItemGroupView>(prefab);
            RemoveComponent<PositionSplittableView>(prefab);
            AddFlatSurface(prefab, "White Sauce", new Vector3(0f, 0.18f, 0f), 0.42f, new Color(0.94f, 0.88f, 0.70f, 1f));

            Main.LogInfo($"Created cooked white sauce pot prefab with {prefab.GetComponentsInChildren<Renderer>(true).Length} renderers.");
            return HidePrefabTemplate(prefab);
        }

        private static GameObject CreateUncookedDoublePastaPot()
        {
            GameObject prefab = CloneVanillaItem(
                KLItemReferences.SpaghettiUncooked,
                KLItemReferences.SoupTomatoRaw,
                "Uncooked Double Pasta Pot");
            RemoveComponent<ItemGroupView>(prefab);
            RemoveComponent<PositionSplittableView>(prefab);

            var view = prefab.AddComponent<UncookedDoublePastaPotView>();
            view.FirstPastaVisual = AddVanillaVisual(
                KLItemReferences.Spaghetti,
                KLItemReferences.Spaghetti,
                prefab,
                "First Pasta Portion",
                new Vector3(-0.08f, 0.22f, 0.01f),
                0.82f);
            view.SecondPastaVisual = AddVanillaVisual(
                KLItemReferences.Spaghetti,
                KLItemReferences.Spaghetti,
                prefab,
                "Second Pasta Portion",
                new Vector3(0.08f, 0.23f, -0.02f),
                0.82f);
            view.FirstPastaVisual.transform.localRotation = Quaternion.Euler(0f, -18f, 0f);
            view.SecondPastaVisual.transform.localRotation = Quaternion.Euler(0f, 18f, 0f);
            view.WaterStageVisual = AddStage(prefab, "Water Ready Stage");
            view.WaterVisual = AddFlatSurface(view.WaterStageVisual, "Water Surface", new Vector3(0f, 0.17f, 0f), 0.42f, new Color(0.42f, 0.76f, 0.92f, 1f));

            Main.LogInfo($"Created uncooked double pasta pot prefab with {prefab.GetComponentsInChildren<Renderer>(true).Length} renderers.");
            return HidePrefabTemplate(prefab);
        }

        private static GameObject CreateCookedDoublePastaPot()
        {
            GameObject prefab = CloneVanillaItem(
                KLItemReferences.SpaghettiCooked,
                KLItemReferences.SpaghettiUncooked,
                "Cooked Double Pasta Pot");
            RemoveComponent<ItemGroupView>(prefab);
            RemoveComponent<PositionSplittableView>(prefab);
            AddFlatSurface(prefab, "Cooking Water Surface", new Vector3(0f, 0.17f, 0f), 0.42f, new Color(0.42f, 0.76f, 0.92f, 1f));
            AddCookedPastaBed(prefab, "Cooked Pasta");

            Main.LogInfo($"Created cooked double pasta pot prefab with {prefab.GetComponentsInChildren<Renderer>(true).Length} renderers.");
            return HidePrefabTemplate(prefab);
        }

        private static GameObject CreateDrainedDoublePastaPot()
        {
            GameObject prefab = CloneVanillaItem(
                KLItemReferences.SpaghettiDrained,
                KLItemReferences.SpaghettiCooked,
                "Drained Double Pasta Pot");
            RemoveComponent<ItemGroupView>(prefab);
            DisableSteam(prefab);
            AddCookedPastaBed(prefab, "Drained Pasta");

            Main.LogInfo($"Created drained double pasta pot prefab with {prefab.GetComponentsInChildren<Renderer>(true).Length} renderers.");
            return HidePrefabTemplate(prefab);
        }

        private static GameObject CreateDrainedPastaBatch()
        {
            GameObject prefab = CloneVanillaItem(
                KLItemReferences.Spaghetti,
                KLItemReferences.Spaghetti,
                "Drained Half Pasta Batch");
            RemoveComponent<ItemGroupView>(prefab);
            RemoveComponent<PositionSplittableView>(prefab);

            Main.LogInfo($"Created half double-pasta batch prefab with {prefab.GetComponentsInChildren<Renderer>(true).Length} renderers.");
            return HidePrefabTemplate(prefab);
        }

        private static GameObject CreateUncookedPot()
        {
            GameObject prefab = CloneVanillaItem(
                KLItemReferences.RouxCooked,
                KLItemReferences.SoupTomatoRaw,
                "Uncooked Chicken Alfredo Soup Pot");
            RemoveComponent<ItemGroupView>(prefab);
            RemoveComponent<PositionSplittableView>(prefab);

            var view = prefab.AddComponent<UncookedChickenAlfredoPotView>();
            Color baseSauce = new Color(0.94f, 0.88f, 0.70f, 1f);
            Color thinnedSauce = new Color(0.93f, 0.87f, 0.69f, 1f);

            view.WhiteSauceStageVisual = AddStage(prefab, "White Sauce Base Stage");
            AddFlatSurface(view.WhiteSauceStageVisual, "White Sauce Base", new Vector3(0f, 0.145f, 0f), 0.35f, baseSauce);
            view.RouxCreamWhiteSauceStageVisual = AddStage(prefab, "Roux Cream Base Stage");
            AddFlatSurface(view.RouxCreamWhiteSauceStageVisual, "Roux Cream Base", new Vector3(0f, 0.145f, 0f), 0.35f, baseSauce);

            view.PastaStageVisual = AddStage(prefab, "Pasta Stage");
            AddFlatSurface(view.PastaStageVisual, "Pasta Fill", new Vector3(0f, 0.157f, 0f), 0.37f, baseSauce);
            view.PastaVisual = AddVanillaVisual(KLItemReferences.SpaghettiPortion, KLItemReferences.Spaghetti, view.PastaStageVisual, "Pasta Visual", new Vector3(-0.04f, 0.19f, 0.02f), 0.52f);
            view.VanillaPastaStageVisual = AddStage(prefab, "Vanilla Pasta Stage");
            AddFlatSurface(view.VanillaPastaStageVisual, "Vanilla Pasta Fill", new Vector3(0f, 0.157f, 0f), 0.37f, baseSauce);
            view.VanillaPastaVisual = AddVanillaVisual(KLItemReferences.SpaghettiPortion, KLItemReferences.Spaghetti, view.VanillaPastaStageVisual, "Vanilla Pasta Visual", new Vector3(-0.04f, 0.19f, 0.02f), 0.52f);

            view.WaterStageVisual = AddStage(prefab, "Water Stage");
            AddFlatSurface(view.WaterStageVisual, "Thinned Sauce Fill", new Vector3(0f, 0.172f, 0f), 0.405f, thinnedSauce);

            view.GarlicStageVisual = AddStage(prefab, "Garlic Stage");
            view.GarlicVisual = AddVisual<MincedGarlic>(view.GarlicStageVisual, null, "Garlic Visual", new Vector3(-0.10f, 0.205f, -0.08f), 0.27f);
            view.OnionStageVisual = AddStage(prefab, "Onion Stage");
            view.OnionVisual = AddVanillaVisual(KLItemReferences.OnionChopped, view.OnionStageVisual, "Onion Visual", new Vector3(0.13f, 0.205f, -0.07f), 0.25f);
            view.ChickenStageVisual = AddStage(prefab, "Chicken Stage");
            view.ChickenVisual = AddVisual<ShreddedChicken>(view.ChickenStageVisual, null, "Chicken Visual", new Vector3(0.05f, 0.21f, 0.08f), 0.34f);

            Main.LogInfo($"Created uncooked pot prefab with {prefab.GetComponentsInChildren<Renderer>(true).Length} renderers.");
            return HidePrefabTemplate(prefab);
        }

        private static GameObject CreateCookedPot()
        {
            GameObject prefab = CloneVanillaItem(
                KLItemReferences.SoupBroccoliCheeseCooked,
                KLItemReferences.SoupTomatoCooked,
                "Cooked Chicken Alfredo Soup Pot");
            RemoveComponent<ItemGroupView>(prefab);
            RemoveComponent<PositionSplittableView>(prefab);

            GameObject contents = AddStage(prefab, "Soup Contents");
            AddFlatSurface(contents, "Cream Sauce", new Vector3(0f, 0.19f, 0f), 0.46f, FinishedSoupColour);
            AddVanillaVisual(KLItemReferences.Spaghetti, KLItemReferences.Spaghetti, contents, "Pasta", new Vector3(-0.07f, 0.21f, 0.03f), 0.38f);
            AddVisual<ShreddedChicken>(contents, null, "Chicken Pieces", new Vector3(0.04f, 0.215f, 0.05f), 0.34f);
            AddVisual<MincedGarlic>(contents, null, "Garlic Garnish", new Vector3(-0.11f, 0.22f, -0.07f), 0.18f);
            AddVanillaVisual(KLItemReferences.OnionChopped, contents, "Onion Pieces", new Vector3(0.12f, 0.22f, -0.06f), 0.20f);

            var portionView = prefab.AddComponent<PositionSplittableView>();
            SetPrivateField(portionView, "EmptyPosition", new Vector3(0f, -0.07f, 0f));
            SetPrivateField(portionView, "FullPosition", new Vector3(0f, 0.055f, 0f));
            SetPrivateField(portionView, "Objects", new List<GameObject> { contents });

            Main.LogInfo($"Created cooked pot prefab with a four-stage vanilla portion-level view and {prefab.GetComponentsInChildren<Renderer>(true).Length} renderers.");
            return HidePrefabTemplate(prefab);
        }

        private static GameObject CreateServedSoup()
        {
            GameObject prefab = CloneVanillaItem(
                KLItemReferences.ServedSoupBroccoliCheese,
                KLItemReferences.ServedSoupCarrot,
                "Chicken Alfredo Soup Bowl");

            RemoveComponent<ItemGroupView>(prefab);
            RemoveComponent<PositionSplittableView>(prefab);
            AddFlatSurface(prefab, "Cream Soup", new Vector3(0f, 0.065f, 0f), 0.28f, FinishedSoupColour);
            AddVanillaVisual(KLItemReferences.Spaghetti, KLItemReferences.Spaghetti, prefab, "Pasta", new Vector3(-0.03f, 0.08f, 0f), 0.30f);
            AddVisual<ShreddedChicken>(prefab, null, "Chicken Pieces", new Vector3(0.04f, 0.09f, 0.01f), 0.25f);
            AddVanillaVisual(KLItemReferences.OnionChopped, prefab, "Onion Pieces", new Vector3(0.05f, 0.09f, -0.04f), 0.14f);
            AddVisual<MincedGarlic>(prefab, null, "Garlic Garnish", new Vector3(-0.06f, 0.09f, -0.03f), 0.13f);

            Main.LogInfo($"Created served soup bowl prefab with {prefab.GetComponentsInChildren<Renderer>(true).Length} renderers.");
            return HidePrefabTemplate(prefab);
        }

        private static GameObject CreateDishDisplay()
        {
            GameObject display = Object.Instantiate(ServedSoup);
            display.name = "Chicken Alfredo Soup Display";
            StripNonVisualComponents(display);
            display.transform.localPosition = Vector3.zero;
            display.transform.localRotation = Quaternion.identity;
            display.transform.localScale = Vector3.one * 0.9f;
            return HidePrefabTemplate(display);
        }

        private static GameObject HidePrefabTemplate(GameObject prefab)
        {
            if (prefab.GetComponent<RuntimePrefabTemplateVisibility>() == null)
            {
                prefab.AddComponent<RuntimePrefabTemplateVisibility>();
            }

            return prefab;
        }

        private static GameObject CloneVanillaItem(int preferredItemID, int fallbackItemID, string name)
        {
            GameObject prefab = Object.Instantiate(GetVanillaPrefab(preferredItemID, fallbackItemID));
            prefab.name = name;
            return prefab;
        }

        private static GameObject GetVanillaPrefab(int preferredItemID, int fallbackItemID)
        {
            Item preferred = (Item)GDOUtils.GetExistingGDO(preferredItemID);
            if (preferred?.Prefab != null)
            {
                return preferred.Prefab;
            }

            Item fallback = (Item)GDOUtils.GetExistingGDO(fallbackItemID);
            if (fallback?.Prefab == null)
            {
                throw new InvalidOperationException($"Neither vanilla item {preferredItemID} nor fallback {fallbackItemID} has a prefab.");
            }

            Main.LogWarning($"Vanilla item {preferredItemID} has no prefab; using {fallbackItemID} as its visual fallback.");
            return fallback.Prefab;
        }

        private static GameObject AddVisual<T>(GameObject parent, string childName, string name, Vector3 position, float scale)
            where T : CustomItem
        {
            Item sourceItem = GDOUtils.GetCastedGDO<Item, T>();
            GameObject source = string.IsNullOrEmpty(childName) ? sourceItem.Prefab : sourceItem.Prefab.GetChild(childName);
            source ??= sourceItem.Prefab;

            GameObject visual = Object.Instantiate(source, parent.transform, false);
            visual.name = name;
            visual.transform.localPosition = position;
            visual.transform.localRotation = Quaternion.identity;
            visual.transform.localScale = Vector3.one * scale;
            StripNonVisualComponents(visual);
            return visual;
        }

        private static GameObject AddVanillaVisual(int itemID, GameObject parent, string name, Vector3 position, float scale)
        {
            return AddVanillaVisual(itemID, itemID, parent, name, position, scale);
        }

        private static GameObject AddVanillaVisual(int preferredItemID, int fallbackItemID, GameObject parent, string name, Vector3 position, float scale)
        {
            GameObject visual = Object.Instantiate(GetVanillaPrefab(preferredItemID, fallbackItemID), parent.transform, false);
            visual.name = name;
            visual.transform.localPosition = position;
            visual.transform.localRotation = Quaternion.identity;
            visual.transform.localScale = Vector3.one * scale;
            StripNonVisualComponents(visual);
            return visual;
        }

        private static GameObject AddStage(GameObject parent, string name)
        {
            var stage = new GameObject(name);
            stage.transform.SetParent(parent.transform, false);
            stage.transform.localPosition = Vector3.zero;
            stage.transform.localRotation = Quaternion.identity;
            stage.transform.localScale = Vector3.one;
            return stage;
        }

        private static GameObject AddFlatSurface(GameObject parent, string name, Vector3 position, float radius, Color colour)
        {
            GameObject surface = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            surface.name = name;
            surface.transform.SetParent(parent.transform, false);
            surface.transform.localPosition = position;
            surface.transform.localRotation = Quaternion.identity;
            surface.transform.localScale = new Vector3(radius, 0.012f, radius);

            RemoveGeneratedCollider(surface);

            Renderer renderer = surface.GetComponent<Renderer>();
            if (renderer != null)
            {
                renderer.sharedMaterial = CreateTintedMaterial(colour);
            }

            return surface;
        }

        private static void AddCookedPastaBed(GameObject parent, string prefix)
        {
            Vector3[] positions =
            {
                new Vector3(-0.11f, 0.19f, -0.04f),
                new Vector3(0.09f, 0.20f, -0.03f),
                new Vector3(-0.05f, 0.21f, 0.08f),
                new Vector3(0.10f, 0.22f, 0.07f)
            };
            float[] rotations = { -52f, 43f, 12f, -21f };

            for (int index = 0; index < positions.Length; index++)
            {
                GameObject pasta = AddVanillaVisual(
                    KLItemReferences.SpaghettiPortion,
                    KLItemReferences.Spaghetti,
                    parent,
                    $"{prefix} {index + 1}",
                    positions[index],
                    0.52f);
                pasta.transform.localRotation = Quaternion.Euler(0f, rotations[index], 0f);
            }
        }

        private static Material CreateTintedMaterial(Color colour)
        {
            Renderer sourceRenderer = GetIngredientVisual<WhippingCreamIngredient>("Cream")
                ?.GetComponentInChildren<Renderer>(true);
            Material source = sourceRenderer?.sharedMaterial;
            Shader fallbackShader = Shader.Find("Standard") ?? Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Unlit/Color");
            var material = source != null ? new Material(source) : new Material(fallbackShader);
            SetMaterialColour(material, colour);
            return material;
        }

        private static void RemoveGeneratedCollider(GameObject target)
        {
            foreach (Component component in target.GetComponents<Component>())
            {
                if (component != null && component.GetType().Name.EndsWith("Collider", StringComparison.Ordinal))
                {
                    Object.DestroyImmediate(component);
                }
            }
        }

        private static void SetMaterialColour(Material material, Color colour)
        {
            if (material == null)
            {
                return;
            }

            if (material.HasProperty("_Color"))
            {
                material.SetColor("_Color", colour);
            }

            if (material.HasProperty("_BaseColor"))
            {
                material.SetColor("_BaseColor", colour);
            }
        }

        private static void StripNonVisualComponents(GameObject root)
        {
            foreach (Component component in root.GetComponentsInChildren<Component>(true))
            {
                if (component == null || component is Transform || component is Renderer || component is MeshFilter)
                {
                    continue;
                }

                Object.DestroyImmediate(component);
            }
        }

        internal static void RefreshCookedWhiteSaucePotMaterials(GameObject prefab)
        {
            CopyRendererMaterials(GetVanillaPrefab(KLItemReferences.Pot, KLItemReferences.Pot), prefab);
            DisableSteam(prefab);
        }

        internal static void RefreshUncookedRouxPotMaterials(GameObject prefab, UncookedRouxPotView view)
        {
            CopyRendererMaterials(GetVanillaPrefab(KLItemReferences.Pot, KLItemReferences.Pot), prefab);
            CopyRendererMaterials(GetIngredientVisual<Butter>("Slice"), view.ButterVisual);
            DisableSteam(prefab);
        }

        internal static void RefreshCookedRouxPotMaterials(GameObject prefab)
        {
            CopyRendererMaterials(GetVanillaPrefab(KLItemReferences.Pot, KLItemReferences.Pot), prefab);
            DisableSteam(prefab);
        }

        internal static void RefreshCookedRouxCreamPotMaterials(GameObject prefab, CookedRouxCreamPotView view)
        {
            CopyRendererMaterials(GetVanillaPrefab(KLItemReferences.Pot, KLItemReferences.Pot), prefab);
            DisableSteam(prefab);
        }

        internal static void RefreshUncookedDoublePastaPotMaterials(GameObject prefab, UncookedDoublePastaPotView view)
        {
            CopyRendererMaterials(GetVanillaPrefab(KLItemReferences.SpaghettiUncooked, KLItemReferences.SoupTomatoRaw), prefab);
            CopyRendererMaterials(GetVanillaPrefab(KLItemReferences.Spaghetti, KLItemReferences.Spaghetti), view.FirstPastaVisual);
            CopyRendererMaterials(GetVanillaPrefab(KLItemReferences.Spaghetti, KLItemReferences.Spaghetti), view.SecondPastaVisual);
            DisableSteam(prefab);
        }

        internal static void RefreshCookedDoublePastaPotMaterials(GameObject prefab)
        {
            CopyRendererMaterials(GetVanillaPrefab(KLItemReferences.SpaghettiCooked, KLItemReferences.SpaghettiUncooked), prefab);
            RefreshCookedPastaBed(prefab, "Cooked Pasta");
        }

        internal static void RefreshDrainedDoublePastaPotMaterials(GameObject prefab)
        {
            CopyRendererMaterials(GetVanillaPrefab(KLItemReferences.SpaghettiDrained, KLItemReferences.SpaghettiCooked), prefab);
            RefreshCookedPastaBed(prefab, "Drained Pasta");
            DisableSteam(prefab);
        }

        internal static void RefreshDrainedPastaBatchMaterials(GameObject prefab)
        {
            CopyRendererMaterials(GetVanillaPrefab(KLItemReferences.Spaghetti, KLItemReferences.Spaghetti), prefab);
        }

        internal static void RefreshUncookedWhiteSaucePotMaterials(GameObject prefab, UncookedWhiteSaucePotView view)
        {
            CopyRendererMaterials(GetVanillaPrefab(KLItemReferences.Pot, KLItemReferences.Pot), prefab);
            CopyRendererMaterials(GetIngredientVisual<Butter>("Slice"), view.ButterVisual);
            DisableSteam(prefab);
        }

        private static void RefreshCookedPastaBed(GameObject prefab, string prefix)
        {
            for (int index = 1; index <= 4; index++)
            {
                GameObject pasta = prefab.GetChild($"{prefix} {index}");
                CopyRendererMaterials(GetVanillaPrefab(KLItemReferences.SpaghettiPortion, KLItemReferences.Spaghetti), pasta);
            }
        }

        internal static void RefreshCookedPotMaterials(GameObject prefab)
        {
            CopyRendererMaterials(GetVanillaPrefab(KLItemReferences.SoupBroccoliCheeseCooked, KLItemReferences.SoupTomatoCooked), prefab);
            GameObject contents = prefab.GetChild("Soup Contents");
            CopyRendererMaterials(ServedSoup.GetChild("Cream Soup"), contents?.GetChild("Cream Sauce"));
            CopyRendererMaterials(GetVanillaPrefab(KLItemReferences.Spaghetti, KLItemReferences.Spaghetti), contents?.GetChild("Pasta"));
            CopyNamedVisualMaterials<ShreddedChicken>(contents, "Chicken Pieces");
            CopyNamedVisualMaterials<MincedGarlic>(contents, "Garlic Garnish");
            CopyVanillaVisualMaterials(KLItemReferences.OnionChopped, contents, "Onion Pieces");
            DisableSteam(prefab);
        }

        internal static void RefreshUncookedPotMaterials(GameObject prefab, UncookedChickenAlfredoPotView view)
        {
            CopyRendererMaterials(GetVanillaPrefab(KLItemReferences.RouxCooked, KLItemReferences.SoupTomatoRaw), prefab);
            CopyRendererMaterials(GetVanillaPrefab(KLItemReferences.SpaghettiPortion, KLItemReferences.Spaghetti), view.PastaVisual);
            CopyRendererMaterials(GetVanillaPrefab(KLItemReferences.SpaghettiPortion, KLItemReferences.Spaghetti), view.VanillaPastaVisual);
            CopyRendererMaterials(GetIngredientVisual<MincedGarlic>(), view.GarlicVisual);
            CopyRendererMaterials(((Item)GDOUtils.GetExistingGDO(KLItemReferences.OnionChopped)).Prefab, view.OnionVisual);
            CopyRendererMaterials(GetIngredientVisual<ShreddedChicken>(), view.ChickenVisual);
            DisableSteam(prefab);
        }

        internal static void RefreshServedSoupMaterials(GameObject prefab)
        {
            CopyRendererMaterials(GetVanillaPrefab(KLItemReferences.ServedSoupBroccoliCheese, KLItemReferences.ServedSoupCarrot), prefab);
            CopyRendererMaterials(GetVanillaPrefab(KLItemReferences.Spaghetti, KLItemReferences.Spaghetti), prefab.GetChild("Pasta"));
            CopyNamedVisualMaterials<ShreddedChicken>(prefab, "Chicken Pieces");
            CopyNamedVisualMaterials<MincedGarlic>(prefab, "Garlic Garnish");
            CopyVanillaVisualMaterials(KLItemReferences.OnionChopped, prefab, "Onion Pieces");
        }

        internal static void RefreshDishDisplayMaterials()
        {
            CopyRendererMaterials(ServedSoup, DishDisplay);
        }

        private static void CopyVanillaVisualMaterials(int itemID, GameObject parent, string targetName)
        {
            if (parent == null)
            {
                return;
            }

            CopyRendererMaterials(((Item)GDOUtils.GetExistingGDO(itemID)).Prefab, parent.GetChild(targetName));
        }

        private static void CopyNamedVisualMaterials<T>(GameObject parent, string targetName, string sourceChildName = null)
            where T : CustomItem
        {
            if (parent == null)
            {
                return;
            }

            GameObject target = parent.GetChild(targetName);
            CopyRendererMaterials(GetIngredientVisual<T>(sourceChildName), target);
        }

        private static GameObject GetIngredientVisual<T>(string childName = null) where T : CustomItem
        {
            GameObject source = GDOUtils.GetCastedGDO<Item, T>().Prefab;
            return string.IsNullOrEmpty(childName) ? source : source.GetChild(childName) ?? source;
        }

        private static void CopyRendererMaterials(GameObject source, GameObject target)
        {
            if (source == null || target == null)
            {
                return;
            }

            foreach (Renderer sourceRenderer in source.GetComponentsInChildren<Renderer>(true))
            {
                string path = GetRelativePath(source.transform, sourceRenderer.transform);
                Transform targetTransform = string.IsNullOrEmpty(path) ? target.transform : target.transform.Find(path);
                Renderer targetRenderer = targetTransform?.GetComponent(sourceRenderer.GetType()) as Renderer;
                if (targetRenderer == null)
                {
                    continue;
                }

                Material[] sourceMaterials = sourceRenderer.sharedMaterials;
                if (sourceMaterials.Length > 0 && sourceMaterials.All(material => material != null))
                {
                    targetRenderer.sharedMaterials = sourceMaterials.ToArray();
                }
            }
        }

        private static void TintRendererMaterials(GameObject target, Color tint)
        {
            if (target == null)
            {
                return;
            }

            foreach (Renderer renderer in target.GetComponentsInChildren<Renderer>(true))
            {
                Material[] materials = renderer.sharedMaterials
                    .Select(material => material == null ? null : new Material(material))
                    .ToArray();

                foreach (Material material in materials)
                {
                    if (material == null)
                    {
                        continue;
                    }

                    SetMaterialColour(material, tint);
                }

                renderer.sharedMaterials = materials;
            }
        }

        private static string GetRelativePath(Transform root, Transform child)
        {
            if (child == root)
            {
                return string.Empty;
            }

            var parts = new System.Collections.Generic.Stack<string>();
            Transform current = child;
            while (current != null && current != root)
            {
                parts.Push(current.name);
                current = current.parent;
            }
            return string.Join("/", parts.ToArray());
        }

        private static void DisableSteam(GameObject prefab)
        {
            GameObject steam = prefab.GetChild("Steam");
            if (steam != null)
            {
                steam.SetActive(false);
            }
        }

        private static void HideSourceContainer(GameObject visual)
        {
            GameObject potBase = visual?.GetChild("base");
            if (potBase != null)
            {
                potBase.SetActive(false);
            }

            DisableSteam(visual);
        }

        private static void RemoveComponent<T>(GameObject prefab) where T : Component
        {
            foreach (T component in prefab.GetComponents<T>())
            {
                Object.DestroyImmediate(component);
            }
        }

        private static void SetPrivateField<T>(object target, string fieldName, T value)
        {
            FieldInfo field = target.GetType().GetField(fieldName, BindingFlags.Instance | BindingFlags.NonPublic);
            if (field == null)
            {
                throw new MissingFieldException(target.GetType().FullName, fieldName);
            }

            field.SetValue(target, value);
        }
    }

    /// <summary>
    /// Code-created prefabs are live scene objects, unlike prefabs loaded from an
    /// AssetBundle. Keep the template invisible while allowing every instantiated
    /// gameplay or snapshot copy to render normally.
    /// </summary>
    internal sealed class RuntimePrefabTemplateVisibility : MonoBehaviour
    {
        private void Awake()
        {
            bool isRuntimeInstance = gameObject.name.EndsWith("(Clone)", StringComparison.Ordinal);
            foreach (Renderer renderer in GetComponentsInChildren<Renderer>(true))
            {
                renderer.enabled = isRuntimeInstance;
            }
        }
    }

}
