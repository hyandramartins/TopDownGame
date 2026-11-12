using UnityEngine;

public class EnemyCombat : MonoBehaviour
{
    // public int damage = 1;
    // public float weaponRange;
    // public float knockbackForce;
    // public float stunTime;
    public Transform attackPoint;
    public LayerMask playerLayer;
    public Enemy enemy;

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            // PlayerHealth playerHealth = collision.gameObject.GetComponent<PlayerHealth>();
            // if (playerHealth != null)
            // {
            //     Debug.Log("Player hit by enemy");
            //     playerHealth.ChangeHealth(-enemy.damage);
            // }
            if (enemy.contactDamage)
            {
                Attack();
            }
        }
        else
        {
            return;
        }
    }

    public void Attack()
    {
        Collider2D[] hits = Physics2D.OverlapCircleAll(
            attackPoint.position,
            enemy.weaponRange,
            playerLayer
        );

        if (hits.Length > 0)
        {
            PlayerHealth playerHealth = hits[0].GetComponentInParent<PlayerHealth>();
            MovePlayer movePlayer = hits[0].GetComponentInParent<MovePlayer>();

            if (playerHealth != null && movePlayer != null)
            {
                playerHealth.ChangeHealth(-enemy.damage);
                movePlayer.Knockback(transform, enemy.knockbackForce, enemy.stunTime);
            }
        }
    }
    private void OnDrawGizmosSelected()
    {
        if (attackPoint == null) return;

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(attackPoint.position, enemy.weaponRange);
    }
}
