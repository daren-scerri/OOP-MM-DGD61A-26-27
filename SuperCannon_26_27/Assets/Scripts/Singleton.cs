using System.Collections;
using System.Collections.Generic;
using UnityEngine;

//Generic Singleton class
public class Singleton<T> : MonoBehaviour where T : Component{
    
    private static T _instance;
    public static T Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = FindAnyObjectByType<T>();
                //With this, it is not mandatory for Singleton to manually be placed in the scene
                if (_instance == null)
                {
                Debug.LogWarning("Singleton of type " + typeof(T).Name + " was not found in the scene. Creating a new instance.");
                GameObject o = new GameObject();
                o.name = typeof(T).Name;
                _instance = o.AddComponent<T>();
                }
                
            }
            return _instance;
        }
    }

    protected virtual void Awake()
    {
        if (_instance == null) _instance = this as T;
        else
        {
            Debug.LogWarning("Duplicate " + typeof(T).Name + " on '" + gameObject.name + "' destroyed.");
            Destroy(gameObject);
        }
    }
}
