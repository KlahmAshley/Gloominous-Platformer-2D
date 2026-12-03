using UnityEngine;

public class CommandTest : MonoBehaviour
{//THIS CODE IS FROM UNITY Level up your code with design patterns and SOLID
    public ToggleFunnyHat toggleFunnyHat;

    void Update()
    {
        if(Input.GetKeyDown(KeyCode.L))
        {
            ICommand command = new HatCommand(toggleFunnyHat);
            Invoker.ExecuteCommand(command); //making the hat show uppp
           // Debug.Log("L on Frame: " + Time.frameCount); //see what frame L was pressed

        }

        if (Input.GetKeyDown(KeyCode.H))
        {
            Invoker.UndoCommand();
          //  Debug.Log("H on Frame: " + Time.frameCount); //see what frame H was pressed
        }
    }


}
