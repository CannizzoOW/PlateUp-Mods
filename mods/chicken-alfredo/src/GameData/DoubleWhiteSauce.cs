using System.Collections.Generic;
using Kitchen;
using KitchenData;
using KitchenLib.Customs;
using UnityEngine;
using static KitchenData.ItemGroup;

namespace KitchenChickenAlfredo
{
    internal sealed class UncookedDoubleWhiteSaucePot : CustomItemGroup<UncookedWhiteSaucePotView>
    {
        public override string UniqueNameID => "Cannizzo Uncooked Double White Sauce Pot";
        public override GameObject Prefab => PrefabFactory.UncookedWhiteSaucePot;
        public override ItemCategory ItemCategory => ItemCategory.Generic;
        public override ItemStorage ItemStorageFlags => ItemStorage.Small;
        public override Item DisposesTo => Refs.Pot;
        public override bool AutoSetupItemGroupView => false;

        public override List<ItemSet> Sets => new()
        {
            Set(1, 1, true, Refs.Pot),
            Set(2, 2, true, Refs.Flour, Refs.SecondFlourPortion),
            Set(1, 2, false, Refs.ButterPortion, Refs.SecondButterPortion),
            Set(1, 2, false, Refs.HeavyCreamPortion, Refs.SecondHeavyCreamPortion)
        };

        public override void OnRegister(ItemGroup gameDataObject)
        {
            UncookedWhiteSaucePotView view = Prefab.GetComponent<UncookedWhiteSaucePotView>();
            view?.Setup();
            PrefabFactory.RefreshUncookedWhiteSaucePotMaterials(Prefab, view);
            Main.LogInfo("Double quick-sauce input registered: add a second flour portion to enter double mode, then use two butter and two cream portions.");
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

    internal sealed class ReadyDoubleWhiteSaucePot : CustomItemGroup<UncookedWhiteSaucePotView>
    {
        public override string UniqueNameID => "Cannizzo Ready Double White Sauce Pot";
        public override GameObject Prefab => PrefabFactory.UncookedWhiteSaucePot;
        public override ItemCategory ItemCategory => ItemCategory.Generic;
        public override ItemStorage ItemStorageFlags => ItemStorage.Small;
        public override Item DisposesTo => Refs.Pot;
        public override bool AutoSetupItemGroupView => false;

        public override List<ItemSet> Sets => new()
        {
            UncookedDoubleWhiteSaucePot.Set(1, 1, true, Refs.Pot),
            UncookedDoubleWhiteSaucePot.Set(2, 2, true, Refs.Flour, Refs.SecondFlourPortion),
            UncookedDoubleWhiteSaucePot.Set(2, 2, true, Refs.ButterPortion, Refs.SecondButterPortion),
            UncookedDoubleWhiteSaucePot.Set(2, 2, true, Refs.HeavyCreamPortion, Refs.SecondHeavyCreamPortion)
        };

        public override List<Item.ItemProcess> Processes => new()
        {
            new Item.ItemProcess
            {
                Duration = 2.5f,
                Process = Refs.Cook,
                Result = Refs.CookedDoubleWhiteSaucePot
            }
        };

        public override void OnRegister(ItemGroup gameDataObject)
        {
            UncookedWhiteSaucePotView view = Prefab.GetComponent<UncookedWhiteSaucePotView>();
            view?.Setup();
            PrefabFactory.RefreshUncookedWhiteSaucePotMaterials(Prefab, view);
            Main.LogInfo($"Ready double quick sauce registered: result={Refs.CookedDoubleWhiteSaucePot.ID}.");
        }
    }

    internal sealed class CookedDoubleWhiteSaucePot : CustomItem
    {
        public override string UniqueNameID => "Cannizzo Cooked Double White Sauce Pot";
        public override GameObject Prefab => PrefabFactory.CookedWhiteSaucePot;
        public override ItemCategory ItemCategory => ItemCategory.Generic;
        public override ItemStorage ItemStorageFlags => ItemStorage.Small;
        public override Item DisposesTo => Refs.Pot;

        public override void OnRegister(Item gameDataObject)
        {
            PrefabFactory.RefreshCookedWhiteSaucePotMaterials(Prefab);
        }
    }
}
