using UnityEngine;
using UnityEngine.Pool;

public class HatPool : MonoBehaviour
{
    //CODE FROM LECTURE AND IS PARTIALLY FROM : https://docs.unity.com/en-us/engine/6000.6/script-reference/unityengine/pool/objectpool1

    public GameObject hat;

    public Transform playerT;

    //Normal Pool
    public IObjectPool<Hats> hatPool
    {
        get
        {
            if (hatpool == null)
            {
                hatpool =
                new ObjectPool<Hats>(
                             CreatedHat,
                         OnTakeFromPool,
                       OnReturnedToPool,
                    OnDestroyPoolObject,
                                   true,
                    defaultCapacity: 25,
                            maxSize: 25
                        );
            }
            return hatpool;
        }
    }
    private IObjectPool<Hats> hatpool;

 
    private Hats CreatedHat()
    {
        GameObject p = Instantiate(hat, playerT);
        p.transform.SetParent(playerT);
        p.transform.localScale = Vector3.one;

        Hats h = p.GetComponent<Hats>();

        p.name = "FunnyHats";
        h.Pool = hatpool;

        return h;

    }
    private void OnReturnedToPool(Hats p) //On Release
    {
        p.gameObject.SetActive(false);
    }

    private void OnDestroyPoolObject(Hats p)
    {
        Destroy(p.gameObject);
    }

    private void OnTakeFromPool(Hats p) //On Get
    {
        p.gameObject.SetActive(true);
        p.transform.localPosition = Vector2.zero;
    }

    public Hats SpawnHat(Vector3 stackheight)
    {
        Hats h = hatPool.Get();
        h.transform.localPosition = stackheight;
        return h;

    }

}
