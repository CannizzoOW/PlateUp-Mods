using System.Collections.Generic;
using KitchenData;
using KitchenLib.Customs;
using UnityEngine;
using static KitchenData.ItemGroup;

namespace KitchenChickenAlfredo
{
    internal sealed class ReadyChickenAlfredoPot : CustomItemGroup<UncookedChickenAlfredoPotView>
    {
        public override string UniqueNameID => "Cannizzo Ready Chicken Alfredo Pot";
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
                IsMandatory = true,
                Items = new List<Item> { Refs.DrainedPastaBatch, Refs.PastaPortion }
            },
            RequiredSet(Refs.MincedGarlic),
            RequiredSet(Refs.ChoppedOnion),
            RequiredSet(Refs.ShreddedChicken)
        };

        public override List<Item.ItemProcess> Processes => new()
        {
            new Item.ItemProcess
            {
                Duration = 4f,
                Process = Refs.Cook,
                Result = Refs.CookedChickenAlfredoPot
            }
        };

        public override void OnRegister(ItemGroup gameDataObject)
        {
            UncookedChickenAlfredoPotView view = Prefab.GetComponent<UncookedChickenAlfredoPotView>();
            view?.Setup();
            PrefabFactory.RefreshUncookedPotMaterials(Prefab, view);
            Main.LogInfo($"Ready soup group registered with the vanilla Cook process {Refs.Cook.ID}; result={Refs.CookedChickenAlfredoPot.ID}.");
        }

        private static ItemSet RequiredSet(Item item)
        {
            return new ItemSet
            {
                Min = 1,
                Max = 1,
                IsMandatory = true,
                Items = new List<Item> { item }
            };
        }
    }
}
