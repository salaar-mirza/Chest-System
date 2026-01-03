using ChestSystem.Chests; // Needed to reference ChestSlot (for now)

namespace ChestSystem.Events
{
    public class EventService
    {
        // UI Events
        public GameEventController<ChestSlot> OnChestSelected { get; private set; }
        public GameEventController<ChestSlot> OnChestInteractionRequested { get; private set; }
        public GameEventController OnSlotsFullRequested { get; private set; }
        public GameEventController OnChestBusyRequested { get; private set; }
        public GameEventController<int> OnInsufficientGemsRequested { get; private set; }
        public GameEventController<int, int> OnRewardPopupRequested { get; private set; } // Coins, Gems
        
        // Logic Events
        public GameEventController<ChestSlot> OnChestTimerFinished { get; private set; }
        public GameEventController OnCurrencyUpdated { get; private set; }

        public EventService()
        {
            OnChestSelected = new GameEventController<ChestSlot>();
            OnChestInteractionRequested = new GameEventController<ChestSlot>();
            OnSlotsFullRequested = new GameEventController();
            OnChestBusyRequested = new GameEventController();
            OnInsufficientGemsRequested = new GameEventController<int>();
            OnRewardPopupRequested = new GameEventController<int, int>();
            
            OnChestTimerFinished = new GameEventController<ChestSlot>();
            OnCurrencyUpdated = new GameEventController();
        }
    }
}