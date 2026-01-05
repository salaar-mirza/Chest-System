// Assets/Scripts/Chests/ChestSlotController.cs
using System;
using ChestSystem.UI;
using UnityEngine;

namespace ChestSystem.Chest
{
    public class ChestSlotController
    {
        public ChestScriptableObject ChestData { get; private set; }
        public ChestState CurrentState { get; private set; }
        public float UnlockTimeRemaining { get; private set; }

        public event Action<ChestSlotController> OnChestSelected;
        public event Action<ChestSlotController> OnChestTimerFinished;

        private ChestSlotView _view;

        public ChestSlotController(ChestSlotView view)
        {
            _view = view;
            _view.Initialize(this);
        }

        public void SetChest(ChestScriptableObject chest)
        {
            ChestData = chest;
            CurrentState = ChestState.Locked;
            _view.UpdateView(ChestData.ChestIcon, ChestData.ChestName);
        }

        public void OnClicked()
        {
            if (ChestData != null)
                OnChestSelected?.Invoke(this);
        }

        public void StartUnlocking()
        {
            UnlockTimeRemaining = ChestData.UnlockDurationInMinutes * 60;
            CurrentState = ChestState.Unlocking;
        }

        public void Tick(float deltaTime)
        {
            if (CurrentState == ChestState.Unlocking)
            {
                UnlockTimeRemaining -= deltaTime;
                if (UnlockTimeRemaining <= 0)
                {
                    UnlockTimeRemaining = 0;
                    CurrentState = ChestState.Unlocked;
                    _view.SetUnlockedState(ChestData.UnlockedIcon);
                    OnChestTimerFinished?.Invoke(this);
                }
                else
                {
                    _view.UpdateTimerText(UnlockTimeRemaining);
                }
            }
        }

        public void ClearSlot()
        {
            ChestData = null;
            CurrentState = ChestState.Locked;
            _view.ShowEmptyState();
        }

        public void RestoreUnlockingState(float timeRemaining)
        {
            UnlockTimeRemaining = timeRemaining;
            CurrentState = ChestState.Unlocking;
        }
    }
}