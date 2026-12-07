using UnityEngine;

public class UpgradeSpawner : MonoBehaviour
{
    public ObjectPooler objectPooler;

    public float spawnSpan = 10.5f;
    public float spawnTimer = 3f;
    private float currentSpawnTimer;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        objectPooler = GetComponent<ObjectPooler>();
        currentSpawnTimer = spawnTimer;
    }

    void FixedUpdate()
    {
        currentSpawnTimer -= Time.fixedDeltaTime;
        if(currentSpawnTimer <= 0)
        {
            SpawnUpgrade();
            currentSpawnTimer = spawnTimer;
        }
    }

    public void SpawnUpgrade()
    {
        float randPosY = Random.Range(transform.position.y - spawnSpan, transform.position.y + spawnSpan);
        GameObject newUpgrade = objectPooler.GetObjectFromPool();
        newUpgrade.transform.position = new Vector2(transform.position.x, randPosY);
        //newUpgrade.GetComponent<EnemyAI>().Spawn();
    }
}
