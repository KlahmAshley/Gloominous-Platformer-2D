using System.Collections.Generic;
using UnityEngine;
using System.Linq;



class Invoker : MonoBehaviour
{
    //THIS CODE IS FROM UNITY Level up your code with design patterns and SOLID
    private static Stack<ICommand> undoStack = new Stack<ICommand>();
    private static Stack<ICommand> redoStack = new Stack<ICommand>();
    public static void ExecuteCommand(ICommand command)
    {
        command.Execute();
        undoStack.Push(command);

        redoStack.Clear();
    }
    public static void UndoCommand()
    {
        if (undoStack.Count > 0)
        {
            ICommand activeCommand = undoStack.Pop();
            redoStack.Push(activeCommand);  
            activeCommand.Undo();
        }
    }

    public static void RedoCommand()
    {
        if(redoStack.Count > 0)
        {
            ICommand activeCommand = redoStack.Pop();
            undoStack.Push(activeCommand);
            activeCommand.Execute();
        }
    }
}








   
       