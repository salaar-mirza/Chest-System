// Assets/Scripts/Chest/ChestSlot.cs
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;
    
namespace ChestSystem.Chests
{
    [RequireComponent(typeof(Button))]
    public class ChestSlot : MonoBehaviour
    {
        [Header("UI References")]
        [SerializeField] private Image chestIconImage;
        [SerializeField] private TextMeshProUGUI chestNameText;

        public event Action<ChestSlot> OnChestSelected;
        public ChestScriptableObject ChestData { get; private set; }
        public ChestState CurrentState { get; private set; }
    
        private Button _chestButton;

        private void Awake()
        {
            _chestButton = GetComponent<Button>();
            _chestButton.onClick.AddListener(OnChestClicked);
        }

        public bool IsOccupied => ChestData != null;
    
        public void SetChest(ChestScriptableObject newChest)
        {
            ChestData = newChest;
            CurrentState = ChestState.Locked;
            UpdateView();
        }
    
        private void UpdateView()
        {
            if (ChestData != null)
            {
                chestIconImage.sprite = ChestData.ChestIcon;
                chestNameText.text = ChestData.ChestName;
                chestIconImage.enabled = true;
                chestNameText.enabled = true;
                _chestButton.interactable = true;
            }
            else
            {
                // Slot is empty
                chestIconImage.enabled = false;
                chestNameText.enabled = false;
                _chestButton.interactable = false;
            }
        }

        private void OnChestClicked()
        {
            if (IsOccupied)
                OnChestSelected?.Invoke(this);
        }

        public void StartUnlocking()
        {
            CurrentState = ChestState.Unlocking;
        }
    }
}
