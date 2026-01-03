// Assets/Scripts/Chest/ChestSystemManager.cs
using UnityEngine;
using System.Collections.Generic;
using ChestSystem.Services; // Import the new namespace
using ChestSystem.Chests.Commands;
using ChestSystem.Patterns.Command;    
namespace ChestSystem.Chests
{
    public class ChestSystemManager : MonoBehaviour
    {
        [Header("Chest Slots")]
        [SerializeField] private List<ChestSlot> chestSlots;
        [SerializeField] private ChestSlot chestSlotPrefab; // The blueprint for a new slot
        [SerializeField] private Transform slotsContainer;  // The UI parent (Content object)

        [Header("Available Chests")]
        [SerializeField] private List<ChestScriptableObject> availableChests;
    
        [Header("UI")]
        [SerializeField] private ChestInteractionPopup chestPopup;
        [SerializeField] private ChestSlotsFullPopup slotsFullPopup;
        [SerializeField] private ChestBusyPopup chestBusyPopup;
        [SerializeField] private ChestInsufficientGemsPopup insufficientGemsPopup;
        [SerializeField] private ChestRewardPopup rewardPopup;
        [SerializeField] private GameObject undoPopup; // Reference to your new Undo UI Panel

        [Header("Testing")]
        [SerializeField] private bool addChestOnStart = true;
        private ICommand _lastCommand; // History buffer (Size 1 for now)

        private ChestSlot _selectedChestSlot;
        
        // Temporary storage for rewards while the popup is open
        private int _pendingCoins;
        private int _pendingGems;
        private void Start()
        {
            foreach (ChestSlot slot in chestSlots)
            {
                if (slot != null)
                {
                    slot.OnChestSelected += OnChestSlotSelected;
                    slot.OnChestTimerFinished += OnChestTimerFinished;
                }
            }

            // Safety Check: Only subscribe if the reference exists
            if (chestPopup != null)
            {
                chestPopup.OnStartTimerRequested += OnStartTimerRequested;
                chestPopup.OnUnlockWithGemsRequested += OnUnlockWithGemsRequested;
                chestPopup.OnCloseRequested += OnPopupCloseRequested;
                chestPopup.HidePopup();
            }

            if (slotsFullPopup != null)
            {
                slotsFullPopup.OnAddSlotsRequested += OnAddSlotsRequested;
                // Changed from lambda to named method for proper unsubscription
                slotsFullPopup.OnSlotsFullPopupClose += OnSlotsFullPopupClose;
                slotsFullPopup.HidePopup();
            }

            if (chestBusyPopup != null)
            {
                // Changed from lambda to named method for proper unsubscription
                chestBusyPopup.OnBusyPopupClose += OnBusyPopupClose;
                chestBusyPopup.HidePopup();
            }
            
            if (insufficientGemsPopup != null)
            {
                // Changed from lambda to named method for proper unsubscription
                insufficientGemsPopup.OnCloseRequested += OnInsufficientGemsPopupClose;
                insufficientGemsPopup.HidePopup();
            }
            
            if (rewardPopup != null)
            {
                rewardPopup.OnCollectRequested += OnRewardCollected;
                rewardPopup.Hide();
            }

            if (undoPopup != null) undoPopup.SetActive(false);

            if (addChestOnStart)
            {
                AddChest();
            }
            
        }

        // CLEANUP: When this object is destroyed (e.g., scene change), we MUST unsubscribe from events.
        // If we don't, the other objects (like ChestSlots) will still try to call methods on this destroyed Manager, causing errors.
        private void OnDestroy()
        {
            foreach (ChestSlot slot in chestSlots)
            {
                if (slot != null)
                {
                    slot.OnChestSelected -= OnChestSlotSelected;
                    slot.OnChestTimerFinished -= OnChestTimerFinished;
                }
            }

            if (chestPopup != null)
            {
                chestPopup.OnStartTimerRequested -= OnStartTimerRequested;
                chestPopup.OnUnlockWithGemsRequested -= OnUnlockWithGemsRequested;
                chestPopup.OnCloseRequested -= OnPopupCloseRequested;
            }

            if (slotsFullPopup != null)
            {
                slotsFullPopup.OnAddSlotsRequested -= OnAddSlotsRequested;
                // Now we can properly unsubscribe!
                slotsFullPopup.OnSlotsFullPopupClose -= OnSlotsFullPopupClose;
            }
            
            if (chestBusyPopup != null)
            {
                chestBusyPopup.OnBusyPopupClose -= OnBusyPopupClose;
            }

            if (insufficientGemsPopup != null)
            {
                insufficientGemsPopup.OnCloseRequested -= OnInsufficientGemsPopupClose;
            }
            
            if (rewardPopup != null)
            {
                rewardPopup.OnCollectRequested -= OnRewardCollected;
            }
        }

