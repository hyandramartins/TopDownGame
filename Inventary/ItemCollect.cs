using UnityEngine;

public class ItemCollect : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Item"))
        {
            Item item = collision.GetComponent<Item>();

            if (item != null)
            {
                bool isCoin = InventoryController.Instance.IsCoin(item.ID);

                if (isCoin)
                {
                    StatsPlayer.Instance.coinAmount++;
                    CoinManager.Instance.UpdateUI();

                    collision.gameObject.SetActive(false);
                    return;
                }
                
                bool addItem = InventoryController.Instance.AddItem(collision.gameObject);

                if (addItem)
                {
                    item.ShowPopUp();
                    collision.gameObject.SetActive(false);
                }
            }
        }
    }
}
