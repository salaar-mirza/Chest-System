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
            events.OnChestInteractionRequested.AddListener(OnPopupOpen);
            events.OnRewardPopupRequested.AddListener(OnRewardPopupOpen);
            events.OnInsufficientGemsRequested.AddListener(OnInsufficientGemsPopupOpen);
            events.OnChestBusyRequested.AddListener(OnGenericPopupOpen);
            events.OnSlotsFullRequested.AddListener(OnSlotsFullError);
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
                
                events.OnChestInteractionRequested.RemoveListener(OnPopupOpen);
                events.OnRewardPopupRequested.RemoveListener(OnRewardPopupOpen);
                events.OnInsufficientGemsRequested.RemoveListener(OnInsufficientGemsPopupOpen);
                events.OnChestBusyRequested.RemoveListener(OnGenericPopupOpen);
                events.OnSlotsFullRequested.RemoveListener(OnSlotsFullError);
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