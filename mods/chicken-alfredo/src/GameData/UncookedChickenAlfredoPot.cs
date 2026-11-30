using System.Collections.Generic;
using Kitchen;
using KitchenData;
using KitchenLib.Customs;
using UnityEngine;
using static KitchenData.ItemGroup;

namespace KitchenChickenAlfredo
{
    internal sealed class UncookedChickenAlfredoPot : CustomItemGroup<UncookedChickenAlfredoPotView>
    {
        public override string UniqueNameID => "Cannizzo Uncooked Chicken Alfredo Pot";
        public override GameObject Prefab => PrefabFactory.UncookedPot;
        public override ItemCategory ItemCategory => ItemCategory.Generic;
        public override ItemStorage ItemStorageFlags => ItemStorage.Small;
        public override Item DisposesTo => Refs.Pot;
        public override bool AutoSetupItemGroupView => false;

        public override List<ItemSet> Sets => new()
        {
            new ItemSet
            {
                Min = 1,
                Max = 1,
                IsMandatory = true,
                Items = new List<Item> { Refs.CookedWhiteSaucePot, Refs.CookedRouxCreamPot }
            },
            RequiredSet(Refs.Water),
            new ItemSet
            {
                Min = 1,
                Max = 1,
                IsMandatory = false,
                Items = new List<Item> { Refs.DrainedPastaBatch, Refs.PastaPortion }
            },
            RequiredSet(Refs.MincedGarlic),
            RequiredSet(Refs.ChoppedOnion),
            RequiredSet(Refs.ShreddedChicken)
        };

        public override void OnRegister(ItemGroup gameDataObject)
        {
            UncookedChickenAlfredoPotView view = Prefab.GetComponent<UncookedChickenAlfredoPotView>();
            view?.Setup();
            PrefabFactory.RefreshUncookedPotMaterials(Prefab, view);
            Main.LogInfo($"Incomplete soup group registered: pastaBatch={Refs.DrainedPastaBatch.ID}, vanillaPastaPortion={Refs.PastaPortion.ID}, water={Refs.Water.ID}, garlic={Refs.MincedGarlic.ID}, onion={Refs.ChoppedOnion.ID}, chicken={Refs.ShreddedChicken.ID}.");
        }

        private static ItemSet RequiredSet(Item item, bool isMandatory = false, int count = 1)
        {
            return new ItemSet
            {
                Min = count,
                Max = count,
                IsMandatory = isMandatory,
                Items = new List<Item> { item }
            };
        }

    }

    public sealed class UncookedChickenAlfredoPotView : ItemGroupView
    {
        internal GameObject PastaStageVisual;
        internal GameObject PastaVisual;
        internal GameObject VanillaPastaStageVisual;
        internal GameObject VanillaPastaVisual;
        internal GameObject WhiteSauceStageVisual;
        internal GameObject RouxCreamWhiteSauceStageVisual;
        internal GameObject WaterStageVisual;
        internal GameObject GarlicStageVisual;
        internal GameObject GarlicVisual;
        internal GameObject OnionStageVisual;
        internal GameObject OnionVisual;
        internal GameObject ChickenStageVisual;
        internal GameObject ChickenVisual;

        internal void Setup()
        {
            ComponentGroups = new List<ComponentGroup>
            {
                new ComponentGroup { GameObject = PastaStageVisual, Item = Refs.DrainedPastaBatch },
                new ComponentGroup { GameObject = VanillaPastaStageVisual, Item = Refs.PastaPortion },
                new ComponentGroup { GameObject = WhiteSauceStageVisual, Item = Refs.CookedWhiteSaucePot },
                new ComponentGroup { GameObject = RouxCreamWhiteSauceStageVisual, Item = Refs.CookedRouxCreamPot },
                new ComponentGroup { GameObject = WaterStageVisual, Item = Refs.Water },
                new ComponentGroup { GameObject = GarlicStageVisual, Item = Refs.MincedGarlic },
                new ComponentGroup { GameObject = OnionStageVisual, Item = Refs.ChoppedOnion },
                new ComponentGroup { GameObject = ChickenStageVisual, Item = Refs.ShreddedChicken }
            };
        }
    }
}
