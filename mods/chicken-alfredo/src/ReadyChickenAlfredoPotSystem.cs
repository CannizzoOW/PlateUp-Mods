using Kitchen;
using KitchenMods;
using Unity.Collections;
using Unity.Entities;

namespace KitchenChickenAlfredo
{
    public sealed class ReadyChickenAlfredoPotSystem : GameSystemBase, IModSystem
    {
        private EntityQuery _items;
        private float _nextScanTime;
        private int _incompletePot;
        private int _readyPot;
        private int _incompleteDoublePot;
        private int _readyDoublePot;
        private int _incompleteDoubleWhiteSauce;
        private int _readyDoubleWhiteSauce;
        private int _incompleteDoubleRoux;
        private int _readyDoubleRoux;
        private int _unfinishedDoubleRouxCream;
        private int _cookedDoubleRouxCream;
        private int _whiteSauce;
        private int _rouxCreamSauce;
        private int _flour;
        private int _butter;
        private int _cream;
        private int _secondFlour;
        private int _secondButter;
        private int _secondCream;
        private int _water;
        private int _pastaBatch;
        private int _vanillaPastaPortion;
        private int _garlic;
        private int _onion;
        private int _chicken;

        protected override void Initialise()
        {
            base.Initialise();
            _items = GetEntityQuery(typeof(CItem));
            _items.SetChangedVersionFilter(typeof(CItem));
            _incompletePot = Refs.UncookedChickenAlfredoPot.ID;
            _readyPot = Refs.ReadyChickenAlfredoPot.ID;
            _incompleteDoublePot = Refs.UncookedDoubleChickenAlfredoPot.ID;
            _readyDoublePot = Refs.ReadyDoubleChickenAlfredoPot.ID;
            _incompleteDoubleWhiteSauce = Refs.UncookedWhiteSaucePot.ID;
            _readyDoubleWhiteSauce = Refs.ReadyDoubleWhiteSaucePot.ID;
            _incompleteDoubleRoux = Refs.UncookedRouxPot.ID;
            _readyDoubleRoux = Refs.ReadyDoubleRouxPot.ID;
            _unfinishedDoubleRouxCream = Refs.UnfinishedDoubleRouxCreamPot.ID;
            _cookedDoubleRouxCream = Refs.CookedDoubleRouxCreamPot.ID;
            _whiteSauce = Refs.CookedWhiteSaucePot.ID;
            _rouxCreamSauce = Refs.CookedRouxCreamPot.ID;
            _flour = Refs.Flour.ID;
            _butter = Refs.ButterPortion.ID;
            _cream = Refs.HeavyCreamPortion.ID;
            _secondFlour = Refs.SecondFlourPortion.ID;
            _secondButter = Refs.SecondButterPortion.ID;
            _secondCream = Refs.SecondHeavyCreamPortion.ID;
            _water = Refs.Water.ID;
            _pastaBatch = Refs.DrainedPastaBatch.ID;
            _vanillaPastaPortion = Refs.PastaPortion.ID;
            _garlic = Refs.MincedGarlic.ID;
            _onion = Refs.ChoppedOnion.ID;
            _chicken = Refs.ShreddedChicken.ID;
            Main.LogInfo("Ready-pot detector initialised for every PlateUp scene with an ECS change filter; complete soup pots receive PlateUp's normal Cook process.");
        }

        protected override void OnUpdate()
        {
            if (UnityEngine.Time.time < _nextScanTime)
            {
                return;
            }

            _nextScanTime = UnityEngine.Time.time + 0.1f;
            using NativeArray<Entity> entities = _items.ToEntityArray(Allocator.Temp);
            foreach (Entity entity in entities)
            {
                if (EntityManager.HasComponent<CChangeItemType>(entity))
                {
                    continue;
                }

                CItem item = EntityManager.GetComponentData<CItem>(entity);
                int target = 0;
                if (item.ID == _incompletePot && IsComplete(item))
                {
                    target = _readyPot;
                }
                else if (item.ID == _incompleteDoublePot && IsCompleteDouble(item))
                {
                    target = _readyDoublePot;
                }
                else if (item.ID == _incompleteDoubleWhiteSauce && IsCompleteDoubleWhiteSauce(item))
                {
                    target = _readyDoubleWhiteSauce;
                }
                else if (item.ID == _incompleteDoubleRoux && IsCompleteDoubleRoux(item))
                {
                    target = _readyDoubleRoux;
                }
                else if (item.ID == _unfinishedDoubleRouxCream && CountEither(item, _cream, _secondCream) == 2)
                {
                    target = _cookedDoubleRouxCream;
                }

                if (target == 0)
                {
                    continue;
                }

                EntityManager.AddComponentData(entity, new CChangeItemType
                {
                    NewID = target,
                    CollapseComponents = false,
                    ApplyProcessToComponents = 0,
                    MakeSelfSplittable = false
                });
                Main.LogInfo($"Recipe item changed to its complete stage: entity={entity.Index}:{entity.Version}, sourceItem={item.ID}, newItem={target}.");
            }
        }

        private bool IsComplete(CItem item)
        {
            bool hasSauce = item.Items.Contains(_whiteSauce) || item.Items.Contains(_rouxCreamSauce);
            bool hasPasta = item.Items.Contains(_pastaBatch) || item.Items.Contains(_vanillaPastaPortion);

            return hasSauce &&
                   item.Items.Contains(_water) &&
                   hasPasta &&
                   item.Items.Contains(_garlic) &&
                   item.Items.Contains(_onion) &&
                   item.Items.Contains(_chicken);
        }

        private bool IsCompleteDouble(CItem item)
        {
            int sauceCount = Count(item, Refs.CookedDoubleWhiteSaucePot.ID) + Count(item, Refs.CookedDoubleRouxCreamPot.ID);
            int pastaCount = Count(item, _pastaBatch) + Count(item, _vanillaPastaPortion);

            return sauceCount == 1 &&
                   pastaCount == 2 &&
                   Count(item, _water) == 2 &&
                   Count(item, _garlic) == 2 &&
                   Count(item, _onion) == 2 &&
                   Count(item, _chicken) == 2;
        }

        private bool IsCompleteDoubleWhiteSauce(CItem item)
        {
            return CountEither(item, _flour, _secondFlour) == 2 &&
                   CountEither(item, _butter, _secondButter) == 2 &&
                   CountEither(item, _cream, _secondCream) == 2;
        }

        private bool IsCompleteDoubleRoux(CItem item)
        {
            return CountEither(item, _butter, _secondButter) == 2 &&
                   CountEither(item, _flour, _secondFlour) == 2;
        }

        private static int CountEither(CItem item, int firstID, int secondID)
        {
            return Count(item, firstID) + Count(item, secondID);
        }

        private static int Count(CItem item, int itemID)
        {
            int count = 0;
            for (int index = 0; index < item.Items.Count; index++)
            {
                if (item.Items[index] == itemID)
                {
                    count++;
                }
            }

            return count;
        }
    }
}
