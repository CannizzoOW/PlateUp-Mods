using System.Collections.Generic;
using Kitchen;
using KitchenData;
using KitchenLib.Customs;
using UnityEngine;
using static KitchenData.ItemGroup;

namespace KitchenChickenAlfredo
{
    internal sealed class UncookedWhiteSaucePot : CustomItemGroup<UncookedWhiteSaucePotView>
    {
        public override string UniqueNameID => "Cannizzo Uncooked White Sauce Pot";
        public override GameObject Prefab => PrefabFactory.UncookedWhiteSaucePot;
        public override ItemCategory ItemCategory => ItemCategory.Generic;
        public override ItemStorage ItemStorageFlags => ItemStorage.Small;
        public override Item DisposesTo => Refs.Pot;
        public override bool AutoSetupItemGroupView => false;

        public override List<ItemSet> Sets => new()
        {
            RequiredSet(Refs.Pot, true, 1),
            RequiredSet(Refs.ButterPortion, false, 2, Refs.SecondButterPortion),
            RequiredSet(Refs.Flour, true, 2, Refs.SecondFlourPortion),
            RequiredSet(Refs.HeavyCreamPortion, false, 2, Refs.SecondHeavyCreamPortion)
        };

        public override List<Item.ItemProcess> Processes => new()
        {
            new Item.ItemProcess
            {
                Duration = 2.5f,
                Process = Refs.Cook,
                Result = Refs.CookedWhiteSaucePot
            }
        };

        public override void OnRegister(ItemGroup gameDataObject)
        {
            UncookedWhiteSaucePotView view = Prefab.GetComponent<UncookedWhiteSaucePotView>();
            view?.Setup();
            PrefabFactory.RefreshUncookedWhiteSaucePotMaterials(Prefab, view);
            Main.LogInfo($"White sauce inputs registered with 1-2 portions: pot={Refs.Pot.ID}, flour={Refs.Flour.ID}, butter={Refs.ButterPortion.ID}, cream={Refs.HeavyCreamPortion.ID}.");
        }

        private static ItemSet RequiredSet(Item item, bool isMandatory = false, int max = 1, Item second = null)
        {
            List<Item> items = second == null ? new List<Item> { item } : new List<Item> { item, second };
            return new ItemSet
            {
                Min = 1,
                Max = max,
                IsMandatory = isMandatory,
                Items = items
            };
        }
    }

    public sealed class UncookedWhiteSaucePotView : ItemGroupView
    {
        internal GameObject ButterVisual;
        internal GameObject FlourVisual;
        internal GameObject CreamStageVisual;
        internal GameObject CreamVisual;

        internal void Setup()
        {
            ComponentGroups = new List<ComponentGroup>
            {
                new ComponentGroup { GameObject = ButterVisual, Item = Refs.ButterPortion },
                new ComponentGroup { GameObject = FlourVisual, Item = Refs.Flour },
                new ComponentGroup { GameObject = CreamStageVisual, Item = Refs.HeavyCreamPortion }
            };
        }
    }
}
