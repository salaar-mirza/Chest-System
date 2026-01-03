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
        [SerializeField] private Sprite emptySlotSprite; // The "Ghost" image
        //[SerializeField] private TextMeshProUGUI emptyChestText;

        public event Action<ChestSlot> OnChestSelected;
        public event Action<ChestSlot> OnChestTimerFinished;
        public ChestScriptableObject ChestData { get; private set; }
        public ChestState CurrentState { get; private set; }
    
        private Button _chestButton;
        public float UnlockTimeRemaining => _unlockTimeRemaining;
        private float _unlockTimeRemaining;

        private void Awake()
        {
            _chestButton = GetComponent<Button>();
            _chestButton.onClick.AddListener(OnChestClicked);
        }

        // CLEANUP: Unsubscribe from the button click event when this object is destroyed.
        private void OnDestroy()
        {
            if (_chestButton != null)
            {
                _chestButton.onClick.RemoveListener(OnChestClicked);
            }
        }

        private void Start()
        {
            UpdateView();
        }

        private void Update()
        {
            if (CurrentState == ChestState.Unlocking)
            {
                _unlockTimeRemaining -= Time.deltaTime;

                if (_unlockTimeRemaining <= 0)
                {
                    ChestTimerFinished();
                }
                else
                {
                    UpdateTimerText();
                }
            }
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
                // If we have a ghost image, show it. Otherwise, hide the image component.
                if (emptySlotSprite != null)
                {
                    chestIconImage.sprite = emptySlotSprite;
                    chestIconImage.enabled = true;
                    chestNameText.text = "EMPTY Slot" ;
                }
                else
                {
                    chestIconImage.enabled = false; 
                    chestNameText.enabled = false;
                 
                }

               // chestNameText.enabled = false;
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
            _unlockTimeRemaining = ChestData.UnlockDurationInMinutes * 60;
            CurrentState = ChestState.Unlocking;
        }

         
        // COMMAND PATTERN SUPPORT: Allows restoring a specific time
        public void RestoreUnlockingState(float timeRemaining)
        {
            _unlockTimeRemaining = timeRemaining;
            CurrentState = ChestState.Unlocking;
        }
        
        private void UpdateTimerText()
        {
            TimeSpan timeSpan = TimeSpan.FromSeconds(_unlockTimeRemaining);
            // Format: "15m 30s" or "2h 10m"
            chestNameText.text = timeSpan.Hours > 0 
                ? $"{timeSpan.Hours}h {timeSpan.Minutes}m" 
                : $"{timeSpan.Minutes}m {timeSpan.Seconds}s";
        }

        public void ChestTimerFinished()
        {
            CurrentState = ChestState.Unlocked;
            chestNameText.text = "OPEN!";
            chestIconImage.sprite = ChestData.UnlockedIcon;
            _unlockTimeRemaining = 0;
            OnChestTimerFinished?.Invoke(this);
        }

        public void ClearSlot()
        {
            ChestData = null;
            CurrentState = ChestState.Locked;
            UpdateView();
        }
    }
}
