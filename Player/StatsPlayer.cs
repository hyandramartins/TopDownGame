using UnityEngine;
using System;
using System.Collections.Generic;

public class StatsPlayer : MonoBehaviour
{
    public static StatsPlayer Instance { get; private set; }

    [Header("Identity Player")]
    public string id;

    [Header("Combat Stats")]
    public int damage;
    public float weaponRange;
    public float cooldown = 2;
    public float knockbackForce;
    public float knockbackTime;
    public float stunTime;

    [Header("Movement Stats")]
    public float speed;

    [Header("Health Stats")]
    public int maxHealth;
    public int currentHealth;

    [Header("Experience Stats")]
    public int level;
    public int currentExp;
    public int expToLevel;

    [Header("Coin Stats")]
    public int coinAmount;

    public List<string> unlockedAreas = new List<string>();

    void Awake()
    {
        if (Instance == null) Instance = this;
        else
            Destroy(gameObject);

        if (string.IsNullOrEmpty(id))
        {
            id = Guid.NewGuid().ToString();
        }
    }

    public SaveDataplayer GetStatsPlayer()
    {
        SaveDataplayer data = new SaveDataplayer();

        data.id = id;
        data.damage = damage;


        data.maxHealth = maxHealth;
        data.currentHealth = currentHealth;

        data.level = level;
        data.currentExp = currentExp;
        data.expToLevel = expToLevel;

        data.coinAmount = coinAmount;
        data.unlockedAreas = unlockedAreas;

        return data;
    }

    public void SetStatsPlayer(SaveDataplayer data)
    {
        id = data.id;
        damage = data.damage;

        maxHealth = data.maxHealth;
        currentHealth = data.currentHealth;

        level = data.level;
        currentExp = data.currentExp;
        expToLevel = data.expToLevel;

        coinAmount = data.coinAmount;
        unlockedAreas = data.unlockedAreas ?? new List<string>();
    }

    public void ResetStatsPlayer()
    {
        id = Guid.NewGuid().ToString();
        damage = 1;

        maxHealth = 5;
        currentHealth = 5;

        level = 1;
        currentExp = 0;
        expToLevel = 10;

        coinAmount = 10;
        unlockedAreas = new List<string>{"Vila de Elden", "Floresta Sombria"};
    }
}
