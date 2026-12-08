using Cinemachine;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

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

    public void HackerHealth(InputAction.CallbackContext context)
    {
        if(StatsPlayer.Instance.maxHealth >= 500)
            return;
        StatsPlayer.Instance.maxHealth = 500;
        ChangeHealth(StatsPlayer.Instance.maxHealth);
        Debug.Log("Health Hekead for 500");
    }

    public void ChangeHealth(int amount)
    {
        StatsPlayer.Instance.currentHealth = Mathf.Clamp(StatsPlayer.Instance.currentHealth + amount, 0, StatsPlayer.Instance.maxHealth);
        textHealthAnimator.Play("TextHealth");

        UpdateUI();

        if (StatsPlayer.Instance.currentHealth == 0)
        {
            //gameObject.SetActive(false);
            player.transform.position = respawVilaElden.position;
            CinemachineConfiner confiner = FindAnyObjectByType<CinemachineConfiner>();
            StatsPlayer.Instance.currentHealth = StatsPlayer.Instance.maxHealth;
            UpdateUI();

            confiner.m_BoundingShape2D = respawVilaElden.GetComponentInParent<PolygonCollider2D>();
        }
    }

    public void UpdateUI()
    {
        healthText.text = $"HP: {StatsPlayer.Instance.currentHealth}/{StatsPlayer.Instance.maxHealth}";
    }
}
