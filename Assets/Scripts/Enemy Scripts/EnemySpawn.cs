using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

public class EnemySpawn : MonoBehaviour, ICompressable
{
    [SerializeField] private GameObject enemyPrefab;

    [SerializeField] private float minSpawnTime;
    [SerializeField] private float maxSpawnTime;
    private float timeUntilSpawn;

    [SerializeField] private Animator spawnAnimator;
    [SerializeField] private SpriteRenderer spawnSprite;

    [SerializeField] private bool enemyNear;
    [SerializeField] private bool playerNear;

    private GameManager gameManager;


    public event Action OnSpawnCompress;
    // Start is called before the first frame update
    void Start()
    {
        spawnAnimator = GetComponent<Animator>();
        spawnSprite = GetComponent<SpriteRenderer>();
        SetSpawnTime();
        
        gameManager = GameObject.Find("Game Manager").GetComponent<GameManager>();
        gameManager.RegisterSpawn();
    }

    private void AnimationLogic()
    {
        spawnAnimator.SetBool("spawn", true);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Enemy"))
        {
            enemyNear = true;
        }
        
        if (collision.gameObject.CompareTag("Player"))
        {
            playerNear = true;
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Enemy"))
        {
            enemyNear = false;
        }

        if (collision.gameObject.CompareTag("Player"))
        {
            playerNear = false;
        }
    }

    private void SetSpawnTime()
    {
        timeUntilSpawn = UnityEngine.Random.Range(minSpawnTime, maxSpawnTime);
    }

    private void SpawnLogic()
    {
        if (!enemyNear && !playerNear)
        {
            timeUntilSpawn -= Time.deltaTime;

            if (timeUntilSpawn <= 0f)
            {
                
                Instantiate(enemyPrefab, this.transform.position, Quaternion.identity);
                SetSpawnTime();
            }
        }
        else
        {

        }

    }

    // Update is called once per frame
    void Update()
    {
        SpawnLogic();
    }

    public void Compress()
    {
        //OnSpawnCompress?.Invoke();
        StartCoroutine(DestroyCompressedSpawn());
    }

    IEnumerator DestroyCompressedSpawn()
    {
        yield return new WaitForSeconds(0.5f);
        Debug.Log("Compressed!");
        gameManager.UnregisterSpawn();
        Destroy(gameObject);
    }
}
