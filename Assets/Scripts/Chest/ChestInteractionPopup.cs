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
        [SerializeField] private Button startTimerButton;
        [SerializeField] private Button closeButton;

        public event Action OnStartTimerRequested;
        public event Action OnCloseRequested;

        private void Awake()
        {
            startTimerButton.onClick.AddListener(() => OnStartTimerRequested?.Invoke());
            closeButton.onClick.AddListener(() => OnCloseRequested?.Invoke());
        }

        public void ShowPopup(ChestScriptableObject chestData)
        {
            chestNameText.text = $"Unlock {chestData.ChestName}?";
            popupPanel.SetActive(true);
        }

        public void HidePopup()
        {
            popupPanel.SetActive(false);
        }
    }
}
