using System.Collections.Generic;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [SerializeField] ObjectFactory ashleyFactory;
    [SerializeField] ObjectFactory irisFactory;
    [SerializeField] ObjectFactory zachFactory;
    [SerializeField] List<Vector3> ashleys;
    [SerializeField] List<Vector3> irises;
    [SerializeField] List<Vector3> zachs;

    private void Awake()
    {
        foreach (var s in ashleys)
        {
            ashleyFactory.Create(s);
        }
        foreach (var s in irises)
        {
            irisFactory.Create(s);
        }
        foreach (var s in zachs)
        {
            zachFactory.Create(s);
        }
    }
}
