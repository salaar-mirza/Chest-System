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
    
        private ChestScriptableObject chestToDisplay;
    
        public void SetChest(ChestScriptableObject newChest)
        {
            chestToDisplay = newChest;
            UpdateView();
        }
    
        private void UpdateView()
        {
            if (chestToDisplay != null)
            {
                chestIconImage.sprite = chestToDisplay.ChestIcon;
                chestNameText.text = chestToDisplay.ChestName;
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

