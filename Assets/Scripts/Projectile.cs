using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Projectile : MonoBehaviour
{

    public float projectileSpeed;
    public GameObject impactEffect;
    private Rigidbody2D projectileRb;
    private PlayerShoot playerShoot;
    

    [SerializeField] private float power;

    // Start is called before the first frame update
    void Start()
    {
        playerShoot = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerShoot>();
        //projectileRb = GetComponent<Rigidbody2D>();
        //projectileRb.velocity = playerShoot.aimDirection.normalized * projectileSpeed;
        Debug.Log($"Projectile Speed Initial Value: {projectileSpeed}");
        Debug.Log($"Projectile Rigidbody Velocity: {projectileRb.velocity}");
        //Destroy(this.gameObject, 4f);
    }

    public void Initialize(Vector2 direction)
    {
        projectileRb = GetComponent<Rigidbody2D>();
        projectileRb.velocity = direction * projectileSpeed;
        Destroy(this.gameObject, 4f);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Drop"))
        {

        }
        else if (collision.gameObject.CompareTag("PlayerHealth"))
        {

        }
        else if (collision.gameObject.CompareTag("TXTTrig"))
        {

        }
        else
        {
            if (collision.gameObject.CompareTag("Enemy"))
            {
                Enemy enemy = collision.GetComponent<Enemy>();
                enemy.TakeDamage(power);
                Destroy(gameObject);
            }
            else if (collision && collision != collision.gameObject.CompareTag("Player") && collision != collision.gameObject.CompareTag("Compressor"))
            {
                Destroy(gameObject);
            }

        }

         
    }


    // Update is called once per frame
    void Update()
    {
        
    }
}
