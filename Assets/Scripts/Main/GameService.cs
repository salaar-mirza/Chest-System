using UnityEngine;
using ChestSystem.Utilities;
using ChestSystem.Events;
using ChestSystem.UI;
using ChestSystem.Services;

namespace ChestSystem.Main
{
    public class GameService : GenericMonoSingleton<GameService>
    {
        // The central hub for all events
        public EventService EventService { get; private set; }
        [field: SerializeField] public UIService UIService { get; private set; }
        [field: SerializeField] public CurrencyService CurrencyService { get; private set; }
        [field: SerializeField] public SoundService SoundService { get; private set; }

        protected override void Awake()
        {
            base.Awake();
            
            // Initialize Services
            EventService = new EventService();
        }
    }
}