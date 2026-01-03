// Assets/Scripts/Chest/ChestInsufficientGemsPopup.cs
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;

namespace ChestSystem.Chests
{
    public class ChestInsufficientGemsPopup : MonoBehaviour
    {
        [SerializeField] private GameObject popupPanel;
        [SerializeField] private TextMeshProUGUI infoText;
        [SerializeField] private Button closeButton;

        public event Action OnCloseRequested;

        private void Awake()
        {
            closeButton.onClick.AddListener(CloseClicked);
        }

        // CLEANUP: Remove listener on destroy
        private void OnDestroy()
        {
            if (closeButton != null)
            {
                closeButton.onClick.RemoveListener(CloseClicked);
            }
        }

        private void CloseClicked() => OnCloseRequested?.Invoke();

        public void ShowPopup(int missingGems)
        {
            infoText.text = $"Not enough Gems!\nYou need {missingGems} more.";
            popupPanel.SetActive(true);
        }

        public void HidePopup() => popupPanel.SetActive(false);
    }
}
