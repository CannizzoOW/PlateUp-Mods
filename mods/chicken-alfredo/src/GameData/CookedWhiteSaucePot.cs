using KitchenData;
using KitchenLib.Customs;
using UnityEngine;

namespace KitchenChickenAlfredo
{
    internal sealed class CookedWhiteSaucePot : CustomItem
    {
        public override string UniqueNameID => "Cannizzo Cooked White Sauce Pot";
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
