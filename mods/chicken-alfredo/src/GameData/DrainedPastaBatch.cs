using KitchenData;
using KitchenLib.Customs;
using UnityEngine;

namespace KitchenChickenAlfredo
{
    internal sealed class DrainedPastaBatch : CustomItem
    {
        public override string UniqueNameID => "Cannizzo Half Double Pasta Batch";
        public override GameObject Prefab => PrefabFactory.DrainedPastaBatch;
        public override ItemCategory ItemCategory => ItemCategory.Generic;
        public override ItemStorage ItemStorageFlags => ItemStorage.Small;

        public override void OnRegister(Item gameDataObject)
        {
            PrefabFactory.RefreshDrainedPastaBatchMaterials(Prefab);
            Main.LogInfo($"Half double-pasta batch registered: item={gameDataObject.ID}, prefab={gameDataObject.Prefab?.name ?? "null"}.");
        }
    }
}
