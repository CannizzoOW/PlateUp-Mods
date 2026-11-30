using System.Collections.Generic;
using Kitchen;
using KitchenData;
using KitchenLib.Customs;
using UnityEngine;
using static KitchenData.ItemGroup;

namespace KitchenChickenAlfredo
{
    internal sealed class UncookedDoublePastaPot : CustomItemGroup<UncookedDoublePastaPotView>
    {
        public override string UniqueNameID => "Cannizzo Uncooked Double Pasta Pot";
        public override GameObject Prefab => PrefabFactory.UncookedDoublePastaPot;
        public override ItemCategory ItemCategory => ItemCategory.Generic;
        public override ItemStorage ItemStorageFlags => ItemStorage.Small;
        public override Item DisposesTo => Refs.Pot;
        public override bool AutoSetupItemGroupView => false;

        public override List<ItemSet> Sets => new()
        {
            RequiredSet(Refs.UncookedPastaPot),
            RequiredSet(Refs.RawPasta),
            RequiredSet(Refs.Water, false)
        };

        public override List<Item.ItemProcess> Processes => new()
        {
            new Item.ItemProcess
            {
                Duration = 4f,
                Process = Refs.Cook,
                Result = Refs.CookedDoublePastaPot
            }
        };

        public override void OnRegister(ItemGroup gameDataObject)
        {
            UncookedDoublePastaPotView view = Prefab.GetComponent<UncookedDoublePastaPotView>();
            view?.Setup();
            PrefabFactory.RefreshUncookedDoublePastaPotMaterials(Prefab, view);
        }

        private static ItemSet RequiredSet(Item item, bool isMandatory = true)
        {
            return new ItemSet
            {
                Min = 1,
                Max = 1,
                IsMandatory = isMandatory,
                Items = new List<Item> { item }
            };
        }
    }

    public sealed class UncookedDoublePastaPotView : ItemGroupView
    {
        internal GameObject FirstPastaVisual;
        internal GameObject SecondPastaVisual;
        internal GameObject WaterStageVisual;
        internal GameObject WaterVisual;

        internal void Setup()
        {
            ComponentGroups = new List<ComponentGroup>
            {
                new ComponentGroup { GameObject = WaterStageVisual, Item = Refs.Water }
            };
        }
    }
}
