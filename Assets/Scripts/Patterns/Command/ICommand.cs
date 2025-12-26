// Assets/Scripts/Patterns/Command/ICommand.cs
namespace ChestSystem.Patterns.Command
{
    public interface ICommand
    {
        void Execute();
        void Undo();
    }
}