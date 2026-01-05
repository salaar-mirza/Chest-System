// Assets/Scripts/Services/CurrencyService.cs
using UnityEngine;
using System;

namespace ChestSystem.Services
{
    public class CurrencyService : MonoBehaviour
    {
        public int Coins { get; private set; }
        public int Gems { get; private set; }

        public event Action<int> OnCoinsChanged;
        public event Action<int> OnGemsChanged;

        private void Awake()
        {
            // Initialize with some starter currency for testing
            AddCoins(10);
            AddGems(1);
        }

        public void AddCoins(int amount)
        {
            Coins += amount;
            OnCoinsChanged?.Invoke(Coins);
        }

        public void AddGems(int amount)
        {
            Gems += amount;
            OnGemsChanged?.Invoke(Gems);
        }

        public bool HasEnoughGems(int amount) => Gems >= amount;
        
        public void DeductGems(int amount)
        {
            if (HasEnoughGems(amount))
            {
                Gems -= amount;
                OnGemsChanged?.Invoke(Gems);
            }
        }
    }
}