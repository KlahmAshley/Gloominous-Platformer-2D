using UnityEngine;

[CreateAssetMenu(fileName = "ObjectFactory", menuName = "Scriptable Objects/ObjectFactory")]
public class ObjectFactory : ScriptableObject
{
    [SerializeField] private GameObject prefab;

    public GameObject Create()
    {
        return Instantiate(prefab);
    }
}
