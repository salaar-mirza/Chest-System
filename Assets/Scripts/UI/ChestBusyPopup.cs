// Assets/Scripts/UI/ChestBusyPopup.cs
using UnityEngine;
using UnityEngine.UI;
using System;
using ChestSystem.Main;
using ChestSystem.Audio;


namespace ChestSystem.UI
{
    public class ChestBusyPopup : MonoBehaviour
    {
        [SerializeField] private GameObject popupPanel;
        [SerializeField] private Button closeButton;

        public event Action OnBusyPopupCloseLocalEvent;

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
                closeButton.onClick.AddListener(PlayClickSound);
            }
        }

        private void PlayClickSound()
        {
            if (GameService.HasInstance)
                GameService.Instance.SoundService.PlaySfx(SoundType.ButtonClick);
        }
        
        private void CloseClicked() => OnBusyPopupCloseLocalEvent?.Invoke();

        public void ShowPopup() => popupPanel.SetActive(true);
        public void HidePopup() => popupPanel.SetActive(false);
    }
}
