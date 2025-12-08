// Assets/Scripts/Chest/ChestInteractionPopup.cs
using UnityEngine;
using TMPro;

namespace ChestSystem.Chests
{
    public class ChestInteractionPopup : MonoBehaviour
    {
        [Header("UI References")]
        [SerializeField] private GameObject popupPanel;
        [SerializeField] private TextMeshProUGUI chestNameText;

        public void ShowPopup(ChestScriptableObject chestData)
        {
            chestNameText.text = $"Unlock {chestData.chestName}?";
            popupPanel.SetActive(true);
        }

        public void HidePopup()
        {
            popupPanel.SetActive(false);
        }
    }
}
