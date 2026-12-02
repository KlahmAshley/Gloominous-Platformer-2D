using System.Collections.Generic;
using UnityEngine;

//https://www.youtube.com/watch?v=3EGXrJRCWLg: reference for object pooling

public class ObjectPool : MonoBehaviour
{
    [SerializeField] public ObjectFactory Factory;
    private Queue<GameObject> objectPool = new Queue<GameObject>();
    public bool isBad = false;

    public void Update()
    {
        if (Input.GetKeyDown(KeyCode.B))
        {
            isBad = !isBad;
        }
    }
    public GameObject GetObject(MonoBehaviour type)
    {
        if (objectPool.Count > 0)
        {
            GameObject obj = objectPool.Dequeue();
            obj.SetActive(true);
            return obj;
        }
        else
        {
            GameObject obj = Factory.Create();
            obj.AddComponent(type.GetType());
            return obj;
        }
        //else
        //{
        //    return Instantiate(projectilePrefab);
        //}
    }

    public void ReturnObject(GameObject obj)
    {
        if (!isBad)
        {
            obj.SetActive(false);
            objectPool.Enqueue(obj);
        }
        else
        {
            Destroy(obj);
        }
    }
}
