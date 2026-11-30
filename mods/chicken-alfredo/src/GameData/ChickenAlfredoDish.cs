using System.Collections.Generic;
using KitchenData;
using KitchenLib.Customs;
using KitchenLib.Utils;
using UnityEngine;

namespace KitchenChickenAlfredo
{
    internal sealed class ChickenAlfredoDish : CustomDish
    {
        public override string UniqueNameID => "Cannizzo Chicken Alfredo Dish";
        public override DishType Type => DishType.Base;
        public override GameObject DisplayPrefab => PrefabFactory.DishDisplay;
        public override GameObject IconPrefab => DisplayPrefab;
        public override DishCustomerChange CustomerMultiplier => DishCustomerChange.SmallDecrease;
        public override CardType CardType => CardType.Default;
        public override Unlock.RewardLevel ExpReward => Unlock.RewardLevel.Medium;
        public override UnlockGroup UnlockGroup => UnlockGroup.Dish;
        public override bool IsSpecificFranchiseTier => false;
        public override bool IsAvailableAsLobbyOption => true;
        public override bool DestroyAfterModUninstall => false;
        public override bool IsUnlockable => true;
        public override int Difficulty => 4;

        public override List<string> StartingNameSet => new()
        {
            "Alfredo's",
            "Cream of the Crop",
            "The Saucy Chicken",
            "Pasta La Vista",
            "Fettuccine Finish Line",
            "Cream and Conquer"
        };

        public override List<Dish.MenuItem> ResultingMenuItems => new()
        {
            new Dish.MenuItem
            {
                Item = Refs.ChickenAlfredoSoup,
                Phase = MenuPhase.Main,
                Weight = 1
            }
        };

        public override HashSet<Item> MinimumIngredients => new()
        {
            Refs.RawPasta,
            Refs.Water,
            Refs.Flour,
            Refs.Pot,
            Refs.RawChicken,
            Refs.RawGarlic,
            Refs.RawOnion,
            Refs.ButterBlock,
            Refs.HeavyCream
        };

        public override HashSet<Process> RequiredProcesses => new()
        {
            Refs.Cook,
            Refs.Chop,
            Refs.Clean
        };

        public override Dictionary<Locale, string> Recipe => new()
        {
            {
                Locale.English,
                "Make white sauce from butter, flour and heavy cream. Add one portion of cooked pasta to the sauce. Add water, shredded chicken, chopped onion and minced garlic."
            }
        };

        public override List<(Locale, UnlockInfo)> InfoList => new()
        {
            (
                Locale.English,
                LocalisationBuilder.NewBuilder<UnlockInfo>()
                    .SetName("Chicken Alfredo Soup")
                    .SetDescription("A thick, creamy chicken and pasta soup")
                    .SetFlavourText("Double the pasta, then split it between two soup pots")
            )
        };
    }
}
