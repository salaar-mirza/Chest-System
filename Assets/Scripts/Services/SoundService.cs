// Assets/Scripts/Services/SoundService.cs
using UnityEngine;
using ChestSystem.Audio;
using ChestSystem.Main;
using ChestSystem.Chest; // For Controller types in events

namespace ChestSystem.Services
{
    public class SoundService : MonoBehaviour
    {
        [Header("Config")]
        [SerializeField] private SoundConfig soundConfig;

        [Header("Audio Sources")]
        [SerializeField] private AudioSource musicSource;
        [SerializeField] private AudioSource sfxSource;

        private void Start()
        {
            // 1. Start Background Music
            PlayMusic(SoundType.BackgroundMusic);

            // 2. Subscribe to Global Events
            var events = GameService.Instance.EventService;

            // Logic / Input Events
            events.OnStartTimerCommand.AddListener(OnStartTimer);
            events.OnUnlockWithGemsCommand.AddListener(OnUnlockWithGems);
            events.OnRewardCollectedCommand.AddListener(OnRewardCollected);
            events.OnAddSlotsCommand.AddListener(OnAddSlots);
            events.OnUndoCommand.AddListener(OnUndo);
            
            // UI / Feedback Events
            events.OnChestInteractionGlobalEvent.AddListener(OnPopupOpen);
            events.OnRewardPopupGlobalEvent.AddListener(OnRewardPopupOpen);
            events.OnInsufficientGemsGlobalEvent.AddListener(OnInsufficientGemsPopupOpen);
            events.OnChestBusyGlobalEvent.AddListener(OnGenericPopupOpen);
            events.OnSlotsFullGlobalEvent.AddListener(OnSlotsFullError);
            events.OnEnterHubCommand.AddListener(OnEnterHub);
            events.OnChestAddedGlobalEvent.AddListener(OnChestAdded);

        }

        private void OnDestroy()
        {
            if (GameService.HasInstance)
            {
                var events = GameService.Instance.EventService;
                events.OnStartTimerCommand.RemoveListener(OnStartTimer);
                events.OnUnlockWithGemsCommand.RemoveListener(OnUnlockWithGems);
                events.OnRewardCollectedCommand.RemoveListener(OnRewardCollected);
                events.OnAddSlotsCommand.RemoveListener(OnAddSlots);
                events.OnUndoCommand.RemoveListener(OnUndo);
                
                events.OnChestInteractionGlobalEvent.RemoveListener(OnPopupOpen);
                events.OnRewardPopupGlobalEvent.RemoveListener(OnRewardPopupOpen);
                events.OnInsufficientGemsGlobalEvent.RemoveListener(OnInsufficientGemsPopupOpen);
                events.OnChestBusyGlobalEvent.RemoveListener(OnGenericPopupOpen);
                events.OnSlotsFullGlobalEvent.RemoveListener(OnSlotsFullError);
                events.OnEnterHubCommand.RemoveListener(OnEnterHub);
                events.OnChestAddedGlobalEvent.RemoveListener(OnChestAdded);
            }
        }

        // Event Handlers
        private void OnStartTimer() => PlaySfx(SoundType.ChestStartTimer);
        private void OnUnlockWithGems() => PlaySfx(SoundType.ChestInstantUnlock);
        private void OnRewardCollected() => PlaySfx(SoundType.RewardCollect);
        private void OnAddSlots() => PlaySfx(SoundType.AddChest);
        private void OnUndo() => PlaySfx(SoundType.ButtonClick);
        
        private void OnPopupOpen(ChestSlotController slot, int cost) => PlaySfx(SoundType.PopupOpen);
        private void OnRewardPopupOpen(int coins, int gems) => PlaySfx(SoundType.CollectRewardPopUp);

        private void OnGenericPopupOpen() => PlaySfx(SoundType.PopupOpen);
        private void OnInsufficientGemsPopupOpen(int amount) => PlaySfx(SoundType.Error);
        private void OnSlotsFullError() => PlaySfx(SoundType.Error);
        private void OnEnterHub() => PlaySfx(SoundType.ButtonClick);
        private void OnChestAdded() => PlaySfx(SoundType.AddChest);
        

        // Audio Logic
        public void PlaySfx(SoundType type)
        {
            AudioClip clip = soundConfig.GetClip(type, out float volume);
            if (clip != null)
            {
                sfxSource.PlayOneShot(clip, volume);
            }
        }

        public void PlayMusic(SoundType type)
        {
            AudioClip clip = soundConfig.GetClip(type, out float volume);
            if (clip != null)
            {
                musicSource.clip = clip;
                musicSource.volume = volume;
                musicSource.loop = true;
                musicSource.Play();
            }
        }
    }
}