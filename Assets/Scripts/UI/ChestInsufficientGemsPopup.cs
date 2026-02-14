// Assets/Scripts/UI/ChestInsufficientGemsPopup.cs
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;
using ChestSystem.Main;
using ChestSystem.Audio;

namespace ChestSystem.UI
{
    public class ChestInsufficientGemsPopup : MonoBehaviour
    {
        [SerializeField] private GameObject popupPanel;
        [SerializeField] private TextMeshProUGUI infoText;
        [SerializeField] private Button closeButton;

        public event Action OnCloseLocalEvent;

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

        private void CloseClicked() => OnCloseLocalEvent?.Invoke();

        public void ShowPopup(int missingGems)
        {
            infoText.text = $"Not enough Gems!\nYou need {missingGems} more.";
            popupPanel.SetActive(true);
        }

        public void HidePopup() => popupPanel.SetActive(false);
    }
}
