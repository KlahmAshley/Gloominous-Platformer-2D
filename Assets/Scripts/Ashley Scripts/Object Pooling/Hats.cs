using UnityEngine;
using UnityEngine.Pool;

public class Hats : MonoBehaviour
{
    public IObjectPool<Hats> Pool { get; set; }

    public void ReturnToPool()
    {
        Pool.Release(this);
    }

}