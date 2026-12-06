using System.Collections;
using UnityEngine;
using UnityEngine.UIElements;

public class WaypointAndAttack : MonoBehaviour
{
    EnemyMove enemyMove;
    public Transform fatherWaypoint;
    public float waitTime = 2f;
    public bool loopWaypoints = true;
    public Enemy enemy;

    private Transform[] waypoints;
    private int currentWaypoinIndex;
    private bool isWaiting;

    private Animator animator;
    private float lastInputX;
    private float lastInputY;

    void Start()
    {
        enemyMove = GetComponent<EnemyMove>();
        animator = GetComponent<Animator>();
        waypoints = new Transform[fatherWaypoint.childCount];

        for (int i = 0; i < fatherWaypoint.childCount; i++)
        {
            waypoints[i] = fatherWaypoint.GetChild(i);
        }
    }

    void Update()
    {
        if (PauseController.IsGamePaused)
        {
            enemyMove.ChangeState(EnemyState.Idle);
            enemyMove.StopChasing();

            return;
        }
        if (enemyMove.CurrentState == EnemyState.Idle)
        {
            MoveToWaypoint();
        }

    }

    void MoveToWaypoint()
    {
        Transform target = waypoints[currentWaypoinIndex];
        Vector2 direction = (target.position - transform.position).normalized;

        if (direction.magnitude > 0f)
        {
            lastInputX = direction.x;
            lastInputY = direction.y;
        }

        transform.position = Vector2.MoveTowards(transform.position, target.position, enemy.moveSpeed * Time.deltaTime);
        animator.SetFloat("InputX", direction.x);
        animator.SetFloat("InputY", direction.y);
        animator.SetBool("isWalking", direction.magnitude > 0f);

        if (Vector2.Distance(transform.position, target.position) < 0.1f && !isWaiting)
        {
            StartCoroutine(WaitAtWaypoint());
        }
    }

    IEnumerator WaitAtWaypoint()
    {
        isWaiting = true;
        animator.SetBool("isWalking", false);
        yield return new WaitForSeconds(waitTime);

        enemyMove.StopChasing();

        currentWaypoinIndex = loopWaypoints ? (currentWaypoinIndex + 1) % waypoints.Length : Mathf.Min(currentWaypoinIndex + 1, waypoints.Length - 1);

        isWaiting = false;
    }
}