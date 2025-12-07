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
    
        [Header("Testing")]
        [SerializeField] private bool addChestOnStart = true;

        private void Start()
        {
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
    }
}