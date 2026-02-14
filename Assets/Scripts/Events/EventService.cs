using ChestSystem.Chest; // Needed to reference ChestSlot (for now)

namespace ChestSystem.Events
{
    public class EventService
    {
        // UI Events
        public GameEventController<ChestSlotView> OnChestSelected { get; private set; }
        public GameEventController<ChestSlotController, int> OnChestInteractionGlobalEvent { get; private set; } // Slot, GemCost
        public GameEventController OnSlotsFullGlobalEvent { get; private set; }
        public GameEventController OnChestBusyGlobalEvent { get; private set; }
        public GameEventController<int> OnInsufficientGemsGlobalEvent { get; private set; }
        public GameEventController<int, int> OnRewardPopupGlobalEvent { get; private set; } // Coins, Gems
        
        // Logic Events
        public GameEventController<ChestSlotController> OnChestTimerFinished { get; private set; }
        public GameEventController OnCurrencyUpdated { get; private set; }
        public GameEventController OnChestAddedGlobalEvent { get; private set; }
        
        // Input Events (UI -> Logic)
        public GameEventController OnEnterHubCommand { get; private set; }
        public GameEventController OnStartTimerCommand { get; private set; }
        public GameEventController OnUnlockWithGemsCommand { get; private set; }
        public GameEventController OnAddSlotsCommand { get; private set; }
        public GameEventController OnRewardCollectedCommand { get; private set; }
        public GameEventController OnUndoCommand { get; private set; }

        public EventService()
        {
            OnChestSelected = new GameEventController<ChestSlotView>();
            OnChestInteractionGlobalEvent = new GameEventController<ChestSlotController,int>();
            OnSlotsFullGlobalEvent = new GameEventController();
            OnChestBusyGlobalEvent = new GameEventController();
            OnInsufficientGemsGlobalEvent = new GameEventController<int>();
            OnRewardPopupGlobalEvent = new GameEventController<int, int>();
            
            OnChestTimerFinished = new GameEventController<ChestSlotController>();
            OnCurrencyUpdated = new GameEventController();
            OnChestAddedGlobalEvent = new GameEventController();
            
            OnEnterHubCommand = new GameEventController();
            OnStartTimerCommand = new GameEventController();
            OnUnlockWithGemsCommand = new GameEventController();
            OnAddSlotsCommand = new GameEventController();
            OnRewardCollectedCommand = new GameEventController();
            OnUndoCommand = new GameEventController();
        }
    }
}