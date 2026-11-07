using System.Collections;
using UnityEngine;

public class EnemyKnockback : MonoBehaviour
{
    private Rigidbody2D enemyRigidbody;
    private EnemyMove enemyMove;

    void Start()
    {
        enemyRigidbody = GetComponent<Rigidbody2D>();
        enemyMove = GetComponent<EnemyMove>();
    }

    public void KnockBack(Transform playerTransform, float knockbackForce, float knockbackTime, float stunTime)
    {
        enemyMove.ChangeState(EnemyState.Knockback);
        StartCoroutine(StunTimer(knockbackTime, stunTime));
        Vector2 direction = (transform.position - playerTransform.position).normalized;
        enemyRigidbody.linearVelocity = direction * knockbackForce;
        Debug.Log("Knockback apply");
    }

    IEnumerator StunTimer(float knockbackTime, float stunTime)
    {
        yield return new WaitForSeconds(knockbackTime);
        enemyRigidbody.linearVelocity = Vector2.zero;
        yield return new WaitForSeconds(stunTime); 
        enemyMove.ChangeState(EnemyState.Idle);
    }
}
