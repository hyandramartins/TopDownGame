using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
public class ExpManager : MonoBehaviour
{
    public static ExpManager Instance { get; private set; }

    public Slider expSlider;
    public TMP_Text currentLevelText;
    public float expGrowthMultiplier = 1.2f; //20% more XP each level
    private PlayerHealth playerHealth;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else
            Destroy(gameObject);
    }
    void Start()
    {   
        playerHealth = FindAnyObjectByType<PlayerHealth>();
        UpdateUI();
    }
    // void Update()
    // {
    //     if (Keyboard.current.spaceKey.wasPressedThisFrame)
    //     {
    //         GainExperience(2);
    //     }
    // }

    private void OnEnable()
    {
        EnemyHealth.OnMonsterDefeated += GainExperience;
    }

    private void OnDisable()
    {
        EnemyHealth.OnMonsterDefeated -= GainExperience;
    }
    public void GainExperience(int amount)
    {
        StatsPlayer.Instance.currentExp += amount;
        while (StatsPlayer.Instance.currentExp >= StatsPlayer.Instance.expToLevel)
        {
            LevelUp();
        }
        UpdateUI();
    }

    private void LevelUp()
    {
        StatsPlayer.Instance.level++;
        StatsPlayer.Instance.currentExp -= StatsPlayer.Instance.expToLevel;
        StatsPlayer.Instance.expToLevel = Mathf.RoundToInt(StatsPlayer.Instance.expToLevel * expGrowthMultiplier);
        if (StatsPlayer.Instance.level % 5 == 0)
        {
            StatsPlayer.Instance.damage++;
            StatsPlayer.Instance.maxHealth++;
            playerHealth.UpdateUI();
        }
    }

    public void UpdateUI()
    {
        expSlider.maxValue = StatsPlayer.Instance.expToLevel;
        expSlider.value = StatsPlayer.Instance.currentExp;
        currentLevelText.text = "Level: " + StatsPlayer.Instance.level;
    }

}
