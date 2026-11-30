using KitchenData;
using KitchenLib.Customs;
using UnityEngine;

namespace KitchenChickenAlfredo
{
    internal sealed class CookedDoublePastaPot : CustomItem
    {
        public override string UniqueNameID => "Cannizzo Cooked Double Pasta Pot";
        public override GameObject Prefab => PrefabFactory.CookedDoublePastaPot;
        public override ItemCategory ItemCategory => ItemCategory.Generic;
        public override ItemStorage ItemStorageFlags => ItemStorage.None;
        public override Item DisposesTo => Refs.DrainedDoublePastaPot;
        public override bool IsSinkDisposable => true;

        public override void OnRegister(Item gameDataObject)
        {
            PrefabFactory.RefreshCookedDoublePastaPotMaterials(Prefab);
            Main.LogInfo($"Double pasta drain registered with vanilla sink disposal: sinkDisposable={gameDataObject.IsSinkDisposable}, result={gameDataObject.DisposesTo?.ID}.");
        }

        internal static void LogVanillaDrainDefinition()
        {
            try
            {
                Item cookedPasta = Refs.CookedPastaPot;
                Item drainedPasta = Refs.DrainedPastaPot;
                if (cookedPasta == null || drainedPasta == null)
                {
                    Main.LogWarning("Vanilla pasta drain diagnostics were unavailable after GameData initialisation.");
                    return;
                }

                Item customPasta = Refs.CookedDoublePastaPot;
                Main.LogInfo($"Vanilla pasta drain definition: cooked={cookedPasta.ID}, sinkDisposable={cookedPasta.IsSinkDisposable}, result={cookedPasta.DisposesTo?.ID}, expectedResult={drainedPasta.ID}, storage={cookedPasta.ItemStorageFlags}, category={cookedPasta.ItemCategory}, indisposable={cookedPasta.IsIndisposable}.");
                Main.LogInfo($"Custom pasta interaction definition: cooked={customPasta?.ID}, sinkDisposable={customPasta?.IsSinkDisposable}, result={customPasta?.DisposesTo?.ID}, storage={customPasta?.ItemStorageFlags}, category={customPasta?.ItemCategory}, indisposable={customPasta?.IsIndisposable}.");
            }
            catch (System.Exception exception)
            {
                Main.LogWarning($"Vanilla pasta drain diagnostics failed safely: {exception.GetType().Name}: {exception.Message}");
            }
        }
    }
}
