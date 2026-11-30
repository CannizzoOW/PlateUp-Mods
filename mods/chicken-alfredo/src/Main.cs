using System.Reflection;
using KitchenLib;
using KitchenLib.Event;
using KitchenMods;
using UnityEngine;

namespace KitchenChickenAlfredo
{
    public sealed class Main : BaseMod
    {
        public const string MOD_GUID = "Cannizzo.PlateUp.ChickenAlfredo";
        public const string MOD_NAME = "Chicken Alfredo";
        public const string MOD_AUTHOR = "Cannizzo";
        public const string MOD_VERSION = "0.7.3";
        public const string GAME_VERSION = ">=1.1.3";

        public Main()
            : base(MOD_GUID, MOD_NAME, MOD_AUTHOR, MOD_VERSION, GAME_VERSION, Assembly.GetExecutingAssembly())
        {
        }

        protected override void OnInitialise()
        {
            LogInfo($"{MOD_NAME} v{MOD_VERSION} initialised.");
            CookedDoublePastaPot.LogVanillaDrainDefinition();
        }

        protected override void OnPostActivate(Mod mod)
        {
            AddGameDataObject<SecondFlourPortion>();
            AddGameDataObject<SecondButterPortion>();
            AddGameDataObject<SecondHeavyCreamPortion>();
            AddGameDataObject<CookedRouxPot>();
            AddGameDataObject<CookedRouxCreamPot>();
            AddGameDataObject<UncookedRouxPot>();
            AddGameDataObject<CookedDoubleRouxPot>();
            AddGameDataObject<CookedDoubleRouxCreamPot>();
            AddGameDataObject<UnfinishedDoubleRouxCreamPot>();
            AddGameDataObject<ReadyDoubleRouxPot>();
            AddGameDataObject<CookedWhiteSaucePot>();
            AddGameDataObject<UncookedWhiteSaucePot>();
            AddGameDataObject<CookedDoubleWhiteSaucePot>();
            AddGameDataObject<ReadyDoubleWhiteSaucePot>();
            AddGameDataObject<DrainedPastaBatch>();
            AddGameDataObject<DrainedDoublePastaPot>();
            AddGameDataObject<CookedDoublePastaPot>();
            AddGameDataObject<UncookedDoublePastaPot>();
            AddGameDataObject<ChickenAlfredoSoup>();
            AddGameDataObject<CookedChickenAlfredoPot>();
            AddGameDataObject<CookedDoubleChickenAlfredoPot>();
            AddGameDataObject<ReadyChickenAlfredoPot>();
            AddGameDataObject<ReadyDoubleChickenAlfredoPot>();
            AddGameDataObject<UncookedChickenAlfredoPot>();
            AddGameDataObject<UncookedDoubleChickenAlfredoPot>();
            AddGameDataObject<ChickenAlfredoDish>();

            Events.BuildGameDataEvent += (_, _) => DoubleIngredientMergePatch.Configure();
            LogInfo("Registered Chicken Alfredo Soup, double-pasta cooking and draining, both white-sauce routes, duplicate-ingredient aliases, and pot recipes.");
        }

        internal static void LogInfo(string message)
        {
            Debug.Log($"[{MOD_NAME}] {message}");
        }

        internal static void LogWarning(string message)
        {
            Debug.LogWarning($"[{MOD_NAME}] {message}");
        }
    }
}
