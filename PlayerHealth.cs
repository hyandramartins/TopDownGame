using Cinemachine;
using TMPro;
using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    public TMP_Text healthText;
    public Animator textHealthAnimator;
    public Transform respawVilaElden;
    public Rigidbody2D player;

    private void Start()
    {
        healthText.text = $"HP: {StatsPlayer.Instance.currentHealth}/{StatsPlayer.Instance.maxHealth}";

    }

    public void ChangeHealth(int amount)
    {
        StatsPlayer.Instance.currentHealth = Mathf.Clamp(StatsPlayer.Instance.currentHealth + amount, 0, StatsPlayer.Instance.maxHealth);
        textHealthAnimator.Play("TextHealth");

        UpdateUI();

        if (StatsPlayer.Instance.currentHealth <= 0)
        {
            //gameObject.SetActive(false);
            player.transform.position = respawVilaElden.position;
            CinemachineConfiner confiner = FindAnyObjectByType<CinemachineConfiner>();
            StatsPlayer.Instance.currentHealth = StatsPlayer.Instance.maxHealth;
            UpdateUI();

            confiner.m_BoundingShape2D = respawVilaElden.GetComponentInParent<PolygonCollider2D>();
            return;
        }
    }

    public void UpdateUI()
    {
        healthText.text = $"HP: {StatsPlayer.Instance.currentHealth}/{StatsPlayer.Instance.maxHealth}";
    }
}
