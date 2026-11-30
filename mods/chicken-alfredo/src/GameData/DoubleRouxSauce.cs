using System.Collections.Generic;
using Kitchen;
using KitchenData;
using KitchenLib.Customs;
using UnityEngine;
using static KitchenData.ItemGroup;

namespace KitchenChickenAlfredo
{
    internal sealed class UncookedDoubleRouxPot : CustomItemGroup<UncookedRouxPotView>
    {
        public override string UniqueNameID => "Cannizzo Uncooked Double Roux Pot";
        public override GameObject Prefab => PrefabFactory.UncookedRouxPot;
        public override ItemCategory ItemCategory => ItemCategory.Generic;
        public override ItemStorage ItemStorageFlags => ItemStorage.Small;
        public override Item DisposesTo => Refs.Pot;
        public override bool AutoSetupItemGroupView => false;

        public override List<ItemSet> Sets => new()
        {
            Set(1, 1, true, Refs.Pot),
            Set(2, 2, true, Refs.ButterPortion, Refs.SecondButterPortion),
            Set(1, 2, false, Refs.Flour, Refs.SecondFlourPortion)
        };

        public override void OnRegister(ItemGroup gameDataObject)
        {
            UncookedRouxPotView view = Prefab.GetComponent<UncookedRouxPotView>();
            view?.Setup();
            PrefabFactory.RefreshUncookedRouxPotMaterials(Prefab, view);
            Main.LogInfo("Double fried-roux input registered: add a second butter portion to enter double mode, then use two flour portions.");
        }

        internal static ItemSet Set(int min, int max, bool mandatory = false, params Item[] items)
        {
            return new ItemSet
            {
                Min = min,
                Max = max,
                IsMandatory = mandatory,
                Items = new List<Item>(items)
            };
        }
    }

    internal sealed class ReadyDoubleRouxPot : CustomItemGroup<UncookedRouxPotView>
    {
        public override string UniqueNameID => "Cannizzo Ready Double Roux Pot";
        public override GameObject Prefab => PrefabFactory.UncookedRouxPot;
        public override ItemCategory ItemCategory => ItemCategory.Generic;
        public override ItemStorage ItemStorageFlags => ItemStorage.Small;
        public override Item DisposesTo => Refs.Pot;
        public override bool AutoSetupItemGroupView => false;

        public override List<ItemSet> Sets => new()
        {
            UncookedDoubleRouxPot.Set(1, 1, true, Refs.Pot),
            UncookedDoubleRouxPot.Set(2, 2, true, Refs.ButterPortion, Refs.SecondButterPortion),
            UncookedDoubleRouxPot.Set(2, 2, true, Refs.Flour, Refs.SecondFlourPortion)
        };

        public override List<Item.ItemProcess> Processes => new()
        {
            new Item.ItemProcess
            {
                Duration = 2.5f,
                Process = Refs.Cook,
                Result = Refs.CookedDoubleRouxPot
            }
        };

        public override void OnRegister(ItemGroup gameDataObject)
        {
            UncookedRouxPotView view = Prefab.GetComponent<UncookedRouxPotView>();
            view?.Setup();
            PrefabFactory.RefreshUncookedRouxPotMaterials(Prefab, view);
            Main.LogInfo($"Ready double roux registered: result={Refs.CookedDoubleRouxPot.ID}.");
        }
    }

    internal sealed class CookedDoubleRouxPot : CustomItem
    {
        public override string UniqueNameID => "Cannizzo Cooked Double Roux Pot";
        public override GameObject Prefab => PrefabFactory.CookedRouxPot;
        public override ItemCategory ItemCategory => ItemCategory.Generic;
        public override ItemStorage ItemStorageFlags => ItemStorage.Small;
        public override Item DisposesTo => Refs.Pot;

        public override void OnRegister(Item gameDataObject)
        {
            PrefabFactory.RefreshCookedRouxPotMaterials(Prefab);
        }
    }

    internal sealed class UnfinishedDoubleRouxCreamPot : CustomItemGroup<CookedRouxCreamPotView>
    {
        public override string UniqueNameID => "Cannizzo Unfinished Double Roux Cream Pot";
        public override GameObject Prefab => PrefabFactory.CookedRouxCreamPot;
        public override ItemCategory ItemCategory => ItemCategory.Generic;
        public override ItemStorage ItemStorageFlags => ItemStorage.Small;
        public override Item DisposesTo => Refs.Pot;
        public override bool AutoSetupItemGroupView => false;

        public override List<ItemSet> Sets => new()
        {
            UncookedDoubleRouxPot.Set(1, 1, true, Refs.CookedDoubleRouxPot),
            UncookedDoubleRouxPot.Set(1, 2, false, Refs.HeavyCreamPortion, Refs.SecondHeavyCreamPortion)
        };

        public override void OnRegister(ItemGroup gameDataObject)
        {
            CookedRouxCreamPotView view = Prefab.GetComponent<CookedRouxCreamPotView>();
            view?.Setup();
            PrefabFactory.RefreshCookedRouxCreamPotMaterials(Prefab, view);
        }
    }

    internal sealed class CookedDoubleRouxCreamPot : CustomItemGroup<CookedRouxCreamPotView>
    {
        public override string UniqueNameID => "Cannizzo Cooked Double Roux Cream Pot";
        public override GameObject Prefab => PrefabFactory.CookedRouxCreamPot;
        public override ItemCategory ItemCategory => ItemCategory.Generic;
        public override ItemStorage ItemStorageFlags => ItemStorage.Small;
        public override Item DisposesTo => Refs.Pot;
        public override bool AutoSetupItemGroupView => false;

        public override List<ItemSet> Sets => new()
        {
            UncookedDoubleRouxPot.Set(1, 1, true, Refs.CookedDoubleRouxPot),
            UncookedDoubleRouxPot.Set(2, 2, true, Refs.HeavyCreamPortion, Refs.SecondHeavyCreamPortion)
        };

        public override void OnRegister(ItemGroup gameDataObject)
        {
            CookedRouxCreamPotView view = Prefab.GetComponent<CookedRouxCreamPotView>();
            view?.Setup();
            PrefabFactory.RefreshCookedRouxCreamPotMaterials(Prefab, view);
            Main.LogInfo("Completed double fried-roux sauce registered with two cream portions.");
        }
    }
}
