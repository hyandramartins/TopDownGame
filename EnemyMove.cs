using JetBrains.Annotations;
using Unity.VisualScripting;
using UnityEngine;

public class EnemyMove : MonoBehaviour
{
    private Rigidbody2D enemyRigidbody;
    private EnemyState enemyState;
    public EnemyState CurrentState => enemyState;
    public Enemy enemy;
    private Transform playerTransform;

    // public float moveSpeed = 2f;
    // public float attackRange = 1f;
    // public float attackCooldown = 2f;
    // public float playerDetectRange = 5;
    // public bool chasingPlayer;
    public Transform detectionPoint;
    public LayerMask playerLayer;

    private float attackCooldownTimer;

    private Animator animator;
    private float lastInputX;
    private float lastInputY;

    void Start()
    {
        enemyRigidbody = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        //ChangeState(EnemyState.Idle);
    }

    void FixedUpdate()
    {
        if (PauseController.IsGamePaused)
        {
            ChangeState(EnemyState.Idle);
            StopChasing();

            return;
        }
        if (enemyState != EnemyState.Knockback)
        {
            if (enemy.chasingPlayer == true)
            {
                CheckForPlayer();

                if (attackCooldownTimer > 0)
                {
                    attackCooldownTimer -= Time.fixedDeltaTime;
                }
                if (enemyState == EnemyState.Chasing)
                {
                    ChansingPlayer();
                }
                else if (enemyState == EnemyState.Attacking)
                {
                    enemyRigidbody.linearVelocity = Vector2.zero;
                }
            }
        }
    }

    public void ChangeState(EnemyState state)
    {
        enemyState = state;

        animator.SetBool("isWalking", state == EnemyState.Chasing);
        animator.SetBool("isAttacking", state == EnemyState.Attacking);

    }

    private void ChansingPlayer()
    {
        if (enemy.chasingPlayer == true)
        {
            Vector2 direction = (playerTransform.position - transform.position).normalized;

            if (direction.magnitude > 0f)
            {
                lastInputX = direction.x;
                lastInputY = direction.y;
            }

            enemyRigidbody.linearVelocity = direction * enemy.moveSpeed;

            //transform.position = Vector2.MoveTowards(transform.position, target.position, moveSpeed * Time.deltaTime);
            animator.SetFloat("InputX", direction.x);
            animator.SetFloat("InputY", direction.y);
        }
        //animator.SetBool("isWalking", direction.magnitude > 0f);
    }
    public void StopChasing()
    {
        animator.SetFloat("LastInputX", lastInputX);
        animator.SetFloat("LastInputY", lastInputY);
    }

    private void CheckForPlayer()
    {
        Collider2D[] hits = Physics2D.OverlapCircleAll(detectionPoint.position, enemy.playerDetectRange, playerLayer);

        if (hits.Length > 0)
        {
            playerTransform = hits[0].transform;
            if (Vector2.Distance(transform.position, playerTransform.position) <= enemy.weaponRange && attackCooldownTimer <= 0)
            {
                attackCooldownTimer = enemy.attackCooldown;
                StopChasing();
                ChangeState(EnemyState.Attacking);
            }
            else if (Vector2.Distance(transform.position, playerTransform.position) > enemy.weaponRange && enemyState != EnemyState.Attacking)
            {
                ChangeState(EnemyState.Chasing);
            }
        }
        else
        {
            enemyRigidbody.linearVelocity = Vector2.zero;
            StopChasing();
            ChangeState(EnemyState.Idle);
        }

    }
    private void OnDrawGizmosSelected()
    {
        if (detectionPoint == null) return;

        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(detectionPoint.position, enemy.playerDetectRange);
    }
}

public enum EnemyState { Idle, Chasing, Attacking, Knockback }