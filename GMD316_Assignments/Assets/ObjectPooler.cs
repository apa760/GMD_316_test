using UnityEngine;
using System.Collections.Generic;

public class ObjectPooler : MonoBehaviour
{

    public GameObject objectToPool;
    public List<GameObject> objectsToPool = new List<GameObject>();
    public int poolSize;
    public List<GameObject> objectPool = new List<GameObject>();

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if(objectsToPool.Count == 0)
        {
            InitializePool(objectToPool, poolSize);
        }
        else
        {
            foreach (GameObject obj in objectsToPool)
            {
                InitializePool(obj, poolSize);
            }
            
        }
        
    }


    void InitializePool(GameObject pooledObject, int poolSizeGiven)
    {
        for (int i = 0; i < poolSizeGiven; i++)
        {
            GameObject newObject = Instantiate(pooledObject);
            newObject.SetActive(false);
            objectPool.Add(newObject);
        }
    }

    public GameObject GetObjectFromPool()
    {
        foreach (GameObject obj in objectPool)
        {
            if (!obj.activeInHierarchy)
            {
                obj.SetActive(true);
                return obj;
            }

        }

        GameObject newObject;
        if(objectsToPool.Count == 0)
        {
            newObject = Instantiate(objectToPool);
        }
        else
        {
            int randObj = Random.Range(0, objectsToPool.Count - 1);
            newObject = Instantiate(objectsToPool[randObj]);
        }
        objectPool.Add(newObject);
        newObject.SetActive(true);

        return newObject;
    }

    public void ReturnObjectToPool(GameObject objectToPool)
    {
        objectToPool.SetActive(false);
    }

    public void KillPool()
    {
        foreach (GameObject obj in objectPool)
        {
            if (obj.activeInHierarchy)
            {
                obj.SetActive(false);
            }

        }
    }
}
