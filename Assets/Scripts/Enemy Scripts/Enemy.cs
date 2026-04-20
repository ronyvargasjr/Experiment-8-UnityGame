using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Enemy : MonoBehaviour
{
    [Header ("Movement")]
    [SerializeField] private Transform playerTarget;
    [SerializeField] protected private Vector2 chaseDirection;
    private float followAngle;
    protected private Rigidbody2D enemyRb;
    [SerializeField] private float moveSpeed;
    [SerializeField] private float chaseDistance;

    [Header ("Health")]
    private float health;
    [SerializeField] private float maxHealth;

    [Header("Loot")]
    public List<LootItem> lootTable = new List<LootItem>();

    [Header("Enemy Damage")]
    public float enemyDamage = 0f;
    public PlayerHealth playerHealth;

    // Start is called before the first frame update
    protected virtual void Start()
    {
        playerTarget = GameObject.FindGameObjectWithTag("Player").GetComponent<Transform>();
        enemyRb = GetComponent<Rigidbody2D>();
        health = maxHealth;
        playerHealth = GameObject.FindGameObjectWithTag("PlayerHealth").GetComponent<PlayerHealth>();
    }

    private void ChaseLogic()
    {
        chaseDirection = playerTarget.position - this.transform.position;

        followAngle = Mathf.Atan2(chaseDirection.y, chaseDirection.x) * Mathf.Rad2Deg;

        if (Vector2.Distance(this.transform.position, playerTarget.position) < chaseDistance)
        {
            enemyRb.velocity = chaseDirection.normalized * moveSpeed;
        }
        else
        {
            enemyRb.velocity = Vector2.zero;
        }
    }

    public void TakeDamage(float damage)
    {
        health -= damage;
        Image healthbar = transform.Find("Healthbar/Health").GetComponent<Image>();
        healthbar.fillAmount = health / maxHealth;
        if (health <= 0f)
        {
            Die();
        }
    }

    public void Die()
    {
        //Go through Loot Table
        foreach (LootItem lootItem in lootTable)
        {
            if (Random.Range(0f, 100f) <= lootItem.dropChance)
            {
                InstantiateLoot(lootItem.itemDrop);
            }
        }
        Destroy(gameObject);
    }




    public void InstantiateLoot(GameObject loot)
    {
        if (loot)
        {
            GameObject droppedLoot = Instantiate(loot, transform.position, Quaternion.identity);
        }
    }

    // Update is called once per frame
    protected virtual void Update()
    {
        ChaseLogic();

        
    }
}
