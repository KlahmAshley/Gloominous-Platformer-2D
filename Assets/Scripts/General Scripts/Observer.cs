using UnityEngine;

//CODE FROM LECTURE

public abstract class Observer : MonoBehaviour
{
public abstract void Notify(Subject subject);

}
/*
ashley = (AshleyEnemy)FindObjectOfType(typeof(AshleyEnemy));
iris = (IrisEnemy)FindObjectOfType(typeof(IrisEnemy));
zach = (ZachEnemy)FindObjectOfType(typeof(ZachEnemy));
*/