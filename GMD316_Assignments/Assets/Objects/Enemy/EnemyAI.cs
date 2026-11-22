using UnityEngine;
using UnityEngine.Events;

public class EnemyAI : MonoBehaviour
{
    Rigidbody2D rb;

    public string enemyName;

    public float maxHealth = 10f;
    private float currentHealth;

    public float moveSpeed = 10f;
    public float moveSpan = 10f;

    private Vector2 initialPosition;
    private Vector2 newPosition;

    private bool canAttack;
    public float attackTimer = 3f;
    private float currentTimer;
    public Transform firePoint;

    public GameObject bullet;
    public GameObject exploParticles;

    public enum ENEMYSTATE
    {
        Spawned,
        Ready,
        MoveUp,
        MoveDown,
        Dead
    }
    public ENEMYSTATE currentState;

    public UnityEvent DIED;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        Spawn();
    }

    public void Spawn()
    {
        float randPosX = Random.Range(transform.position.x - 25, transform.position.x - 5);
        initialPosition = new Vector2(randPosX, transform.position.y);
        currentTimer = attackTimer;
        currentState = ENEMYSTATE.Spawned;
        currentHealth = maxHealth;
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        currentTimer -= Time.fixedDeltaTime;
        if(currentTimer <= 0)
        {
            Fire();
            currentTimer = attackTimer;
        }

        switch (currentState)
        {
            case ENEMYSTATE.Spawned:
                canAttack = false;
                newPosition = Vector2.MoveTowards(transform.position, initialPosition, moveSpeed * Time.fixedDeltaTime);
                rb.MovePosition(newPosition);
                if(transform.position.x == initialPosition.x)
                {
                    currentState = ENEMYSTATE.Ready;
                }
                break;
            
            case ENEMYSTATE.Ready:
                canAttack = true;
                currentState = ENEMYSTATE.MoveUp;
                break;

            case ENEMYSTATE.MoveUp:
                newPosition = Vector2.MoveTowards(transform.position, new Vector2(transform.position.x, initialPosition.y + moveSpan), moveSpeed * Time.fixedDeltaTime);
                rb.MovePosition(newPosition);
                if(transform.position.y >= initialPosition.y + moveSpan)
                {
                    currentState = ENEMYSTATE.MoveDown;
                }
                break;

            case ENEMYSTATE.MoveDown:
                newPosition = Vector2.MoveTowards(transform.position, new Vector2(transform.position.x, initialPosition.y - moveSpan), moveSpeed * Time.fixedDeltaTime);
                rb.MovePosition(newPosition);
                if(transform.position.y <= initialPosition.y - moveSpan)
                {
                    currentState = ENEMYSTATE.MoveUp;
                }
                break;

            default:
                break;
        }
    }

    private void Fire()
    {
        GameObject newBullet = Instantiate(bullet, firePoint.position, Quaternion.identity);
        newBullet.GetComponent<Bullet>().whoFired = enemyName;
        //gunSmokeParticles.Play();
    }

    private void TakeDamage(float damageValue)
    {
        currentHealth -= damageValue;
        if(currentHealth <= 0)
        {
            DIED.Invoke();
            gameObject.SetActive(false);
            currentState = ENEMYSTATE.Dead;
            Instantiate(exploParticles, transform.position, Quaternion.identity);
            GameObject.FindWithTag("MainCamera").GetComponent<CameraShake>().TriggerShake();
        }
    }

    public void OnCollisionEnter2D(Collision2D col)
    {
        if(col.gameObject.tag == "Player")
        {
            TakeDamage(99);
        }
        if(col.gameObject.tag == "Bullet")
        {
            TakeDamage(col.gameObject.GetComponent<Bullet>().damage);
        }
    }
}
