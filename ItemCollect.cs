using UnityEditor.Experimental.GraphView;
using UnityEngine;

public class ItemCollect : MonoBehaviour
{
    private InventoryController inventory;
    void Start()
    {
        inventory = FindAnyObjectByType<InventoryController>();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Item"))
        {
            Item item = collision.GetComponent<Item>();

            bool isCoin = InventoryController.Instance.IsCoin(item.ID);

            if (isCoin)
            {
                StatsPlayer.Instance.coinAmount++;
                CoinManager.Instance.UpdateUI();
                Destroy(collision.gameObject);
            }

            else if (item != null)
            {
                bool addItem = inventory.AddItem(collision.gameObject);

                if (addItem)
                {
                    item.ShowPopUp();
                    Destroy(collision.gameObject);
                }
            }
        }
    }
}
