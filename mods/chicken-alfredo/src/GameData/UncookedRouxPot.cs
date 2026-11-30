using System.Collections.Generic;
using Kitchen;
using KitchenData;
using KitchenLib.Customs;
using UnityEngine;
using static KitchenData.ItemGroup;

namespace KitchenChickenAlfredo
{
    internal sealed class UncookedRouxPot : CustomItemGroup<UncookedRouxPotView>
    {
        public override string UniqueNameID => "Cannizzo Uncooked Butter Roux Pot";
        public override GameObject Prefab => PrefabFactory.UncookedRouxPot;
        public override ItemCategory ItemCategory => ItemCategory.Generic;
        public override ItemStorage ItemStorageFlags => ItemStorage.Small;
        public override Item DisposesTo => Refs.Pot;
        public override bool AutoSetupItemGroupView => false;

        public override List<ItemSet> Sets => new()
        {
            RequiredSet(Refs.Pot, true, 1),
            RequiredSet(Refs.ButterPortion, true, 2, Refs.SecondButterPortion),
            RequiredSet(Refs.Flour, false, 2, Refs.SecondFlourPortion)
        };

        public override List<Item.ItemProcess> Processes => new()
        {
            new Item.ItemProcess
            {
                Duration = 2.5f,
                Process = Refs.Cook,
                Result = Refs.CookedRouxPot
            }
        };

        public override void OnRegister(ItemGroup gameDataObject)
        {
            UncookedRouxPotView view = Prefab.GetComponent<UncookedRouxPotView>();
            view?.Setup();
            PrefabFactory.RefreshUncookedRouxPotMaterials(Prefab, view);
            Main.LogInfo($"Fried roux inputs registered with 1-2 portions: pot={Refs.Pot.ID}, butter={Refs.ButterPortion.ID}, flour={Refs.Flour.ID}.");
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

    public sealed class UncookedRouxPotView : ItemGroupView
    {
        internal GameObject ButterVisual;
        internal GameObject FlourStageVisual;
        internal GameObject FlourVisual;
        internal GameObject RouxSurfaceVisual;

        internal void Setup()
        {
            ComponentGroups = new List<ComponentGroup>
            {
                new ComponentGroup { GameObject = ButterVisual, Item = Refs.ButterPortion },
                new ComponentGroup { GameObject = FlourStageVisual, Item = Refs.Flour }
            };
        }
    }
}
