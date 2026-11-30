using System.Collections.Generic;
using KitchenData;
using KitchenLib.Customs;
using UnityEngine;
using static KitchenData.ItemGroup;

namespace KitchenChickenAlfredo
{
    internal sealed class ReadyDoubleChickenAlfredoPot : CustomItemGroup<UncookedChickenAlfredoPotView>
    {
        public const float DoubleCookDuration = 4.6f;

        public override string UniqueNameID => "Cannizzo Ready Double Chicken Alfredo Pot";
        public override GameObject Prefab => PrefabFactory.UncookedPot;
        public override ItemCategory ItemCategory => ItemCategory.Generic;
        public override ItemStorage ItemStorageFlags => ItemStorage.Small;
        public override Item DisposesTo => Refs.Pot;
        public override bool AutoSetupItemGroupView => false;

        public override List<ItemSet> Sets => new()
        {
            AlternativeSet(1, Refs.CookedDoubleWhiteSaucePot, Refs.CookedDoubleRouxCreamPot),
            AlternativeSet(2, Refs.DrainedPastaBatch, Refs.PastaPortion),
            RequiredSet(Refs.Water, 2),
            RequiredSet(Refs.MincedGarlic, 2),
            RequiredSet(Refs.ChoppedOnion, 2),
            RequiredSet(Refs.ShreddedChicken, 2)
        };

        public override List<Item.ItemProcess> Processes => new()
        {
            new Item.ItemProcess
            {
                Duration = DoubleCookDuration,
                Process = Refs.Cook,
                Result = Refs.CookedDoubleChickenAlfredoPot
            }
        };

        public override void OnRegister(ItemGroup gameDataObject)
        {
            UncookedChickenAlfredoPotView view = Prefab.GetComponent<UncookedChickenAlfredoPotView>();
            view?.Setup();
            PrefabFactory.RefreshUncookedPotMaterials(Prefab, view);
            Main.LogInfo($"Ready double soup registered: cookDuration={DoubleCookDuration:0.0}s (15% slower), result={Refs.CookedDoubleChickenAlfredoPot.ID}.");
        }

        private static ItemSet AlternativeSet(int count, params Item[] items)
        {
            return new ItemSet
            {
                Min = count,
                Max = count,
                IsMandatory = true,
                Items = new List<Item>(items)
            };
        }

        private static ItemSet RequiredSet(Item item, int count)
        {
            return new ItemSet
            {
                Min = count,
                Max = count,
                IsMandatory = true,
                Items = new List<Item> { item }
            };
        }
    }
}
