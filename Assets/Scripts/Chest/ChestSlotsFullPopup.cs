// Assets/Scripts/Chest/ChestSlotsFullPopup.cs
using UnityEngine;
using UnityEngine.UI;
using System;

namespace ChestSystem.Chests
{
    public class ChestSlotsFullPopup : MonoBehaviour
    {
        [SerializeField] private GameObject popupPanel;
        [SerializeField] private Button addSlotsButton;
        [SerializeField] private Button closeButton;

        public event Action OnAddSlotsRequested;
        public event Action OnSlotsFullPopupClose;

        private void Awake()
        {
            addSlotsButton.onClick.AddListener(() => OnAddSlotsRequested?.Invoke());
            closeButton.onClick.AddListener(() => OnSlotsFullPopupClose?.Invoke());
        }

        public void ShowPopup() => popupPanel.SetActive(true);
        public void HidePopup() => popupPanel.SetActive(false);
    }
}