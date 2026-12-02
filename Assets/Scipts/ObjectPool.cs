using System.Collections.Generic;
using UnityEngine;

public class ObjectPool : MonoBehaviour
{
    [SerializeField] GameObject poolObject;
    [SerializeField] int poolCount = 20;
    List<GameObject> createdObjects = new();
    int index;
    
    protected virtual void Awake()
    {
        for(int i = 0; i < poolCount; i++)
        {
            CreateObject();
        }
    }
    GameObject CreateObject()
    {
        GameObject createdObject = Instantiate(poolObject, transform);
        createdObjects.Add(createdObject);
        return createdObject;
    }

    public GameObject GetObject()
    {
        for (int i = 0;i < createdObjects.Count; i++)
        {
            if (createdObjects[index].activeInHierarchy == false)
            {
                return createdObjects[index];
            }

            index++;
            if(index >= createdObjects.Count)
            {
                index = 0;
            }
        }
        return CreateObject();
    }
}
