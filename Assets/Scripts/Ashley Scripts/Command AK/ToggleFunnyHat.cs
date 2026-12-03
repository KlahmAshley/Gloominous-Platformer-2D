using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ToggleFunnyHat : MonoBehaviour
{// player mover type ^
    private Stack<Hats> hatStack = new Stack<Hats>();

    private Vector2 hatSpacing = new Vector2(0f, 0.32f); //Space Y axis needed
    private Vector2 GloomyHeight = new Vector2(0.062f, 1.255f);
    public GameObject funnyHat; //Hat Object
    private HatPool pool;

    private void Awake()
    {
        pool = GetComponent<HatPool>();
    }
    public void HatOn()
    {
        //if hatspace isnt at 25 then add it with # of hats in pool + hatspacing? i think idk
        if (hatStack.Count < 25)
        {
           Hats stack = pool.SpawnHat(GloomyHeight + (hatStack.Count * hatSpacing));
           hatStack.Push(stack);
        }
       // return funnyHat.activeSelf; //checks if hat is active for the bool//OLD CODE FOR SETTING ACTIVE/UNACTIVE
    }


    public void HatOff()
    {
        if (hatStack.Count <= 25 && hatStack.Count > 0)
        {
           Hats removed = hatStack.Pop();
           removed.ReturnToPool();
        }
    }


    //  public void Toggle(bool isHatOn) //like the move void but with toggle for hat!
    // {
    //  funnyHat.SetActive(isHatOn);  //OLD CODE FOR SETTING ACTIVE/UNACTIVE

    //   }


}
