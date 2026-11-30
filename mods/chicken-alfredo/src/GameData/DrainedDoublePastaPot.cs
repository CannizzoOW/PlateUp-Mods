using System.Collections.Generic;
using KitchenData;
using KitchenLib.Customs;
using UnityEngine;

namespace KitchenChickenAlfredo
{
    internal sealed class DrainedDoublePastaPot : CustomItem
    {
        public override string UniqueNameID => "Cannizzo Drained Double Pasta Pot";
        public override GameObject Prefab => PrefabFactory.DrainedDoublePastaPot;
        public override ItemCategory ItemCategory => ItemCategory.Generic;
        public override ItemStorage ItemStorageFlags => ItemStorage.Small;
        public override Item DisposesTo => Refs.Pot;
        public override bool AllowSplitMerging => true;
        public override float SplitSpeed => 0.65f;
        public override int SplitCount => 4;
        public override Item SplitSubItem => Refs.PastaPortion;
        public override List<Item> SplitDepletedItems => new() { Refs.Pot };
        public override bool PreventExplicitSplit => false;

        public override void OnRegister(Item gameDataObject)
        {
            PrefabFactory.RefreshDrainedDoublePastaPotMaterials(Prefab);
            Main.LogInfo($"Drained double pasta registered with {gameDataObject.SplitCount} vanilla cooked-pasta portions; subItem={gameDataObject.SplitSubItem?.ID}, depletedTo={Refs.Pot.ID}, omnidirectionalMergeSplit={gameDataObject.AllowSplitMerging}.");
        }
    }
}
