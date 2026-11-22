using UnityEngine;

public class Bullet : MonoBehaviour
{
    private Rigidbody2D rb;

    [SerializeField] private float _bulletSpeed;
    public float currentBulletSpeed;
    public float damage;
    public float xDirection = 1.0f;

    public float lifespan = 3.0f;

    public string whoFired = "";


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = gameObject.GetComponent<Rigidbody2D>();


        SetBulletData();
    }


    void FixedUpdate()
    {
        if(rb != null)
        {
            rb.MovePosition(rb.position + new Vector2(xDirection, 0) * currentBulletSpeed * Time.fixedDeltaTime);
        }

        lifespan -= Time.fixedDeltaTime;
        if(lifespan < 0)
        {
            Destroy(gameObject);
        }
        
    }

    public void SetBulletData()
    {
        currentBulletSpeed = _bulletSpeed;
    }

    public void OnCollisionEnter2D(Collision2D collider)
    {
        Destroy(gameObject);
    }
}
