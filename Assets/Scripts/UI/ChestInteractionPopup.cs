// Assets/Scripts/UI/ChestInteractionPopup.cs
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;
using ChestSystem.Chest;
using ChestSystem.Main;
using ChestSystem.Audio;

namespace ChestSystem.UI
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

        public event Action OnStartTimerLocalEvent;
        public event Action OnUnlockWithGemsLocalEvent;
        public event Action OnCloseLocalEvent;

        private void Awake()
        {
            // Refactored to use named methods for cleaner unsubscription
            startTimerButton.onClick.AddListener(StartTimerClicked);
            unlockWithGemsButton.onClick.AddListener(UnlockWithGemsClicked);
            closeButton.onClick.AddListener(CloseClicked);
            startTimerButton.onClick.AddListener(PlayClickSound);
            unlockWithGemsButton.onClick.AddListener(PlayClickSound);
            closeButton.onClick.AddListener(PlayClickSound);
        }
        private void PlayClickSound()
        {
            if (GameService.HasInstance)
                GameService.Instance.SoundService.PlaySfx(SoundType.ButtonClick);
        }

        // CLEANUP: Remove listeners when destroyed
        private void OnDestroy()
        {
            if (startTimerButton != null) startTimerButton.onClick.RemoveListener(StartTimerClicked);
            if (unlockWithGemsButton != null) unlockWithGemsButton.onClick.RemoveListener(UnlockWithGemsClicked);
            if (closeButton != null) closeButton.onClick.RemoveListener(CloseClicked);
        }

        // Named handler methods
        private void StartTimerClicked() => OnStartTimerLocalEvent?.Invoke();
        private void UnlockWithGemsClicked() => OnUnlockWithGemsLocalEvent?.Invoke();
        private void CloseClicked() => OnCloseLocalEvent?.Invoke();

        public void ShowPopup(ChestScriptableObject chestData, int gemCost, ChestState state)   
        {
            chestNameText.text = $"Unlock {chestData.ChestName}?";
            chestIconImage.sprite = chestData.ChestIcon;
            gemCostText.text = gemCost.ToString();
             
            if (state == ChestState.Locked)
            {
                startTimerButton.gameObject.SetActive(true);
                unlockWithGemsButton.gameObject.SetActive(false);
            }
            else if (state == ChestState.Unlocking)
            {
                startTimerButton.gameObject.SetActive(false);
                unlockWithGemsButton.gameObject.SetActive(true);
            }
            popupPanel.SetActive(true);
        }

        public void HidePopup()
        {
            popupPanel.SetActive(false);
        }
    }
}
