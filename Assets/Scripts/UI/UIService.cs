// Assets/Scripts/UI/UIService.cs
using UnityEngine;
using ChestSystem.Chest;
using ChestSystem.Main;

namespace ChestSystem.UI
{
    public class UIService : MonoBehaviour
    {
        [Header("Popups")]
        [SerializeField] private LandingPagePopup landingPagePopup;
        [SerializeField] private ChestInteractionPopup chestInteractionPopup;
        [SerializeField] private ChestSlotsFullPopup slotsFullPopup;
        [SerializeField] private ChestBusyPopup chestBusyPopup;
        [SerializeField] private ChestInsufficientGemsPopup insufficientGemsPopup;
        [SerializeField] private ChestRewardPopup rewardPopup;
        [SerializeField] private UndoPopup undoPopup;

        private void Start()
        {
            // --- 1. Global Events (Logic -> UI) ---
            // Listening to the Game Logic to know when to show popups
            var events = GameService.Instance.EventService;

            events.OnChestInteractionGlobalEvent.AddListener(ShowInteractionPopup);
            events.OnSlotsFullGlobalEvent.AddListener(ShowSlotsFullPopup);
            events.OnChestBusyGlobalEvent.AddListener(ShowBusyPopup);
            events.OnInsufficientGemsGlobalEvent.AddListener(ShowInsufficientGemsPopup);
            events.OnRewardPopupGlobalEvent.AddListener(ShowRewardPopup);
            events.OnEnterHubCommand.AddListener(HideLandingPage);
            
            // --- 2. Local Inputs (UI -> Logic) ---
            // Listening to UI buttons to fire Commands to the Game Logic
            chestInteractionPopup.OnStartTimerLocalEvent += OnStartTimerInput;
            chestInteractionPopup.OnUnlockWithGemsLocalEvent += OnUnlockWithGemsInput;
            slotsFullPopup.OnAddSlotsLocalEvent += OnAddSlotsInput;
            rewardPopup.OnCollectLocalEvent += OnRewardCollectedInput;
            if (landingPagePopup != null) landingPagePopup.OnContinueLocalEvent += OnContinueInput;
         
            // --- 3. Local UI Logic (UI -> UI) ---
            // Listening to UI buttons to handle purely visual changes (Closing popups)
            chestInteractionPopup.OnCloseLocalEvent += chestInteractionPopup.HidePopup;
            slotsFullPopup.OnSlotsFullPopupCloseLocalEvent += slotsFullPopup.HidePopup;
            chestBusyPopup.OnBusyPopupCloseLocalEvent += chestBusyPopup.HidePopup;
            insufficientGemsPopup.OnCloseLocalEvent += insufficientGemsPopup.HidePopup;
            rewardPopup.OnCollectLocalEvent += rewardPopup.Hide; // Close immediately on collect

            // --- Initialization ---
            CloseAllPopups();
            // Show the Initial View (After Match Placeholder)
            if (landingPagePopup != null) landingPagePopup.Show();
        }

        private void OnDestroy()
        {
            // --- 1. Global Events ---
            if (GameService.HasInstance)
            {
                var events = GameService.Instance.EventService;
                events.OnChestInteractionGlobalEvent.RemoveListener(ShowInteractionPopup);
                events.OnSlotsFullGlobalEvent.RemoveListener(ShowSlotsFullPopup);
                events.OnChestBusyGlobalEvent.RemoveListener(ShowBusyPopup);
                events.OnInsufficientGemsGlobalEvent.RemoveListener(ShowInsufficientGemsPopup);
                events.OnRewardPopupGlobalEvent.RemoveListener(ShowRewardPopup);
                events.OnEnterHubCommand.RemoveListener(HideLandingPage);
            }

            // --- 2. Local Inputs ---
            if (chestInteractionPopup != null) chestInteractionPopup.OnStartTimerLocalEvent -= OnStartTimerInput;
            if (chestInteractionPopup != null) chestInteractionPopup.OnUnlockWithGemsLocalEvent -= OnUnlockWithGemsInput;
            if (slotsFullPopup != null) slotsFullPopup.OnAddSlotsLocalEvent -= OnAddSlotsInput;
            if (rewardPopup != null) rewardPopup.OnCollectLocalEvent -= OnRewardCollectedInput;
            if (landingPagePopup != null) landingPagePopup.OnContinueLocalEvent -= OnContinueInput;

            // --- 3. Local UI Logic ---
            if (chestInteractionPopup != null) chestInteractionPopup.OnCloseLocalEvent -= chestInteractionPopup.HidePopup;
            if (slotsFullPopup != null) slotsFullPopup.OnSlotsFullPopupCloseLocalEvent -= slotsFullPopup.HidePopup;
            if (chestBusyPopup != null) chestBusyPopup.OnBusyPopupCloseLocalEvent -= chestBusyPopup.HidePopup;
            if (insufficientGemsPopup != null) insufficientGemsPopup.OnCloseLocalEvent -= insufficientGemsPopup.HidePopup;
            if (rewardPopup != null) rewardPopup.OnCollectLocalEvent -= rewardPopup.Hide;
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
        
        // Input Forwarding Methods
        // Called by the physical Undo Button in the scene
        public void OnUndoButtonClicked() => GameService.Instance.EventService.OnUndoCommand.InvokeEvent();
        
        private void OnStartTimerInput() => GameService.Instance.EventService.OnStartTimerCommand.InvokeEvent();
        private void OnUnlockWithGemsInput() => GameService.Instance.EventService.OnUnlockWithGemsCommand.InvokeEvent();
        private void OnAddSlotsInput() => GameService.Instance.EventService.OnAddSlotsCommand.InvokeEvent();
        private void OnRewardCollectedInput() => GameService.Instance.EventService.OnRewardCollectedCommand.InvokeEvent();
        private void OnContinueInput() => GameService.Instance.EventService.OnEnterHubCommand.InvokeEvent();
        private void HideLandingPage()
        {
            if (landingPagePopup != null) landingPagePopup.Hide();
        }
    }
}
