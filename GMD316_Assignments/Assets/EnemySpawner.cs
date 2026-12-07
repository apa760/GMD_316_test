using UnityEngine;

public class EnemySpawner : MonoBehaviour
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
            SpawnEnemy();
            currentSpawnTimer = spawnTimer;
        }
    }

    public void SpawnEnemy()
    {
        float randPosY = Random.Range(transform.position.y - spawnSpan, transform.position.y + spawnSpan);
        GameObject newEnemy = objectPooler.GetObjectFromPool();
        newEnemy.transform.position = new Vector2(transform.position.x, randPosY);
        newEnemy.GetComponent<EnemyAI>().Spawn();
    }
}
