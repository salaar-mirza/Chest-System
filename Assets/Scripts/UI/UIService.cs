// Assets/Scripts/UI/UIService.cs
using UnityEngine;
using ChestSystem.Chests;
using ChestSystem.Main;

namespace ChestSystem.UI
{
    public class UIService : MonoBehaviour
    {
        [Header("Popups")]
        [SerializeField] private ChestInteractionPopup chestInteractionPopup;
        [SerializeField] private ChestSlotsFullPopup slotsFullPopup;
        [SerializeField] private ChestBusyPopup chestBusyPopup;
        [SerializeField] private ChestInsufficientGemsPopup insufficientGemsPopup;
        [SerializeField] private ChestRewardPopup rewardPopup;
        [SerializeField] private UndoPopup undoPopup;

        private void Start()
        {
            // Subscribe to Global Events
            var events = GameService.Instance.EventService;

            events.OnChestInteractionRequested.AddListener(ShowInteractionPopup);
            events.OnSlotsFullRequested.AddListener(ShowSlotsFullPopup);
            events.OnChestBusyRequested.AddListener(ShowBusyPopup);
            events.OnInsufficientGemsRequested.AddListener(ShowInsufficientGemsPopup);
            events.OnRewardPopupRequested.AddListener(ShowRewardPopup);
            
            // Forward UI Inputs to EventService
            chestInteractionPopup.OnStartTimerRequested += () => events.OnStartTimerCommand.InvokeEvent();
            chestInteractionPopup.OnUnlockWithGemsRequested += () => events.OnUnlockWithGemsCommand.InvokeEvent();
            slotsFullPopup.OnAddSlotsRequested += () => events.OnAddSlotsCommand.InvokeEvent();
            rewardPopup.OnCollectRequested += () => events.OnRewardCollectedCommand.InvokeEvent();
         
            // Wire up Close Buttons
            chestInteractionPopup.OnCloseRequested += chestInteractionPopup.HidePopup;
            slotsFullPopup.OnSlotsFullPopupClose += slotsFullPopup.HidePopup;
            chestBusyPopup.OnBusyPopupClose += chestBusyPopup.HidePopup;
            insufficientGemsPopup.OnCloseRequested += insufficientGemsPopup.HidePopup;

            // Initialize
            CloseAllPopups();
        }

        private void OnDestroy()
        {
            if (GameService.HasInstance)
            {
                var events = GameService.Instance.EventService;
                events.OnChestInteractionRequested.RemoveListener(ShowInteractionPopup);
                events.OnSlotsFullRequested.RemoveListener(ShowSlotsFullPopup);
                events.OnChestBusyRequested.RemoveListener(ShowBusyPopup);
                events.OnInsufficientGemsRequested.RemoveListener(ShowInsufficientGemsPopup);
                events.OnRewardPopupRequested.RemoveListener(ShowRewardPopup);
            }

            if (chestInteractionPopup != null) chestInteractionPopup.OnCloseRequested -= chestInteractionPopup.HidePopup;
            if (slotsFullPopup != null) slotsFullPopup.OnSlotsFullPopupClose -= slotsFullPopup.HidePopup;
            if (chestBusyPopup != null) chestBusyPopup.OnBusyPopupClose -= chestBusyPopup.HidePopup;
            if (insufficientGemsPopup != null) insufficientGemsPopup.OnCloseRequested -= insufficientGemsPopup.HidePopup;
        }

        private void CloseAllPopups()
        {
            chestInteractionPopup.HidePopup();
            slotsFullPopup.HidePopup();
            chestBusyPopup.HidePopup();
            insufficientGemsPopup.HidePopup();
            rewardPopup.Hide();
            if (undoPopup != null) undoPopup.Hide();
        }

        // Event Handlers
        private void ShowInteractionPopup(ChestSlot slot, int gemCost)
        {
            chestInteractionPopup.ShowPopup(slot.ChestData, gemCost, slot.CurrentState);
        }

        private void ShowSlotsFullPopup() => slotsFullPopup.ShowPopup();
        
        private void ShowBusyPopup() => chestBusyPopup.ShowPopup();

        private void ShowInsufficientGemsPopup(int missingGems) => insufficientGemsPopup.ShowPopup(missingGems);

        private void ShowRewardPopup(int coins, int gems) => rewardPopup.Show(coins, gems);

        // Public API for direct access if needed (e.g. Undo)
        public void ToggleUndoPopup(bool isActive)
        {
            if (undoPopup != null)
            {
                if (isActive) undoPopup.Show();
                else undoPopup.Hide();
            }
        }
        public void HideInteractionPopup() => chestInteractionPopup.HidePopup();
        
        // Called by the physical Undo Button in the scene
        public void OnUndoButtonClicked() => GameService.Instance.EventService.OnUndoCommand.InvokeEvent();
    }
}