using System.Collections.Generic;
using KitchenData;
using KitchenLib.Customs;
using UnityEngine;

namespace KitchenChickenAlfredo
{
    internal sealed class CookedChickenAlfredoPot : CustomItem
    {
        public override string UniqueNameID => "Cannizzo Cooked Chicken Alfredo Pot";
        public override GameObject Prefab => PrefabFactory.CookedPot;
        public override ItemCategory ItemCategory => ItemCategory.Generic;
        public override ItemStorage ItemStorageFlags => ItemStorage.Small;
        public override Item DisposesTo => Refs.Pot;
        public override bool AllowSplitMerging => false;
        public override float SplitSpeed => 1f;
        public override int SplitCount => 4;
        public override Item SplitSubItem => Refs.ChickenAlfredoSoup;
        public override List<Item> SplitDepletedItems => new() { Refs.Pot };
        public override bool PreventExplicitSplit => false;

        public override void OnRegister(Item gameDataObject)
        {
            PrefabFactory.RefreshCookedPotMaterials(Prefab);
        }
    }
}
