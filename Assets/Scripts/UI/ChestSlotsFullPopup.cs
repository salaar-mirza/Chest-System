// Assets/Scripts/UI/ChestSlotsFullPopup.cs
using UnityEngine;
using UnityEngine.UI;
using System;
using ChestSystem.Main;
using ChestSystem.Audio;

namespace ChestSystem.UI
{
    public class ChestSlotsFullPopup : MonoBehaviour
    {
        [SerializeField] private GameObject popupPanel;
        [SerializeField] private Button addSlotsButton;
        [SerializeField] private Button closeButton;

        public event Action OnAddSlotsLocalEvent;
        public event Action OnSlotsFullPopupCloseLocalEvent;

        private void Awake()
        {
            addSlotsButton.onClick.AddListener(AddSlotsClicked);
            closeButton.onClick.AddListener(CloseClicked);
            addSlotsButton.onClick.AddListener(PlayClickSound);
            closeButton.onClick.AddListener(PlayClickSound);
        }

        private void PlayClickSound()
        {
            if (GameService.HasInstance)
                GameService.Instance.SoundService.PlaySfx(SoundType.ButtonClick);
        }
        
        // CLEANUP: Remove listeners on destroy
        private void OnDestroy()
        {
            if (addSlotsButton != null) addSlotsButton.onClick.RemoveListener(AddSlotsClicked);
            if (closeButton != null) closeButton.onClick.RemoveListener(CloseClicked);
        }

        private void AddSlotsClicked() => OnAddSlotsLocalEvent?.Invoke();
        private void CloseClicked() => OnSlotsFullPopupCloseLocalEvent?.Invoke();

        public void ShowPopup() => popupPanel.SetActive(true);
        public void HidePopup() => popupPanel.SetActive(false);
    }
}
