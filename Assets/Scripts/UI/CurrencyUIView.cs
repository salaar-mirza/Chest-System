// Assets/Scripts/UI/CurrencyUIView.cs
using UnityEngine;
using TMPro;
using ChestSystem.Services;

namespace ChestSystem.UI
{
    public class CurrencyUIView : MonoBehaviour
    {
        [Header("UI References")]
        [SerializeField] private TextMeshProUGUI coinsText;
        [SerializeField] private TextMeshProUGUI gemsText;

        private void Start()
        {
            // Subscribe to the bank's updates
            CurrencyService.Instance.OnCoinsChanged += UpdateCoinsText;
            CurrencyService.Instance.OnGemsChanged += UpdateGemsText;

            // Initialize text
            UpdateCoinsText(CurrencyService.Instance.Coins);
            UpdateGemsText(CurrencyService.Instance.Gems);
        }

        private void OnDestroy()
        {
            if (CurrencyService.Instance != null)
            {
                CurrencyService.Instance.OnCoinsChanged -= UpdateCoinsText;
                CurrencyService.Instance.OnGemsChanged -= UpdateGemsText;
            }
        }

        private void UpdateCoinsText(int amount) => coinsText.text = amount.ToString();
        private void UpdateGemsText(int amount) => gemsText.text = amount.ToString();
    }
}