using UnityEngine;

public class Upgrade : MonoBehaviour
{


    public float moveSpeed = 15f;

    private Vector2 newPosition;

    private Rigidbody2D rb;

    public WeaponObject weaponObject;

    public SpriteRenderer spriteRenderer;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer.sprite = weaponObject.weaponSprite;
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        newPosition = Vector2.MoveTowards(transform.position, new Vector2(-50, transform.position.y), moveSpeed * Time.fixedDeltaTime);
        rb.MovePosition(newPosition);
    }

    public void OnCollisionEnter2D(Collision2D col)
    {
        if(col.gameObject.tag == "Player")
        {
            col.gameObject.GetComponent<WeaponSystem>().GetNewWeapon(weaponObject);
            gameObject.SetActive(false);
        }
    }
}
