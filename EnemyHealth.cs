using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    public int currentHealth;
    public Enemy enemy;
    private bool isDead;
    public delegate void MonsterDefeated(int exp);
    public static event MonsterDefeated OnMonsterDefeated;

    private void Start()
    {
        currentHealth = enemy.maxHealth;
    }
    public void ChangeHealth(int amount)
    {
        if (isDead) return;

        currentHealth = Mathf.Clamp(currentHealth + amount, 0, enemy.maxHealth);

        if (currentHealth <= 0)
        {
            gameObject.SetActive(false);
            isDead = true;
            Debug.Log("Inimigo derrotado! XP: " + enemy.expReward);
            OnMonsterDefeated?.Invoke(enemy.expReward);

            QuestController.Instance.RegisterEnemyDefeated(enemy.enemyID);

            InventoryController.Instance.DropItemFromEnemy(enemy.itemDropID, gameObject.transform);

        }
    }

    public void RespawEnemy()
    {
        currentHealth = enemy.maxHealth;
        isDead = false;
        gameObject.SetActive(true);
    }
}
