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
        [SerializeField] private GameObject undoPopup;

        private void Start()
        {
            // Subscribe to Global Events
            var events = GameService.Instance.EventService;

            events.OnChestInteractionRequested.AddListener(ShowInteractionPopup);
            events.OnSlotsFullRequested.AddListener(ShowSlotsFullPopup);
            events.OnChestBusyRequested.AddListener(ShowBusyPopup);
            events.OnInsufficientGemsRequested.AddListener(ShowInsufficientGemsPopup);
            events.OnRewardPopupRequested.AddListener(ShowRewardPopup);

            // Initialize
            CloseAllPopups();
        }

        private void OnDestroy()
        {
            if (GameService.Instance != null)
            {
                var events = GameService.Instance.EventService;
                events.OnChestInteractionRequested.RemoveListener(ShowInteractionPopup);
                events.OnSlotsFullRequested.RemoveListener(ShowSlotsFullPopup);
                events.OnChestBusyRequested.RemoveListener(ShowBusyPopup);
                events.OnInsufficientGemsRequested.RemoveListener(ShowInsufficientGemsPopup);
                events.OnRewardPopupRequested.RemoveListener(ShowRewardPopup);
            }
        }

        private void CloseAllPopups()
        {
            chestInteractionPopup.HidePopup();
            slotsFullPopup.HidePopup();
            chestBusyPopup.HidePopup();
            insufficientGemsPopup.HidePopup();
            rewardPopup.Hide();
            if (undoPopup != null) undoPopup.SetActive(false);
        }

        // Event Handlers
        private void ShowInteractionPopup(ChestSlot slot)
        {
            // Note: We will need to refactor CalculateGemCost logic later, 
            // for now we assume the popup can handle basic display or we pass data.
            // This is a transitional step.
            // chestInteractionPopup.ShowPopup(slot.ChestData, ...); 
            // We will fix the arguments in the next step when we decouple the Logic.
        }

        private void ShowSlotsFullPopup() => slotsFullPopup.ShowPopup();
        
        private void ShowBusyPopup() => chestBusyPopup.ShowPopup();

        private void ShowInsufficientGemsPopup(int missingGems) => insufficientGemsPopup.ShowPopup(missingGems);

        private void ShowRewardPopup(int coins, int gems) => rewardPopup.Show(coins, gems);

        // Public API for direct access if needed (e.g. Undo)
        public void ToggleUndoPopup(bool isActive) => undoPopup.SetActive(isActive);
        public void HideInteractionPopup() => chestInteractionPopup.HidePopup();
    }
}