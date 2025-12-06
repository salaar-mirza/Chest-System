// Assets/Scripts/Chest/ChestSlot.cs

using UnityEngine;
using UnityEngine.UI;
using TMPro;
    
namespace ChestSystem.Chests
{
    public class ChestSlot : MonoBehaviour
    {
        [Header("UI References")]
        [SerializeField] private Image chestIconImage;
        [SerializeField] private TextMeshProUGUI chestNameText;
    
        private ChestScriptableObject chestData;

        public bool IsOccupied => chestData != null;
    
        public void SetChest(ChestScriptableObject newChest)
        {
            chestData = newChest;
            UpdateView();
        }
    
        private void UpdateView()
        {
            if (chestData != null)
            {
                chestIconImage.sprite = chestData.ChestIcon;
                chestNameText.text = chestData.ChestName;
                chestIconImage.enabled = true;
                chestNameText.enabled = true;
            }
            else
            {
                // Slot is empty
                chestIconImage.enabled = false;
                chestNameText.enabled = false;
            }
        }
    }
}
