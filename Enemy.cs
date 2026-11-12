using UnityEngine;

[CreateAssetMenu(fileName = "Enemy", menuName = "Enemy")]
public class Enemy : ScriptableObject
{
    public int expReward;
    public string enemyID;
    public int maxHealth;

    public float moveSpeed;

    public int damage;
    public float attackCooldown;

    public float knockbackForce;
    public float stunTime;

    public float weaponRange;
    public float playerDetectRange;

    public int itemDropID;

    public bool chasingPlayer;
    public bool contactDamage;

}
