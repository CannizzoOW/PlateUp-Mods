using KitchenData;
using KitchenLib.Customs;
using UnityEngine;

namespace KitchenChickenAlfredo
{
    internal sealed class ChickenAlfredoSoup : CustomItem
    {
        public override string UniqueNameID => "Cannizzo Chicken Alfredo Soup Bowl";
        public override GameObject Prefab => PrefabFactory.ServedSoup;
        public override ItemCategory ItemCategory => ItemCategory.Generic;
        public override ItemStorage ItemStorageFlags => ItemStorage.None;
        public override ItemValue ItemValue => ItemValue.Medium;

        public override void OnRegister(Item gameDataObject)
        {
            PrefabFactory.RefreshServedSoupMaterials(Prefab);
            PrefabFactory.RefreshDishDisplayMaterials();
        }
    }
}
