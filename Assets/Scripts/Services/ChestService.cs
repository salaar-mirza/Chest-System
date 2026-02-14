// Assets/Scripts/Services/ChestService.cs

using System;
using UnityEngine;
using System.Collections.Generic;
using ChestSystem.Services;
using ChestSystem.Patterns.Command;
using ChestSystem.Chest.Commands;
using ChestSystem.Main;
using ChestSystem.Chest;
using Random = UnityEngine.Random;

namespace ChestSystem.Services
{
    public class ChestService : MonoBehaviour
    {
        [Header("Chest Slots")]
        [SerializeField] private List<ChestSlotView> chestSlotViews;
        [SerializeField] private ChestSlotView chestSlotPrefab; // The blueprint for a new slot
        [SerializeField] private Transform slotsContainer;  // The UI parent (Content object)

        [Header("Available Chests")]
        [SerializeField] private List<ChestScriptableObject> availableChests;

        [Header("Testing")]
        [SerializeField] private bool addChestOnStart = true;
        
        private List<ChestSlotController> _controllers = new List<ChestSlotController>();
        private ChestSlotController selectedChestSlot;
        
        // Temporary storage for rewards while the popup is open
        private int _pendingCoins;
        private int _pendingGems;
        private ICommand _lastCommand; // History buffer (Size 1 for now)

        private void Start()
        {
            // Subscribe to Input Events (UI -> Logic)
            var events = GameService.Instance.EventService;
            events.OnStartTimerCommand.AddListener(OnStartTimerRequested);
            events.OnUnlockWithGemsCommand.AddListener(OnUnlockWithGemsRequested);
            events.OnAddSlotsCommand.AddListener(OnAddSlotsRequested);
            events.OnRewardCollectedCommand.AddListener(OnRewardCollected);
            events.OnUndoCommand.AddListener(UndoLastAction);
            // Initialize Controllers for existing views
            foreach (ChestSlotView view in chestSlotViews)
            {
                CreateController(view);
            }

            if (addChestOnStart)
            {
                AddChest();
            }
        }

        private void Update()
        {
            // UPDATE MANAGER PATTERN: One loop to rule them all
            float dt = Time.deltaTime;
            foreach (var controller in _controllers)
            {
                controller.Tick(dt);
            }
        }

        private void CreateController(ChestSlotView view)
        {
            if(view ==null) return;

            var controller = new ChestSlotController(view);
            controller.OnChestSelected += OnChestSlotSelected;
            controller.OnChestTimerFinished += OnChestTimerFinished;
            _controllers.Add(controller);
        }

        public void AddChest()
        {
            ChestSlotController emptySlot = _controllers.Find(c => c.ChestData == null);

            if (emptySlot == null)
            {
                GameService.Instance.EventService.OnSlotsFullGlobalEvent.InvokeEvent();
                return;
            }

            if (availableChests.Count > 0)
            {
                ChestScriptableObject randomChest = availableChests[Random.Range(0, availableChests.Count)];
                emptySlot.SetChest(randomChest);
                GameService.Instance.EventService.OnChestAddedGlobalEvent.InvokeEvent();
            }
            else
            {
                Debug.LogWarning("No available chests to add!");
            }
        }

        private void OnAddSlotsRequested()
        {
            // Add 2 new slots
            for (int i = 0; i < 2; i++)
            {
                ChestSlotView newView = Instantiate(chestSlotPrefab, slotsContainer);
                CreateController(newView);
                chestSlotViews.Add(newView);
            }
            
            Debug.Log("Expanded Chest Slots by 2!");
        }

        private void OnChestSlotSelected(ChestSlotController chestSlot)
        {
            selectedChestSlot = chestSlot;

            if (selectedChestSlot.CurrentState == ChestState.Unlocked)
            {
                CollectRewards(selectedChestSlot);
            }
            else
            {
                int gemCost = CalculateGemCost(selectedChestSlot);
                GameService.Instance.EventService.OnChestInteractionGlobalEvent.InvokeEvent(selectedChestSlot, gemCost);
            }
        }

