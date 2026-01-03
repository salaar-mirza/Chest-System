using ChestSystem.Chests; // Needed to reference ChestSlot (for now)

namespace ChestSystem.Events
{
    public class EventService
    {
        // UI Events
        public GameEventController<ChestSlot> OnChestSelected { get; private set; }
        
        // Logic Events
        public GameEventController<ChestSlot> OnChestTimerFinished { get; private set; }
        public GameEventController OnCurrencyUpdated { get; private set; }

        public EventService()
        {
            OnChestSelected = new GameEventController<ChestSlot>();
            OnChestTimerFinished = new GameEventController<ChestSlot>();
            OnCurrencyUpdated = new GameEventController();
        }
    }
}