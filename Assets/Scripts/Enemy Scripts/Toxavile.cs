using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Toxavile : Enemy
{
    private Animator toxavileAnimator;
    private SpriteRenderer toxavileSprite;
    private BoxCollider2D toxavileCollider;
    private float toxavileDamagePower;
    private bool attacking;
    private Coroutine lastCoroutine;

    protected override void Start()
    {
        base.Start();
        toxavileAnimator = GetComponent<Animator>();
        toxavileSprite = GetComponent<SpriteRenderer>();
        toxavileCollider = GetComponent<BoxCollider2D>();
        toxavileDamagePower = 1f;
    }
    private void AnimationLogic()
    {
        if (enemyRb.velocity.x > 0f)
        {
            toxavileCollider.offset = new Vector2(0.2f, -.08f);
            toxavileSprite.flipX = true;
        }
        else if (enemyRb.velocity.x < 0f)
        {
            toxavileCollider.offset = new Vector2(-0.2f, -.08f);
            toxavileSprite.flipX = false;
        }

        if (enemyRb.velocity == Vector2.zero)
        {
            toxavileAnimator.Play("toxavile_Idle");
        }
        else if (enemyRb.velocity != Vector2.zero)
        {
            toxavileAnimator.Play("toxavile_Walk");
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("PlayerHealth"))
        {

            attacking = true;
            lastCoroutine = StartCoroutine(EnemyDealDamage());
        }

    }

    private void OnTriggerStay2D(Collider2D collision)
    {
        
    }

    public IEnumerator EnemyDealDamage()
    {
        Debug.Log("EnemyDealDamage!");

        playerHealth.PlayerTakeDamage(toxavileDamagePower);

        yield return new WaitForSeconds(1.5f);
        lastCoroutine = StartCoroutine(EnemyDealDamage());

    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("PlayerHealth"))
        {
            StopCoroutine(lastCoroutine);
        }

    }

    private void AttackLogic()
    {
        if (attacking)
        {
            StartCoroutine(EnemyDealDamage());
        }
        else if (!attacking)
        {
            StopCoroutine(EnemyDealDamage());
        }
    }

    protected override void Update()
    {
        base.Update();
        AnimationLogic();
        //AttackLogic();
    }
}