        public void AddChest()
        {
            ChestSlot emptySlot = chestSlots.Find(slot => !slot.IsOccupied);

            if (emptySlot == null)
            {
                slotsFullPopup.ShowPopup();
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
            
            slotsFullPopup.HidePopup();
            Debug.Log("Expanded Chest Slots by 2!");
        }

        private void OnChestSlotSelected(ChestSlot chestSlot)
        {
            _selectedChestSlot = chestSlot;

            if (_selectedChestSlot.CurrentState == ChestState.Unlocked)
            {
                CollectRewards(_selectedChestSlot);
                // CRITICAL: Once rewards are collected, you cannot Undo  unlock!
                // This prevents the "Infinite Money" exploit.
                _lastCommand = null; 
                 
                if (undoPopup != null) undoPopup.SetActive(false);
            }
            else
            {
                //chestPopup.ShowPopup(_selectedChestSlot.ChestData);
                int gemCost = CalculateGemCost(_selectedChestSlot);
                chestPopup.ShowPopup(_selectedChestSlot.ChestData, gemCost, _selectedChestSlot.CurrentState);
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
                Debug.Log("Another chest is already unlocking!");
                chestPopup.HidePopup(); // Close the interaction menu
                chestBusyPopup.ShowPopup(); // Show the warning
                return;
            }

            _selectedChestSlot.StartUnlocking();
            chestPopup.HidePopup();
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
                 
                if (undoPopup != null) undoPopup.SetActive(true);
                chestPopup.HidePopup();
            }
            else
            {
                int currentGems = CurrencyService.Instance.Gems;
                int missingGems = cost - currentGems;
                
                chestPopup.HidePopup();
                if (insufficientGemsPopup != null)
                {
                    insufficientGemsPopup.ShowPopup(missingGems);
                }
            }
        }
        
        // Call this method from a UI Button
        public void UndoLastAction()
        {
            if (_lastCommand != null)
            {
                _lastCommand.Undo();
                _lastCommand = null; // Clear history after undoing
                if (undoPopup != null) undoPopup.SetActive(false);
            }

        }

        private void OnPopupCloseRequested()
        {
            chestPopup.HidePopup();
        }

        // New named handler methods for popups
        private void OnSlotsFullPopupClose()
        {
            slotsFullPopup.HidePopup();
        }

        private void OnBusyPopupClose()
        {
            chestBusyPopup.HidePopup();
        }

        private void OnInsufficientGemsPopupClose()
        {
            insufficientGemsPopup.HidePopup();
        }

        private void CollectRewards(ChestSlot slot)
        {
            // 1. Calculate the rewards
            _pendingCoins = Random.Range(slot.ChestData.MinCoins, slot.ChestData.MaxCoins + 1);
            _pendingGems = Random.Range(slot.ChestData.MinGems, slot.ChestData.MaxGems + 1);
            
            // 2. Show the visual popup (Don't give money yet!)
            rewardPopup.Show(_pendingCoins, _pendingGems);
        }

        private void OnRewardCollected()
        {
            // 3. Player clicked "Collect" - Now we deposit the money
            CurrencyService.Instance.AddCoins(_pendingCoins);
            CurrencyService.Instance.AddGems(_pendingGems);

            rewardPopup.Hide(); 
            _selectedChestSlot.ClearSlot();
        }

        private void OnChestTimerFinished(ChestSlot slot)
        {
            // If the popup is currently open for THIS chest, close it immediately.
            if (_selectedChestSlot == slot)
            {
                chestPopup.HidePopup();
            }
        }
    }
}
