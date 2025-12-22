// Assets/Scripts/Chest/ChestInteractionPopup.cs
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;

namespace ChestSystem.Chests
{
    public class ChestInteractionPopup : MonoBehaviour
    {
        [Header("UI References")]
        [SerializeField] private GameObject popupPanel;
        [SerializeField] private TextMeshProUGUI chestNameText;
        [SerializeField] private Image chestIconImage;
        [SerializeField] private TextMeshProUGUI gemCostText;
        [SerializeField] private Button startTimerButton;
        [SerializeField] private Button unlockWithGemsButton;
        [SerializeField] private Button closeButton;

        public event Action OnStartTimerRequested;
        public event Action OnUnlockWithGemsRequested;
        public event Action OnCloseRequested;

        private void Awake()
        {
            startTimerButton.onClick.AddListener(() => OnStartTimerRequested?.Invoke());
            unlockWithGemsButton.onClick.AddListener(() => OnUnlockWithGemsRequested?.Invoke());
            closeButton.onClick.AddListener(() => OnCloseRequested?.Invoke());
        }

        public void ShowPopup(ChestScriptableObject chestData, int gemCost)
        {
            chestNameText.text = $"Unlock {chestData.ChestName}?";
            chestIconImage.sprite = chestData.ChestIcon;
            gemCostText.text = gemCost.ToString();
            popupPanel.SetActive(true);
        }

        public void HidePopup()
        {
            popupPanel.SetActive(false);
        }
    }
}