        private int CalculateGemCost(ChestSlotController slot)
        {
            if (slot.CurrentState != ChestState.Unlocking)
                return 0; // Or a default cost for a locked chest

            float remainingMinutes = slot.UnlockTimeRemaining / 60f;
            return Mathf.CeilToInt(remainingMinutes / 10f);
        }

        private void OnStartTimerRequested()
        {
            // Rule: Only one chest can be unlocking at a time
            bool isAnyChestUnlocking = _controllers.Exists(c => c.CurrentState == ChestState.Unlocking);

            if (isAnyChestUnlocking)
            {
                GameService.Instance.EventService.OnChestBusyGlobalEvent.InvokeEvent();
                return;
            }

            // SAFETY CHECK: Prevent crash if button is clicked without a valid selection
            if (selectedChestSlot == null)
            {
                GameService.Instance.UIService.HideInteractionPopup();
                return;
            }

            selectedChestSlot.StartUnlocking();
            GameService.Instance.UIService.HideInteractionPopup();
        }

        private void OnUnlockWithGemsRequested()
        {
            int cost = CalculateGemCost(selectedChestSlot);

            if (GameService.Instance.CurrencyService.HasEnoughGems(cost))
            {
                // COMMAND PATTERN EXECUTION
                var command = new InstantUnlockCommand(selectedChestSlot, cost);
                command.Execute();
                 
                _lastCommand = command; // Store it for potential Undo
                 
                GameService.Instance.UIService.ToggleUndoPopup(true);
                GameService.Instance.UIService.HideInteractionPopup();
            }
            else
            {
                int currentGems = GameService.Instance.CurrencyService.Gems;
                int missingGems = cost - currentGems;
                
                GameService.Instance.UIService.HideInteractionPopup();
                GameService.Instance.EventService.OnInsufficientGemsGlobalEvent.InvokeEvent(missingGems);
            }
        }
        
        private void UndoLastAction()
        {
            if (_lastCommand != null)
            {
                _lastCommand.Undo();
                _lastCommand = null; // Clear history after undoing
                GameService.Instance.UIService.ToggleUndoPopup(false);
            }
        }

        private void CollectRewards(ChestSlotController slot)
        {
            // 1. Calculate the rewards
            _pendingCoins = Random.Range(slot.ChestData.MinCoins, slot.ChestData.MaxCoins + 1);
            _pendingGems = Random.Range(slot.ChestData.MinGems, slot.ChestData.MaxGems + 1);
            
            // 2. Show the visual popup (Don't give money yet!)
            GameService.Instance.EventService.OnRewardPopupGlobalEvent.InvokeEvent(_pendingCoins, _pendingGems);
            
            // CRITICAL: Once rewards are collected, you cannot Undo the unlock!
            // This prevents the "Infinite Money" exploit.
            _lastCommand = null; 
            GameService.Instance.UIService.ToggleUndoPopup(false);
        }

        private void OnRewardCollected()
        {
            // 3. Player clicked "Collect" - Now we deposit the money
            GameService.Instance.CurrencyService.AddCoins(_pendingCoins);
            GameService.Instance.CurrencyService.AddGems(_pendingGems);

            selectedChestSlot.ClearSlot();
        }

        private void OnChestTimerFinished(ChestSlotController slot)
        {
            // If the popup is currently open for THIS chest, close it immediately.
            if (selectedChestSlot == slot)
            {
                GameService.Instance.UIService.HideInteractionPopup();
            }
        }

        private void OnDestroy()
        {
            // CLEANUP: Unsubscribe from events to prevent memory leaks
            if (GameService.HasInstance)
            {
                var events = GameService.Instance.EventService;
                events.OnStartTimerCommand.RemoveListener(OnStartTimerRequested);
                events.OnUnlockWithGemsCommand.RemoveListener(OnUnlockWithGemsRequested);
                events.OnAddSlotsCommand.RemoveListener(OnAddSlotsRequested);
                events.OnRewardCollectedCommand.RemoveListener(OnRewardCollected);
                events.OnUndoCommand.RemoveListener(UndoLastAction);
            }

            if (_controllers != null)
            {
                foreach (var controller  in _controllers)
                {
                    controller.OnChestSelected -= OnChestSlotSelected;
                    controller.OnChestTimerFinished -= OnChestTimerFinished;
                   
                }
            }
        }
    }
}