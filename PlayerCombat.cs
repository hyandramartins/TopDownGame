using UnityEngine;

public class PlayerCombat : MonoBehaviour
{
    public Animator animator;
    public Transform attackPoint;
    public LayerMask enemyLayer;

    private float timer;

    private void Update()
    {
        if (timer > 0)
        {
            timer -= Time.deltaTime;
        }
    }
    public void Attack()
    {
        if (timer <= 0)
        {
            animator.SetBool("isAttacking", true);

            timer = StatsPlayer.Instance.cooldown;
        }
    }

    public void DealDamage()
    {
        Collider2D[] enemies = Physics2D.OverlapCircleAll(attackPoint.position, StatsPlayer.Instance.weaponRange, enemyLayer);

        if (enemies.Length > 0)
        {
            enemies[0].GetComponentInParent<EnemyHealth>().ChangeHealth(-StatsPlayer.Instance.damage);
            if (enemies[0].GetComponentInParent<EnemyKnockback>())
            {
                enemies[0].GetComponentInParent<EnemyKnockback>().KnockBack(transform, StatsPlayer.Instance.knockbackForce, StatsPlayer.Instance.knockbackTime, StatsPlayer.Instance.stunTime);
            }
        }
    }

    public void FinishAttacking()
    {
        Debug.Log("Finalizando ataque!");
        Debug.Log("isAttacking antes: " + animator.GetBool("isAttacking"));
        animator.SetBool("isAttacking", false);
    }

    private void OnDrawGizmosSelected()
    {
        if (attackPoint == null) return;

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(attackPoint.position, StatsPlayer.Instance.weaponRange);
    }
}
