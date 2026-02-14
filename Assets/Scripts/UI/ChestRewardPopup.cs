// Assets/Scripts/UI/ChestRewardPopup.cs
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;
using ChestSystem.Main;
using ChestSystem.Audio;


namespace ChestSystem.UI
{
    public class ChestRewardPopup : MonoBehaviour
    {
        [Header("UI References")]
        [SerializeField] private GameObject popupRoot; // This is the Dimmer + Content
        [SerializeField] private TextMeshProUGUI coinAmountText;
        [SerializeField] private TextMeshProUGUI gemAmountText;
        [SerializeField] private Button collectButton;

        public event Action OnCollectLocalEvent;

        private void Awake()
        {
            collectButton.onClick.AddListener(CollectClicked);
            collectButton.onClick.AddListener(PlayClickSound);
        }

        private void PlayClickSound()
        {
            if (GameService.HasInstance)
                GameService.Instance.SoundService.PlaySfx(SoundType.RewardCollect);
        }

        // CLEANUP: Remove listener on destroy
        private void OnDestroy()
        {
            if (collectButton != null)
            {
                collectButton.onClick.RemoveListener(CollectClicked);
            }
        }

        private void CollectClicked() => OnCollectLocalEvent?.Invoke();

        public void Show(int coins, int gems)
        {
            coinAmountText.text = $"+{coins}";
            gemAmountText.text = $"+{gems}";
            popupRoot.SetActive(true);
        }

        public void Hide() => popupRoot.SetActive(false);
    }
}
