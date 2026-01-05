// Assets/Scripts/UI/CurrencyUIView.cs
using UnityEngine;
using TMPro;
using ChestSystem.Services;
using ChestSystem.Main;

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
            GameService.Instance.CurrencyService.OnCoinsChanged += UpdateCoinsText;
            GameService.Instance.CurrencyService.OnGemsChanged += UpdateGemsText;

            // Initialize text
            UpdateCoinsText(GameService.Instance.CurrencyService.Coins);
            UpdateGemsText(GameService.Instance.CurrencyService.Gems);
        }

        private void OnDestroy()
        {
            if (GameService.HasInstance)
            {
                GameService.Instance.CurrencyService.OnCoinsChanged -= UpdateCoinsText;
                GameService.Instance.CurrencyService.OnGemsChanged -= UpdateGemsText;
            }
        }

        private void UpdateCoinsText(int amount) => coinsText.text = amount.ToString();
        private void UpdateGemsText(int amount) => gemsText.text = amount.ToString();
    }
}