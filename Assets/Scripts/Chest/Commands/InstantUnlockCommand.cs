// Assets/Scripts/Chest/Commands/InstantUnlockCommand.cs
using ChestSystem.Patterns.Command;
using ChestSystem.Services;
using UnityEngine;
using ChestSystem.Main;

namespace ChestSystem.Chest.Commands
{
    public class InstantUnlockCommand : ICommand
    {
        private readonly ChestSlotController _slot;
        private readonly int _cost;
        private readonly float _previousTimeRemaining;

        public InstantUnlockCommand(ChestSlotController slot, int cost)
        {
            _slot = slot;
            _cost = cost;
            // SNAPSHOT: Remember exactly how much time was left
            _previousTimeRemaining = slot.UnlockTimeRemaining;
        }

        public void Execute()
        {
            // 1. Pay the cost
            GameService.Instance.CurrencyService.DeductGems(_cost);
            
            // 2. Unlock the chest
            // Note: Controller handles this logic now, we might need to expose a method or use Restore
            // For instant unlock, we can simulate timer finish
            _slot.RestoreUnlockingState(0); // Force time to 0
            _slot.Tick(0); // Force update to trigger finish
        }

        public void Undo()
        {
            // 1. Refund the cost
            GameService.Instance.CurrencyService.AddGems(_cost);

            // 2. Restore the chest to its previous state
            _slot.RestoreUnlockingState(_previousTimeRemaining);
        }
    }
}