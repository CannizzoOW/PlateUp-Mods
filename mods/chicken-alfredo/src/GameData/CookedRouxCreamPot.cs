using System.Collections.Generic;
using Kitchen;
using KitchenData;
using KitchenLib.Customs;
using UnityEngine;
using static KitchenData.ItemGroup;

namespace KitchenChickenAlfredo
{
    internal sealed class CookedRouxCreamPot : CustomItemGroup<CookedRouxCreamPotView>
    {
        public override string UniqueNameID => "Cannizzo Cooked Roux Cream Pot";
        public override GameObject Prefab => PrefabFactory.CookedRouxCreamPot;
        public override ItemCategory ItemCategory => ItemCategory.Generic;
        public override ItemStorage ItemStorageFlags => ItemStorage.Small;
        public override Item DisposesTo => Refs.Pot;
        public override bool AutoSetupItemGroupView => false;

        public override List<ItemSet> Sets => new()
        {
            RequiredSet(Refs.CookedRouxPot, true),
            RequiredSet(Refs.HeavyCreamPortion)
        };

        public override void OnRegister(ItemGroup gameDataObject)
        {
            CookedRouxCreamPotView view = Prefab.GetComponent<CookedRouxCreamPotView>();
            view?.Setup();
            PrefabFactory.RefreshCookedRouxCreamPotMaterials(Prefab, view);
            Main.LogInfo($"Cooked roux plus cream route registered: roux={Refs.CookedRouxPot.ID}, cream={Refs.HeavyCreamPortion.ID}.");
        }

        private static ItemSet RequiredSet(Item item, bool isMandatory = false)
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

    public sealed class CookedRouxCreamPotView : ItemGroupView
    {
        internal GameObject CreamVisual;

        internal void Setup()
        {
            ComponentGroups = new List<ComponentGroup>
            {
                new ComponentGroup { GameObject = CreamVisual, Item = Refs.HeavyCreamPortion }
            };
        }
    }
}
