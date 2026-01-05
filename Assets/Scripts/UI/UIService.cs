// Assets/Scripts/UI/UIService.cs
using UnityEngine;
using ChestSystem.Chest;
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
            chestInteractionPopup.OnStartTimerRequested += OnStartTimerInput;
            chestInteractionPopup.OnUnlockWithGemsRequested += OnUnlockWithGemsInput;
            slotsFullPopup.OnAddSlotsRequested += OnAddSlotsInput;
            rewardPopup.OnCollectRequested += OnRewardCollectedInput;
         
            // Wire up Close Buttons
            chestInteractionPopup.OnCloseRequested += chestInteractionPopup.HidePopup;
            slotsFullPopup.OnSlotsFullPopupClose += slotsFullPopup.HidePopup;
            chestBusyPopup.OnBusyPopupClose += chestBusyPopup.HidePopup;
            insufficientGemsPopup.OnCloseRequested += insufficientGemsPopup.HidePopup;
            
            // FIX: Close the reward popup immediately when "Collect" is clicked
            rewardPopup.OnCollectRequested += rewardPopup.Hide;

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
            if (rewardPopup != null) rewardPopup.OnCollectRequested -= rewardPopup.Hide;
            
            if (chestInteractionPopup != null) chestInteractionPopup.OnStartTimerRequested -= OnStartTimerInput;
            if (chestInteractionPopup != null) chestInteractionPopup.OnUnlockWithGemsRequested -= OnUnlockWithGemsInput;
            if (slotsFullPopup != null) slotsFullPopup.OnAddSlotsRequested -= OnAddSlotsInput;
            if (rewardPopup != null) rewardPopup.OnCollectRequested -= OnRewardCollectedInput;
        }

        private void CloseAllPopups()
        {
            HideAllModalPopups();
            if (undoPopup != null) undoPopup.Hide();
        }

        // Helper to ensure mutual exclusivity of popups (preventing overlaps).
        // Note: UndoPopup is excluded because it can coexist with other states.
        private void HideAllModalPopups()
        {
            chestInteractionPopup.HidePopup();
            slotsFullPopup.HidePopup();
            chestBusyPopup.HidePopup();
            insufficientGemsPopup.HidePopup();
            rewardPopup.Hide();
        }

        // Event Handlers
        private void ShowInteractionPopup(ChestSlotController slot, int gemCost)
        {
            HideAllModalPopups();
            chestInteractionPopup.ShowPopup(slot.ChestData, gemCost, slot.CurrentState);
        }

        private void ShowSlotsFullPopup() 
        {
            HideAllModalPopups();
            slotsFullPopup.ShowPopup();
        }
        
        private void ShowBusyPopup()
        {
            HideAllModalPopups();
            chestBusyPopup.ShowPopup();
        }

        private void ShowInsufficientGemsPopup(int missingGems) 
        {
            HideAllModalPopups();
            insufficientGemsPopup.ShowPopup(missingGems);
        }

        private void ShowRewardPopup(int coins, int gems) 
        {
            HideAllModalPopups();
            rewardPopup.Show(coins, gems);
        }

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

        // Input Forwarding Methods
        private void OnStartTimerInput() => GameService.Instance.EventService.OnStartTimerCommand.InvokeEvent();
        private void OnUnlockWithGemsInput() => GameService.Instance.EventService.OnUnlockWithGemsCommand.InvokeEvent();
        private void OnAddSlotsInput() => GameService.Instance.EventService.OnAddSlotsCommand.InvokeEvent();
        private void OnRewardCollectedInput() => GameService.Instance.EventService.OnRewardCollectedCommand.InvokeEvent();
    }
}
