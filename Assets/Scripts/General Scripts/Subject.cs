using System;
using System.Collections;
using UnityEngine;

//CODE FROM LECTURE

public abstract class Subject : MonoBehaviour
{
    private readonly
    ArrayList _observers = new ArrayList();
    protected void Attach(Enemy observer)
    {
        _observers.Add(observer);
    }
    protected void Detach(Enemy observer)
    {
        _observers.Remove(observer);
    }
    protected void NotifyObservers()
    {
        foreach (Enemy observer in _observers)
        {
            observer.Notify(this);
        }
    }
}

