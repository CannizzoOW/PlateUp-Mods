using IngredientLib.Ingredient.Items;
using KitchenData;
using KitchenLib.Utils;
using KLItemReferences = KitchenLib.References.ItemReferences;
using KLProcessReferences = KitchenLib.References.ProcessReferences;

namespace KitchenChickenAlfredo
{
    internal static class Refs
    {
        internal static Item Pot => (Item)GDOUtils.GetExistingGDO(KLItemReferences.Pot);
        internal static Item Water => (Item)GDOUtils.GetExistingGDO(KLItemReferences.Water);
        internal static Item Flour => (Item)GDOUtils.GetExistingGDO(KLItemReferences.Flour);
        internal static Process Cook => (Process)GDOUtils.GetExistingGDO(KLProcessReferences.Cook);
        internal static Process Chop => (Process)GDOUtils.GetExistingGDO(KLProcessReferences.Chop);
        internal static Process Clean => (Process)GDOUtils.GetExistingGDO(KLProcessReferences.Clean);

        internal static Item RawPasta => (Item)GDOUtils.GetExistingGDO(KLItemReferences.Spaghetti);
        internal static Item PastaPortion => (Item)GDOUtils.GetExistingGDO(KLItemReferences.SpaghettiPortion);
        internal static Item UncookedPastaPot => (Item)GDOUtils.GetExistingGDO(KLItemReferences.SpaghettiUncooked);
        internal static Item CookedPastaPot => (Item)GDOUtils.GetExistingGDO(KLItemReferences.SpaghettiCooked);
        internal static Item DrainedPastaPot => (Item)GDOUtils.GetExistingGDO(KLItemReferences.SpaghettiDrained);
        internal static Item RawOnion => (Item)GDOUtils.GetExistingGDO(KLItemReferences.Onion);
        internal static Item ChoppedOnion => (Item)GDOUtils.GetExistingGDO(KLItemReferences.OnionChopped);
        internal static Item RawChicken => GDOUtils.GetCastedGDO<Item, Chicken>();
        internal static Item ShreddedChicken => GDOUtils.GetCastedGDO<Item, ShreddedChicken>();
        internal static Item RawGarlic => GDOUtils.GetCastedGDO<Item, Garlic>();
        internal static Item MincedGarlic => GDOUtils.GetCastedGDO<Item, MincedGarlic>();
        internal static Item ButterBlock => GDOUtils.GetCastedGDO<Item, ButterBlock>();
        internal static Item ButterPortion => GDOUtils.GetCastedGDO<Item, Butter>();
        internal static Item HeavyCream => GDOUtils.GetCastedGDO<Item, WhippingCream>();
        internal static Item HeavyCreamPortion => GDOUtils.GetCastedGDO<Item, WhippingCreamIngredient>();
        internal static Item SecondFlourPortion => GDOUtils.GetCastedGDO<Item, KitchenChickenAlfredo.SecondFlourPortion>();
        internal static Item SecondButterPortion => GDOUtils.GetCastedGDO<Item, KitchenChickenAlfredo.SecondButterPortion>();
        internal static Item SecondHeavyCreamPortion => GDOUtils.GetCastedGDO<Item, KitchenChickenAlfredo.SecondHeavyCreamPortion>();

        internal static Item CookedRouxPot => GDOUtils.GetCastedGDO<Item, KitchenChickenAlfredo.CookedRouxPot>();
        internal static Item UncookedRouxPot => GDOUtils.GetCastedGDO<Item, KitchenChickenAlfredo.UncookedRouxPot>();
        internal static Item CookedRouxCreamPot => GDOUtils.GetCastedGDO<Item, KitchenChickenAlfredo.CookedRouxCreamPot>();
        internal static Item CookedWhiteSaucePot => GDOUtils.GetCastedGDO<Item, KitchenChickenAlfredo.CookedWhiteSaucePot>();
        internal static Item UncookedWhiteSaucePot => GDOUtils.GetCastedGDO<Item, KitchenChickenAlfredo.UncookedWhiteSaucePot>();
        internal static Item UncookedDoubleWhiteSaucePot => GDOUtils.GetCastedGDO<Item, KitchenChickenAlfredo.UncookedDoubleWhiteSaucePot>();
        internal static Item ReadyDoubleWhiteSaucePot => GDOUtils.GetCastedGDO<Item, KitchenChickenAlfredo.ReadyDoubleWhiteSaucePot>();
        internal static Item CookedDoubleWhiteSaucePot => GDOUtils.GetCastedGDO<Item, KitchenChickenAlfredo.CookedDoubleWhiteSaucePot>();
        internal static Item UncookedDoubleRouxPot => GDOUtils.GetCastedGDO<Item, KitchenChickenAlfredo.UncookedDoubleRouxPot>();
        internal static Item ReadyDoubleRouxPot => GDOUtils.GetCastedGDO<Item, KitchenChickenAlfredo.ReadyDoubleRouxPot>();
        internal static Item CookedDoubleRouxPot => GDOUtils.GetCastedGDO<Item, KitchenChickenAlfredo.CookedDoubleRouxPot>();
        internal static Item UnfinishedDoubleRouxCreamPot => GDOUtils.GetCastedGDO<Item, KitchenChickenAlfredo.UnfinishedDoubleRouxCreamPot>();
        internal static Item CookedDoubleRouxCreamPot => GDOUtils.GetCastedGDO<Item, KitchenChickenAlfredo.CookedDoubleRouxCreamPot>();
        internal static Item DrainedPastaBatch => GDOUtils.GetCastedGDO<Item, KitchenChickenAlfredo.DrainedPastaBatch>();
        internal static Item CookedDoublePastaPot => GDOUtils.GetCastedGDO<Item, KitchenChickenAlfredo.CookedDoublePastaPot>();
        internal static Item DrainedDoublePastaPot => GDOUtils.GetCastedGDO<Item, KitchenChickenAlfredo.DrainedDoublePastaPot>();
        internal static Item ChickenAlfredoSoup => GDOUtils.GetCastedGDO<Item, KitchenChickenAlfredo.ChickenAlfredoSoup>();
        internal static Item UncookedChickenAlfredoPot => GDOUtils.GetCastedGDO<Item, KitchenChickenAlfredo.UncookedChickenAlfredoPot>();
        internal static Item ReadyChickenAlfredoPot => GDOUtils.GetCastedGDO<Item, KitchenChickenAlfredo.ReadyChickenAlfredoPot>();
        internal static Item CookedChickenAlfredoPot => GDOUtils.GetCastedGDO<Item, KitchenChickenAlfredo.CookedChickenAlfredoPot>();
        internal static Item UncookedDoubleChickenAlfredoPot => GDOUtils.GetCastedGDO<Item, KitchenChickenAlfredo.UncookedDoubleChickenAlfredoPot>();
        internal static Item ReadyDoubleChickenAlfredoPot => GDOUtils.GetCastedGDO<Item, KitchenChickenAlfredo.ReadyDoubleChickenAlfredoPot>();
        internal static Item CookedDoubleChickenAlfredoPot => GDOUtils.GetCastedGDO<Item, KitchenChickenAlfredo.CookedDoubleChickenAlfredoPot>();
    }
}
