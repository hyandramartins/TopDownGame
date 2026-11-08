using TMPro;
using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    public TMP_Text healthText;
    public Animator textHealthAnimator;
   
    private void Start()
    {
        healthText.text = $"HP: {StatsPlayer.Instance.currentHealth}/{StatsPlayer.Instance.maxHealth}";
    }

    public void ChangeHealth(int amount)
    {
        StatsPlayer.Instance.currentHealth = Mathf.Clamp(StatsPlayer.Instance.currentHealth + amount, 0, StatsPlayer.Instance.maxHealth);
        textHealthAnimator.Play("TextHealth");

        UpdateUI();

        if(StatsPlayer.Instance.currentHealth <= 0)
        {
            gameObject.SetActive(false);
            return;
        }
    }

    public void UpdateUI()
    {
        healthText.text = $"HP: {StatsPlayer.Instance.currentHealth}/{StatsPlayer.Instance.maxHealth}";
    }
}
