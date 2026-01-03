// Assets/Scripts/Chest/ChestBusyPopup.cs
using UnityEngine;
using UnityEngine.UI;
using System;

namespace ChestSystem.Chests
{
    public class ChestBusyPopup : MonoBehaviour
    {
        [SerializeField] private GameObject popupPanel;
        [SerializeField] private Button closeButton;

        public event Action OnBusyPopupClose;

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

        private void CloseClicked() => OnBusyPopupClose?.Invoke();

        public void ShowPopup() => popupPanel.SetActive(true);
        public void HidePopup() => popupPanel.SetActive(false);
    }
}
