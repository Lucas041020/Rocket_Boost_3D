using System;
using System.Collections.Generic;
using UnityEngine;

public class ObjectPool : MonoBehaviour
{
    [SerializeField] private GameObject objectPrefab;
    [SerializeField] private int poolSize = 10;

    private List<GameObject> objectPoolList = new List<GameObject>();

    public void Start()
    {
        CreatePool();
    }

    private void CreatePool()
    {
        for(int i =0; i < poolSize; i++)
        {
            CreateNewObject();
        }
    }

    /// <summary>
    /// Instantiate new Object and add it to the pool list
    /// </summary>
    /// <returns>GameObject</returns>
    private GameObject CreateNewObject()
    {
        GameObject newObject = Instantiate(objectPrefab);
        newObject.SetActive(false);
        objectPoolList.Add(newObject);
        return newObject;
    }

    public GameObject GetObjectFromPool()
    {
        GameObject theObject = objectPoolList.Find(obj => !obj.activeInHierarchy);

        if(theObject == null)
        {
            theObject = CreateNewObject();
        }

        theObject.SetActive(true);
        return theObject;
    }

    public GameObject GetObjectFromPool(Vector3 spawnPosition)
    {
        GameObject theObject = GetObjectFromPool();
        theObject.transform.position = spawnPosition;
        return theObject;
    }
}
