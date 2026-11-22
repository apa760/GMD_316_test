using UnityEngine;
using UnityEngine.Events;

public class PlayerStats : MonoBehaviour
{
    public UnityEvent<string> PLAYER_DIED;
    public bool isAlive = true;
    public string whoHitPlayer;

    [SerializeField] private float _health = 3f;
    public float currentHealth
    {
        get { return _health; }
        set { 
            _health = Mathf.Clamp(value, 0f, 5f);
            _health = value;
            if (_health <= 0f)
            {
                isAlive = false;
                gameObject.SetActive(false);
                PLAYER_DIED.Invoke(whoHitPlayer);
            }
        }
    }
    [SerializeField] private float _moveSpeed = 5f;
    public float currentMoveSpeed
    {
        get { return _moveSpeed; }
        set { 
            _moveSpeed = Mathf.Clamp(value, 0f, 100f);
            _moveSpeed = value;
        }
    }
    [SerializeField] private float _mechParts = 0f;
    public float currentMechParts
    {
        get { return _mechParts; }
        set {
            _mechParts = Mathf.Clamp(value, 0, 999);
            _mechParts = value; 
        }
    }


    public void OnCollisionEnter2D(Collision2D col)
    {
        if(col.gameObject.tag == "Bullet")
        {
            Bullet bullet = col.gameObject.GetComponent<Bullet>();
            whoHitPlayer = bullet.whoFired;
            currentHealth -= bullet.damage;

        }
    }

}
