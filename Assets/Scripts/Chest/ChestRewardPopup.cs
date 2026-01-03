// Assets/Scripts/Chest/ChestRewardPopup.cs
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;

namespace ChestSystem.Chests
{
    public class ChestRewardPopup : MonoBehaviour
    {
        [Header("UI References")]
        [SerializeField] private GameObject popupRoot; // This is the Dimmer + Content
        [SerializeField] private TextMeshProUGUI coinAmountText;
        [SerializeField] private TextMeshProUGUI gemAmountText;
        [SerializeField] private Button collectButton;

        public event Action OnCollectRequested;

        private void Awake()
        {
            collectButton.onClick.AddListener(CollectClicked);
        }

        // CLEANUP: Remove listener on destroy
        private void OnDestroy()
        {
            if (collectButton != null)
            {
                collectButton.onClick.RemoveListener(CollectClicked);
            }
        }

        private void CollectClicked() => OnCollectRequested?.Invoke();

        public void Show(int coins, int gems)
        {
            coinAmountText.text = $"+{coins}";
            gemAmountText.text = $"+{gems}";
            popupRoot.SetActive(true);
        }

        public void Hide() => popupRoot.SetActive(false);
    }
}
