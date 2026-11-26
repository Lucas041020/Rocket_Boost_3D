using System;
using System.Collections.Generic;
using UnityEngine;

public class ObjectPool : MonoBehaviour
{
    [SerializeField] private GameObject objectPrefab;
    [SerializeField] private int poolSize = 10;

    private readonly List<GameObject> objectPoolList = new List<GameObject>();
    private Transform stagingRoot;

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
        if (!objectPrefab)
            return null;

        if (!stagingRoot)
        {
            var staging = new GameObject("Inactive Pool Staging");
            staging.SetActive(false);
            staging.transform.SetParent(transform, false);
            stagingRoot = staging.transform;
        }

        GameObject newObject = Instantiate(objectPrefab, stagingRoot, true);
        newObject.SetActive(false);
        newObject.transform.SetParent(null, true);
        objectPoolList.Add(newObject);
        return newObject;
    }

    public GameObject GetObjectFromPool()
    {
        return GetObjectFromPool(null);
    }

    public GameObject GetObjectFromPool(Predicate<GameObject> prepare)
    {
        GameObject pooledObject = objectPoolList.Find(obj => obj && !obj.activeInHierarchy);
        if (!pooledObject)
            pooledObject = CreateNewObject();

        if (!pooledObject || (prepare != null && !prepare(pooledObject)))
            return null;

        pooledObject.SetActive(true);
        return pooledObject;
    }

    public GameObject GetObjectFromPool(Vector3 spawnPosition)
    {
        GameObject theObject = GetObjectFromPool();
        if (theObject)
            theObject.transform.position = spawnPosition;
        return theObject;
    }
}
