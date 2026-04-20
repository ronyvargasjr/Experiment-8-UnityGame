using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;

public class PlayerHealth : MonoBehaviour
{
    [Header("Health")]
    private float playerHealth;
    [SerializeField] private float playerMaxHealth = 4f;
    private GameObject player;
    public Image playerHealthBar;

    [SerializeField] private ShardTXT shardTXT;

    private GameManager gameManager;

    private void Start()
    {
        playerHealth = playerMaxHealth;
        player = GameObject.FindGameObjectWithTag("Player");
        playerHealthBar = GameObject.FindGameObjectWithTag("PlayerHealthBar").GetComponent<Image>();
        gameManager = GameObject.Find("Game Manager").GetComponent<GameManager>();
    }

    public void PlayerTakeDamage(float damage)
    {
        playerHealth -= damage;
        StartCoroutine(DamageEffect());
        playerHealthBar.fillAmount = playerHealth / playerMaxHealth;
        if (playerHealth <= 0f)
        {
            gameManager.GameOver();
        }
        Debug.Log(playerHealth);
    }

    public void Heal(InputAction.CallbackContext ctx)
    {
        if (ctx.performed)
        {
            if (playerHealth != 4f)
            {
                if (shardTXT.shardCount >= 1f)
                {
                    shardTXT.shardCount -= 1f;
                    shardTXT.UpdateShardTXT();
                    playerHealth++;
                    playerHealthBar.fillAmount = playerHealth / playerMaxHealth;


                    Debug.Log("Player Healed!");
                    Debug.Log($"Player Health: {playerHealth}");
            }
                else
                {

                }
            }
        }

    }

    public void PlayerDie()
    {
        Time.timeScale = 0f;

        /*
        //Turns off the sprite renderer of player and its childrend (does not destroy).
        foreach (Renderer r in player.GetComponentsInChildren<Renderer>())
        {
            //r.enabled = false; 
        }

        player.GetComponent<PlayerMove>().enabled = false;
        player.GetComponent<PlayerShoot>().enabled = false;
        */
    }

    IEnumerator DamageEffect()
    {
        player.GetComponent<SpriteRenderer>().color = Color.red;
        yield return new WaitForSeconds(0.25f);
        player.GetComponent<SpriteRenderer>().color = Color.white;
    }
}
