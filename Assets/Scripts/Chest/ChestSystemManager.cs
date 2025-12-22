// Assets/Scripts/Chest/ChestSystemManager.cs
using UnityEngine;
using System.Collections.Generic;
using ChestSystem.Services; // Import the new namespace
    
namespace ChestSystem.Chests
{
    public class ChestSystemManager : MonoBehaviour
    {
        [Header("Chest Slots")]
        [SerializeField] private List<ChestSlot> chestSlots;

        [Header("Available Chests")]
        [SerializeField] private List<ChestScriptableObject> availableChests;
    
        [Header("UI")]
        [SerializeField] private ChestInteractionPopup chestPopup;

        [Header("Testing")]
        [SerializeField] private bool addChestOnStart = true;

        private ChestSlot _selectedChestSlot;

        private void Start()
        {
            foreach (ChestSlot slot in chestSlots)
            {
                slot.OnChestSelected += OnChestSlotSelected;
            }

            chestPopup.OnStartTimerRequested += OnStartTimerRequested;
            chestPopup.OnUnlockWithGemsRequested += OnUnlockWithGemsRequested;
            chestPopup.OnCloseRequested += OnPopupCloseRequested;

            chestPopup.HidePopup();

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
                Debug.Log("All chest slots are full!");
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

        private void OnChestSlotSelected(ChestSlot chestSlot)
        {
            _selectedChestSlot = chestSlot;

            if (_selectedChestSlot.CurrentState == ChestState.Unlocked)
            {
                CollectRewards(_selectedChestSlot);
            }
            else
            {
                //chestPopup.ShowPopup(_selectedChestSlot.ChestData);
                int gemCost = CalculateGemCost(_selectedChestSlot);
                chestPopup.ShowPopup(_selectedChestSlot.ChestData, gemCost);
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
                CurrencyService.Instance.DeductGems(cost);
                _selectedChestSlot.ChestTimerFinished(); // Instantly finish it!
                chestPopup.HidePopup();
            }
            else
            {
                Debug.Log("Not enough gems!");
                // Later, we will replace this with a "Not Enough Gems" popup.
            }
        }
        

        private void OnPopupCloseRequested()
        {
            chestPopup.HidePopup();
        }

        private void CollectRewards(ChestSlot slot)
        {
            int coins = Random.Range(slot.ChestData.MinCoins, slot.ChestData.MaxCoins + 1);
            int gems = Random.Range(slot.ChestData.MinGems, slot.ChestData.MaxGems + 1);

            // DEPOSIT INTO BANK
            CurrencyService.Instance.AddCoins(coins);
            CurrencyService.Instance.AddGems(gems);
            
            Debug.Log($"Rewards Collected! Bank Total -> Coins: {CurrencyService.Instance.Coins}, Gems: {CurrencyService.Instance.Gems}");

            // Clear the slot so it can be used again
            slot.ClearSlot();
        }
    }
}
