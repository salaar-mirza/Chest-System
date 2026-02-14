using UnityEngine;
using UnityEngine.UI;
using System;
using ChestSystem.Main;
using ChestSystem.Audio;
using TMPro;

namespace ChestSystem.UI
{
    public class LandingPagePopup : MonoBehaviour
    {
        [SerializeField] private GameObject popupPanel;
        [SerializeField] private Button continueButton;

        public event Action OnContinueLocalEvent;

        private void Awake()
        {
            continueButton.onClick.AddListener(() => 
            {
                if (GameService.HasInstance)
                    GameService.Instance.SoundService.PlaySfx(SoundType.ButtonClick);
                
                OnContinueLocalEvent?.Invoke();
            });
        }

        public void Show() => popupPanel.SetActive(true);
        public void Hide() => popupPanel.SetActive(false);
    }
}
