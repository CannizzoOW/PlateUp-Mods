using System.Collections.Generic;
using Kitchen;
using KitchenData;
using KitchenLib.Customs;
using UnityEngine;
using static KitchenData.ItemGroup;

namespace KitchenChickenAlfredo
{
    internal sealed class UncookedDoubleChickenAlfredoPot : CustomItemGroup<UncookedChickenAlfredoPotView>
    {
        public override string UniqueNameID => "Cannizzo Uncooked Double Chicken Alfredo Pot";
        public override GameObject Prefab => PrefabFactory.UncookedPot;
        public override ItemCategory ItemCategory => ItemCategory.Generic;
        public override ItemStorage ItemStorageFlags => ItemStorage.Small;
        public override Item DisposesTo => Refs.Pot;
        public override bool AutoSetupItemGroupView => false;

        public override List<ItemSet> Sets => new()
        {
            AlternativeSet(1, 1, true, Refs.CookedDoubleWhiteSaucePot, Refs.CookedDoubleRouxCreamPot),
            AlternativeSet(2, 2, true, Refs.DrainedPastaBatch, Refs.PastaPortion),
            RangeSet(Refs.Water, 1, 2),
            RangeSet(Refs.MincedGarlic, 1, 2),
            RangeSet(Refs.ChoppedOnion, 1, 2),
            RangeSet(Refs.ShreddedChicken, 1, 2)
        };

        public override void OnRegister(ItemGroup gameDataObject)
        {
            UncookedChickenAlfredoPotView view = Prefab.GetComponent<UncookedChickenAlfredoPotView>();
            view?.Setup();
            PrefabFactory.RefreshUncookedPotMaterials(Prefab, view);
            Main.LogInfo("Double soup group registered: one prepared double sauce, two pasta portions, and two of each finishing ingredient complete it.");
        }

        private static ItemSet AlternativeSet(int min, int max, bool mandatory, params Item[] items)
        {
            return new ItemSet
            {
                Min = min,
                Max = max,
                IsMandatory = mandatory,
                Items = new List<Item>(items)
            };
        }

        private static ItemSet RangeSet(Item item, int min, int max)
        {
            return new ItemSet
            {
                Min = min,
                Max = max,
                IsMandatory = false,
                Items = new List<Item> { item }
            };
        }
    }
}
