using System.Collections.Generic;
using UnityEngine;
using System;
using System.Linq;

public class QuestController : MonoBehaviour
{
    public static QuestController Instance { get; private set; }
    public List<QuestProgress> activateQuests = new();
    private QuestUIController questUI;
    public Quest pendingQuest;

    public List<string> handinQuestIDs = new();
    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);

        questUI = FindAnyObjectByType<QuestUIController>();
        InventoryController.Instance.OnInventoryChanged += CheckInventoryForQuest;
    }

    public void AcceptQuest(Quest quest)
    {
        if (IsQuestActive(quest.questID)) return;
        activateQuests.Add(new QuestProgress(quest));

        CheckInventoryForQuest();
    }

    public bool IsQuestActive(string questID) => activateQuests.Exists(q => q.QuestID == questID);

    public void CheckInventoryForQuest()
    {
        Dictionary<int, int> itemCounts = InventoryController.Instance.GetItemCounts();
        foreach (QuestProgress quest in activateQuests)
        {
            foreach (QuestObjective questObjective in quest.objectives)
            {
                if (questObjective.type != ObjectiveType.Coletar) continue;
                if (!int.TryParse(questObjective.objectiveID, out int itemID)) continue;

                int newAmount = itemCounts.TryGetValue(itemID, out int count) ? Mathf.Min(count, questObjective.requiredAmount) : 0;

                if (questObjective.currentAmount != newAmount)
                {
                    questObjective.currentAmount = newAmount;
                }
            }
        }
        questUI.UpdateQuestUI();
    }

    public void RegisterEnemyDefeated(string enemyID)
    {
        foreach (QuestProgress quest in activateQuests)
        {
            foreach (QuestObjective objective in quest.objectives)
            {
                if (objective.type != ObjectiveType.Eliminar) continue;

                if (objective.objectiveID.Trim() != enemyID.Trim()) continue;

                if (objective.IsCompleted) continue;

                objective.currentAmount++;
            }
        }

        questUI.UpdateQuestUI();
    }

    // public void RegisterEnemyDefeated(string enemyID)
    // {
    //     foreach (QuestProgress quest in activateQuests)
    //     {
    //         foreach (QuestObjective objective in quest.objectives)
    //         {
    //             Debug.Log("Tipo: " + objective.type);
    //             Debug.Log("ID: " + objective.objectiveID);
    //             Debug.Log("Inimigo: " + enemyID);
    //             Debug.Log("Concluído: " + objective.IsCompleted);

    //             if (objective.type != ObjectiveType.Eliminar) continue;
    //             if (objective.objectiveID != enemyID) continue;
    //             if (objective.IsCompleted) continue;

    //             objective.currentAmount++;

    //             Debug.Log("Progresso: " +
    //                 objective.currentAmount + "/" +
    //                 objective.requiredAmount);
    //         }
    //     }

    //     questUI.UpdateQuestUI();
    // }

    public bool IsQuestCompleted(string questID)
    {
        QuestProgress quest = activateQuests.Find(q => q.QuestID == questID);
        return quest != null && quest.objectives.TrueForAll(o => o.IsCompleted);
    }

    public void HandInQuest(string questID)
    {
        //Try remove required items
        if (!RemoveRequiredItemsFromInventory(questID))
        {
            return;
        }
        //Remove quest from page quest
        QuestProgress quest = activateQuests.Find(q => q.QuestID == questID);
        if (quest != null)
        {
            handinQuestIDs.Add(questID);
            activateQuests.Remove(quest);
            questUI.UpdateQuestUI();
        }
    }

    public bool IsQuestHandedIn(string questID)
    {
        return handinQuestIDs.Contains(questID);
    }

    public bool RemoveRequiredItemsFromInventory(string questID)
    {
        QuestProgress quest = activateQuests.Find(q => q.QuestID == questID);
        if (quest == null) return false;

        Dictionary<int, int> requiredItems = new();

        foreach (QuestObjective objective in quest.objectives)
        {
            if (objective.type == ObjectiveType.Coletar && int.TryParse(objective.objectiveID, out int itemID))
            {
                requiredItems[itemID] = objective.requiredAmount;
            }
        }
        //Verify we have items
        Dictionary<int, int> itemCounts = InventoryController.Instance.GetItemCounts();
        foreach (var item in requiredItems)
        {
            if (itemCounts.GetValueOrDefault(item.Key) < item.Value)
            {
                //Not enough items to complete quest
                return false;
            }
        }
        //Remove required items from inventory
        foreach (var itemRequired in requiredItems)
        {
            //RemoveItemsFromInventory
            InventoryController.Instance.RemoveItemFromInventory(itemRequired.Key, itemRequired.Value);
        }
        return true;
    }
    public void LoadQuestProgress(List<QuestProgress> savedQuests)
    {
        activateQuests = savedQuests ?? new();

        CheckInventoryForQuest();
        questUI.UpdateQuestUI();
    }

    public void AddGeneratedQuest(QuestResponse.QuestData data)
    {
        Quest newQuest = ScriptableObject.CreateInstance<Quest>();

        newQuest.questID = Guid.NewGuid().ToString();
        newQuest.questTitle = data.titulo;
        newQuest.questText = data.texto;

        newQuest.objectives = new List<QuestObjective>();
        newQuest.questRewards = new List<QuestReward>();

        foreach (var obj in data.objetivos)
        {
            ObjectiveType type;

            if (obj.tipo_objetivo == "Coletar")
                type = ObjectiveType.Coletar;
            else if (obj.tipo_objetivo == "Combater")
            {
                type = ObjectiveType.Eliminar;
                obj.id_objetivo = obj.alvo;
            }

            else
                continue;

            newQuest.objectives.Add(new QuestObjective
            {
                objectiveID = obj.id_objetivo,
                target = obj.alvo,
                type = type,
                requiredAmount = obj.quantidade_necessaria,
                currentAmount = 0,
                region = obj.regiao
            });
        }

        foreach (var reward in data.recompensas)
        {
            if (!Enum.TryParse(reward.tipo_recompensa, out RewardType type))
                continue;

            newQuest.questRewards.Add(new QuestReward
            {
                type = type,
                rewardID = reward.id_recompensa,
                amount = reward.quantidade
            });
        }

        pendingQuest = newQuest;

        Debug.Log("Missão aguardando aceitação: " + newQuest.questTitle);
    }

    public void ResetQuest()
    {
        activateQuests.Clear();
        handinQuestIDs.Clear();
        pendingQuest = null;
    }
}
