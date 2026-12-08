using TMPro;
using UnityEngine.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

public class Item : MonoBehaviour
{
    public int ID;
    public string Name;
    public int amount = 1;

    private TMP_Text amountText;
    private PlayerHealth playerHealth;
    private MovePlayer movePlayer;

    private void Awake()
    {
        amountText = GetComponentInChildren<TMP_Text>();
        playerHealth = FindAnyObjectByType<PlayerHealth>();
        movePlayer = FindAnyObjectByType<MovePlayer>();
        UpdateQuantityDisplay();
    }


    public void AddToStack(int n = 1)
    {
        amount += n;
        UpdateQuantityDisplay();
    }

    public int RemoveFromStack(int n = 1)
    {
        int removed = Mathf.Min(n, amount);
        amount -= removed;
        UpdateQuantityDisplay();
        return removed;
    }

    public GameObject CloneItem(int newAmount)
    {
        GameObject clone = Instantiate(gameObject);
        Item cloneItem = clone.GetComponent<Item>();
        cloneItem.amount = newAmount;
        cloneItem.UpdateQuantityDisplay();
        return clone;
    }

    public void UpdateQuantityDisplay()
    {
        if (amountText != null)
        {
            amountText.text = amount > 1 ? amount.ToString() : "";
        }
    }

    public virtual void ShowPopUp()
    {
        Sprite ItemImage = GetComponent<Image>().sprite;
        if (ItemPopupController.Instance != null)
        {
            ItemPopupController.Instance.ShowItemPickup(Name, ItemImage);
        }
    }

    public virtual void UseItem(int id)
    {
        if (id == 1)
        {
            playerHealth.ChangeHealth(StatsPlayer.Instance.maxHealth);

            amount--;
            UpdateQuantityDisplay();

            if (amount <= 0)
            {
                Destroy(gameObject);
            }

            Debug.Log("Using item " + Name);

            QuestController.Instance.CheckInventoryForQuest();
        }
        else if (id == 2)
        {

            if (StatsPlayer.Instance.speed > 6) return;

            movePlayer.GainSpeed(10, 4);
            amount--;

            UpdateQuantityDisplay();

            if (amount <= 0)
            {
                Destroy(gameObject);
            }
        }

        else if (id == 3)
        {

            playerHealth.ChangeHealth(1);

            amount--;
            UpdateQuantityDisplay();

            if (amount <= 0)
            {
                Destroy(gameObject);
            }

            Debug.Log("Using item " + Name);

            QuestController.Instance.CheckInventoryForQuest();
        }

        else if (id == 13)
        {

            playerHealth.ChangeHealth((int)StatsPlayer.Instance.maxHealth / 2);

            amount--;
            UpdateQuantityDisplay();

            if (amount <= 0)
            {
                Destroy(gameObject);
            }

            Debug.Log("Using item " + Name);

            QuestController.Instance.CheckInventoryForQuest();
        }
    }
}
