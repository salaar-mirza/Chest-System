using ChestSystem.Chests; // Needed to reference ChestSlot (for now)

namespace ChestSystem.Events
{
    public class EventService
    {
        // UI Events
        public GameEventController<ChestSlot> OnChestSelected { get; private set; }
       public GameEventController<ChestSlot, int> OnChestInteractionRequested { get; private set; } // Slot, GemCost
        public GameEventController OnSlotsFullRequested { get; private set; }
        public GameEventController OnChestBusyRequested { get; private set; }
        public GameEventController<int> OnInsufficientGemsRequested { get; private set; }
        public GameEventController<int, int> OnRewardPopupRequested { get; private set; } // Coins, Gems
        
        // Logic Events
        public GameEventController<ChestSlot> OnChestTimerFinished { get; private set; }
        public GameEventController OnCurrencyUpdated { get; private set; }
        
        // Input Events (UI -> Logic)
        public GameEventController OnStartTimerCommand { get; private set; }
        public GameEventController OnUnlockWithGemsCommand { get; private set; }
        public GameEventController OnAddSlotsCommand { get; private set; }
        public GameEventController OnRewardCollectedCommand { get; private set; }
        public GameEventController OnUndoCommand { get; private set; }

        public EventService()
        {
            OnChestSelected = new GameEventController<ChestSlot>();
            OnChestInteractionRequested = new GameEventController<ChestSlot,int>();
            OnSlotsFullRequested = new GameEventController();
            OnChestBusyRequested = new GameEventController();
            OnInsufficientGemsRequested = new GameEventController<int>();
            OnRewardPopupRequested = new GameEventController<int, int>();
            
            OnChestTimerFinished = new GameEventController<ChestSlot>();
            OnCurrencyUpdated = new GameEventController();
            
            OnStartTimerCommand = new GameEventController();
            OnUnlockWithGemsCommand = new GameEventController();
            OnAddSlotsCommand = new GameEventController();
            OnRewardCollectedCommand = new GameEventController();
            OnUndoCommand = new GameEventController();
        }
    }
}