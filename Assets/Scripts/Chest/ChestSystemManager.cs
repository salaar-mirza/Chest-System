// Assets/Scripts/Chest/ChestSystemManager.cs
using UnityEngine;
    
namespace ChestSystem.Chests
{
    public class ChestSystemManager : MonoBehaviour
    {
        [SerializeField] private ChestSlot chestSlot; // Drag the slot from the scene here
        [SerializeField] private ChestScriptableObject testChestSO; // Drag SilverChest.asset here
    
        void Start()
        {
            chestSlot.SetChest(testChestSO);
        }
    }
}