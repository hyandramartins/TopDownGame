using UnityEngine;

public class RegionEnemies : MonoBehaviour
{
    private EnemyHealth[] enemies;

    private void Awake()
    {
        enemies = GetComponentsInChildren<EnemyHealth>(true);
    }

    public void ResetEnemies()
    {
        foreach (EnemyHealth enemy in enemies)
        {
            enemy.RespawEnemy();
        }
    }
}