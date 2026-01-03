// Assets/Scripts/Services/ChestService.cs
using UnityEngine;
using System.Collections.Generic;
using ChestSystem.Services;
using ChestSystem.Patterns.Command;
using ChestSystem.Chests.Commands;
using ChestSystem.Main;
using ChestSystem.Chests;

namespace ChestSystem.Services
{
    public class ChestService : MonoBehaviour
    {
        [Header("Chest Slots")]
        [SerializeField] private List<ChestSlot> chestSlots;
        [SerializeField] private ChestSlot chestSlotPrefab; // The blueprint for a new slot
        [SerializeField] private Transform slotsContainer;  // The UI parent (Content object)

        [Header("Available Chests")]
        [SerializeField] private List<ChestScriptableObject> availableChests;

        [Header("Testing")]
        [SerializeField] private bool addChestOnStart = true;

        private ChestSlot _selectedChestSlot;
        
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

            foreach (ChestSlot slot in chestSlots)
            {
                if (slot != null)
                {
                    slot.OnChestSelected += OnChestSlotSelected;
                    slot.OnChestTimerFinished += OnChestTimerFinished;
                }
            }

            if (addChestOnStart)
            {
                AddChest();
            }
        }

        public void AddChest()
        {
            ChestSlot emptySlot = chestSlots.Find(slot => !slot.IsOccupied);

            if (emptySlot == null)
            {
                GameService.Instance.EventService.OnSlotsFullRequested.InvokeEvent();
                return;
            }

            if (availableChests.Count > 0)
            {
                ChestScriptableObject randomChest = availableChests[Random.Range(0, availableChests.Count)];
                emptySlot.SetChest(randomChest);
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
                ChestSlot newSlot = Instantiate(chestSlotPrefab, slotsContainer);
                newSlot.OnChestSelected += OnChestSlotSelected; // Don't forget to wire up the event!
                newSlot.OnChestTimerFinished += OnChestTimerFinished;
                chestSlots.Add(newSlot);
            }
            
            Debug.Log("Expanded Chest Slots by 2!");
        }

        private void OnChestSlotSelected(ChestSlot chestSlot)
        {
            _selectedChestSlot = chestSlot;

            if (_selectedChestSlot.CurrentState == ChestState.Unlocked)
            {
                CollectRewards(_selectedChestSlot);
            }
            else
            {
                int gemCost = CalculateGemCost(_selectedChestSlot);
                GameService.Instance.EventService.OnChestInteractionRequested.InvokeEvent(_selectedChestSlot, gemCost);
            }
        }

        private int CalculateGemCost(ChestSlot slot)
        {
            if (slot.CurrentState != ChestState.Unlocking)
                return 0; // Or a default cost for a locked chest

            float remainingMinutes = slot.UnlockTimeRemaining / 60f;
            return Mathf.CeilToInt(remainingMinutes / 10f);
        }

        private void OnStartTimerRequested()
        {
            // Rule: Only one chest can be unlocking at a time
            bool isAnyChestUnlocking = chestSlots.Exists(slot => slot.CurrentState == ChestState.Unlocking);

            if (isAnyChestUnlocking)
            {
                GameService.Instance.EventService.OnChestBusyRequested.InvokeEvent();
                return;
            }

            // SAFETY CHECK: Prevent crash if button is clicked without a valid selection
            if (_selectedChestSlot == null)
            {
                GameService.Instance.UIService.HideInteractionPopup();
                return;
            }

            _selectedChestSlot.StartUnlocking();
            GameService.Instance.UIService.HideInteractionPopup();
        }

        private void OnUnlockWithGemsRequested()
        {
            int cost = CalculateGemCost(_selectedChestSlot);

            if (CurrencyService.Instance.HasEnoughGems(cost))
            {
                // COMMAND PATTERN EXECUTION
                var command = new InstantUnlockCommand(_selectedChestSlot, cost);
                command.Execute();
                 
                _lastCommand = command; // Store it for potential Undo
                 
                GameService.Instance.UIService.ToggleUndoPopup(true);
                GameService.Instance.UIService.HideInteractionPopup();
            }
            else
            {
                int currentGems = CurrencyService.Instance.Gems;
                int missingGems = cost - currentGems;
                
                GameService.Instance.UIService.HideInteractionPopup();
                GameService.Instance.EventService.OnInsufficientGemsRequested.InvokeEvent(missingGems);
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

        private void CollectRewards(ChestSlot slot)
        {
            // 1. Calculate the rewards
            _pendingCoins = Random.Range(slot.ChestData.MinCoins, slot.ChestData.MaxCoins + 1);
            _pendingGems = Random.Range(slot.ChestData.MinGems, slot.ChestData.MaxGems + 1);
            
            // 2. Show the visual popup (Don't give money yet!)
            GameService.Instance.EventService.OnRewardPopupRequested.InvokeEvent(_pendingCoins, _pendingGems);
            
            // CRITICAL: Once rewards are collected, you cannot Undo the unlock!
            // This prevents the "Infinite Money" exploit.
            _lastCommand = null; 
            GameService.Instance.UIService.ToggleUndoPopup(false);
        }

        private void OnRewardCollected()
        {
            // 3. Player clicked "Collect" - Now we deposit the money
            CurrencyService.Instance.AddCoins(_pendingCoins);
            CurrencyService.Instance.AddGems(_pendingGems);

            _selectedChestSlot.ClearSlot();
        }

        private void OnChestTimerFinished(ChestSlot slot)
        {
            // If the popup is currently open for THIS chest, close it immediately.
            if (_selectedChestSlot == slot)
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

            if (chestSlots != null)
            {
                foreach (ChestSlot slot in chestSlots)
                {
                    if (slot != null)
                    {
                        slot.OnChestSelected -= OnChestSlotSelected;
                        slot.OnChestTimerFinished -= OnChestTimerFinished;
                    }
                }
            }
        }
    }
}