using KitchenData;
using KitchenLib.Customs;
using UnityEngine;

namespace KitchenChickenAlfredo
{
    internal sealed class CookedRouxPot : CustomItem
    {
        public override string UniqueNameID => "Cannizzo Cooked Butter Roux Pot";
        public override GameObject Prefab => PrefabFactory.CookedRouxPot;
        public override ItemCategory ItemCategory => ItemCategory.Generic;
        public override ItemStorage ItemStorageFlags => ItemStorage.Small;
        public override Item DisposesTo => Refs.Pot;

        public override void OnRegister(Item gameDataObject)
        {
            PrefabFactory.RefreshCookedRouxPotMaterials(Prefab);
        }
    }
}
