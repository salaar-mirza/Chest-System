// Assets/Scripts/Chest/ChestSystemManager.cs
using UnityEngine;
using System.Collections.Generic;
    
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
            chestPopup.ShowPopup(_selectedChestSlot.ChestData);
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

        private void OnPopupCloseRequested()
        {
            chestPopup.HidePopup();
        }
    }
}
