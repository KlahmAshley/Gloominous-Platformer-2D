using System.Collections;
using System.Collections.Generic;
using System.Runtime.Serialization.Formatters;
using UnityEngine;

public class ToggleFunnyHat : MonoBehaviour
{// player mover type ^
    private Stack<Hats> hatStack = new Stack<Hats>();

    private Vector3 hatSpacing = new Vector3(0f, 0.32f, 0.0f); //Space Y axis needed
    private Vector3 GloomyHeight = new Vector3(0.062f, 1.255f, 0.0f);
    public GameObject funnyHat; //Hat Object
    private HatPool pool;
    public bool isBad = false;
    public Transform pTransform;

    public void Update()
    {
        if (Input.GetKeyDown(KeyCode.B))
        {
            isBad = !isBad;
        }
    }

    private void Awake()
    {
        pool = GetComponent<HatPool>();

    }
    public void HatOn()
    {
        Vector3 hatheight = (GloomyHeight + (hatStack.Count * hatSpacing));
        //if hatspace isnt at 25 then add it with # of hats in pool + hatspacing? i think idk
        if (hatStack.Count < 25)
        {
            if(!isBad)
            {
                Hats stack = pool.SpawnHat(hatheight); //where to spawn hat 
                hatStack.Push(stack);
             //   Debug.Log("Not Bad Activiated");
            }
            if (isBad)
            {
                GameObject newHat = Instantiate(funnyHat, pTransform);

                newHat.transform.localPosition = hatheight;

                Hats stack = newHat.GetComponent<Hats>();   
                hatStack.Push(stack);
             //   Debug.Log("Bad Activiated");
            }


        }
        // return funnyHat.activeSelf; //checks if hat is active for the bool//OLD CODE FOR SETTING ACTIVE/UNACTIVE
    }


    public void HatOff()
    {
        if (hatStack.Count <= 25 && hatStack.Count > 0)
        {
            if (!isBad)
            {
                Hats removed = hatStack.Pop(); //taking top hat off
                removed.ReturnToPool(); //putting that hat back into the pool 
             //   Debug.Log("Not Bad Activiated");
            }

            if(isBad)
            {
                Hats removed = hatStack.Pop();
                Destroy(removed.gameObject);
             //   Debug.Log("Bad Activiated");
            }
               
        }
    }


    //  public void Toggle(bool isHatOn) //like the move void but with toggle for hat!
    // {
    //  funnyHat.SetActive(isHatOn);  //OLD CODE FOR SETTING ACTIVE/UNACTIVE

    //   }


}
