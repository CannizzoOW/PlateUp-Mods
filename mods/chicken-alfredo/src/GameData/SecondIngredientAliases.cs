using KitchenData;
using KitchenLib.Customs;
using UnityEngine;

namespace KitchenChickenAlfredo
{
    internal abstract class SecondIngredientPortion : CustomItem
    {
        public override ItemCategory ItemCategory => ItemCategory.Generic;
        public override ItemStorage ItemStorageFlags => ItemStorage.Small;

        public override void OnRegister(Item gameDataObject)
        {
            Main.LogInfo($"Registered internal duplicate-ingredient alias: name={UniqueNameID}, id={gameDataObject.ID}.");
        }
    }

    internal sealed class SecondFlourPortion : SecondIngredientPortion
    {
        public override string UniqueNameID => "Cannizzo Second Flour Portion";
        public override GameObject Prefab => PrefabFactory.SecondFlourPortion;
    }

    internal sealed class SecondButterPortion : SecondIngredientPortion
    {
        public override string UniqueNameID => "Cannizzo Second Butter Portion";
        public override GameObject Prefab => PrefabFactory.SecondButterPortion;
    }

    internal sealed class SecondHeavyCreamPortion : SecondIngredientPortion
    {
        public override string UniqueNameID => "Cannizzo Second Heavy Cream Portion";
        public override GameObject Prefab => PrefabFactory.SecondHeavyCreamPortion;
    }
}
