using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class QuestUIController : MonoBehaviour
{
    public Transform questListContent;
    public GameObject questEntryPrefab;
    public GameObject objectiveTextPrefab;
    public GameObject rewardTextPrefab;
    private ItemDictionary itemDictionary;

    // public Quest testQuest;
    // public int testQuestAmount;
    // private List<QuestProgress> testQuests = new();

    void Start()
    {
        // for (int i = 0; i < testQuestAmount; i++)
        // {
        //     testQuests.Add(new QuestProgress(testQuest));
        // }
        itemDictionary = FindAnyObjectByType<ItemDictionary>();
        UpdateQuestUI();
    }

    public void UpdateQuestUI()
    {
        foreach (Transform child in questListContent)
        {
            Destroy(child.gameObject);
        }

        //foreach(var quest in testQuests)
        foreach (var quest in QuestController.Instance.activateQuests)
        {
            GameObject entry = Instantiate(questEntryPrefab, questListContent);
            TMP_Text questTitle = entry.transform.Find("QuestTitle").GetComponent<TMP_Text>();
            TMP_Text questText = entry.transform.Find("QuestText").GetComponent<TMP_Text>();
            Transform objectiveList = entry.transform.Find("List");
            Transform rewardList = entry.transform.Find("Rewards");

            questTitle.text = quest.quest.questTitle;
            questText.text = quest.quest.questText;

            foreach (var objective in quest.objectives)
            {
                // if (objective.type == ObjectiveType.Coletar)
                // {
                //     if (int.TryParse(objective.objectiveID, out int itemID))
                //     {
                //         GameObject itemPrefab = itemDictionary.GetItemPrefab(itemID);
                //         if (itemPrefab != null)
                //         {
                //             objective.target = itemPrefab.name;
                //         }
                //     }
                // }

                GameObject objectiveText = Instantiate(objectiveTextPrefab, objectiveList);
                TMP_Text objText = objectiveText.GetComponent<TMP_Text>();
                objText.text = $"{objective.type}\n\t{objective.target} ({objective.currentAmount} / {objective.requiredAmount})\n\tRegião Sugerida: {objective.region}";
            }

            string text = quest.quest.questRewards.Count > 1 ? "Recompensas" : "Recompensa";
            string rewardItemName = "";
            GameObject rewardTitle = Instantiate(rewardTextPrefab, rewardList);
            rewardTitle.GetComponent<TMP_Text>().text = text;

            foreach (var reward in quest.quest.questRewards)
            {
                if (reward.type == RewardType.Item)
                {

                    GameObject itemPrefab = itemDictionary.GetItemPrefab(reward.rewardID);
                    if (itemPrefab != null)
                    {
                        rewardItemName = itemPrefab.name;
                    }

                }

                GameObject rewardText = Instantiate(rewardTextPrefab, rewardList);
                TMP_Text rewText = rewardText.GetComponent<TMP_Text>();
                if (reward.type == RewardType.Item)
                {
                    rewText.text = $"\t{rewardItemName}: {reward.amount}";
                }
                else if (reward.type == RewardType.Experiência)
                {
                    rewText.text = $"\t{reward.type}: {reward.amount}";
                }
                else if (reward.type == RewardType.Ouro)
                {
                    rewText.text = $"\t{reward.type}: {reward.amount}";
                }
            }
        }
    }
}
