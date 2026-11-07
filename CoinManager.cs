using TMPro;
using Unity.VisualScripting;
using UnityEngine;

public class CoinManager : MonoBehaviour
{
    public static CoinManager Instance { get; private set; }
    public TMP_Text coinText;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else
            Destroy(gameObject);
    }

    void Start()
    {
        UpdateUI();
    }

    public void GainCoin(int amount)
    {
        StatsPlayer.Instance.coinAmount += amount;
        
        UpdateUI();
    }

    public void UpdateUI()
    {
        coinText.text = $"{StatsPlayer.Instance.coinAmount}";
    }
}
