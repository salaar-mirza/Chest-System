// Assets/Scripts/Chest/ChestSlotView
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;
    
namespace ChestSystem.Chest
{
    [RequireComponent(typeof(Button))]
    public class ChestSlotView : MonoBehaviour
    {
        [Header("UI References")]
        [SerializeField] private Image chestIconImage;
        [SerializeField] private TextMeshProUGUI chestNameText;
        [SerializeField] private Sprite emptySlotSprite; // The "Ghost" image

        private ChestSlotController _controller;
        private Button _chestButton;
 
        private void Awake()
        {
            _chestButton = GetComponent<Button>();
            _chestButton.onClick.AddListener(()=> _controller?.OnClicked());
        }

        public void Initialize(ChestSlotController controller)
        {
         
            _controller = controller;
            ShowEmptyState(); //Default to empty
        }

        public void UpdateView(Sprite icon, string name)
        {
            chestIconImage.sprite = icon;
            chestNameText.text = name;
            chestIconImage.enabled = true;
            chestNameText.enabled = true;
            _chestButton.interactable = true;

         
        }

        public void UpdateTimerText(float timeRemaining)
        {
            TimeSpan timeSpan = TimeSpan.FromSeconds(timeRemaining);
            chestNameText.text = timeSpan.Hours > 0
                ? $"{timeSpan.Hours}h {timeSpan.Minutes}m"
                : $"{timeSpan.Minutes}m {timeSpan.Seconds}s";
        }

        public void SetUnlockedState(Sprite unlockedIcon)
        {
            chestIconImage.sprite = unlockedIcon;
            chestNameText.text = "OPEN!";
        }
        
        public void ShowEmptyState()
        {
            if (emptySlotSprite != null)
            {
                chestIconImage.sprite = emptySlotSprite;
                chestIconImage.enabled = true;
                chestNameText.text = "EMPTY Slot";
            }
            else
            {
                chestIconImage.enabled = false;
                chestNameText.enabled = false;
            }
            _chestButton.interactable = false;
        }
    }
}