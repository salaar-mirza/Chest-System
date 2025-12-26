// Assets/Scripts/Chest/Commands/InstantUnlockCommand.cs
using ChestSystem.Patterns.Command;
using ChestSystem.Services;
using UnityEngine;

namespace ChestSystem.Chests.Commands
{
    public class InstantUnlockCommand : ICommand
    {
        private readonly ChestSlot _slot;
        private readonly int _cost;
        private readonly float _previousTimeRemaining;

        public InstantUnlockCommand(ChestSlot slot, int cost)
        {
            _slot = slot;
            _cost = cost;
            // SNAPSHOT: Remember exactly how much time was left
            _previousTimeRemaining = slot.UnlockTimeRemaining;
        }

        public void Execute()
        {
            // 1. Pay the cost
            CurrencyService.Instance.DeductGems(_cost);
            
            // 2. Unlock the chest
            _slot.ChestTimerFinished();
        }

        public void Undo()
        {
            // 1. Refund the cost
            CurrencyService.Instance.AddGems(_cost);

            // 2. Restore the chest to its previous state
            _slot.RestoreUnlockingState(_previousTimeRemaining);
        }
    }
}