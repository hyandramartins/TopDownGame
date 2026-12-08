using UnityEngine.UI;
using UnityEngine;
using TMPro;
using System.Collections.Generic;
using System;
[CreateAssetMenu(fileName = "Quests/NewQuest", menuName = "Quest")]
public class Quest : ScriptableObject
{
    public string questID;
    public string questTitle;
    public string questText;
    public List<QuestObjective> objectives;
    public List<QuestReward> questRewards;

    private void OnValidate()
    {
        if (string.IsNullOrEmpty(questID))
        {
            questID = Guid.NewGuid().ToString();
        }
    }
}

[System.Serializable]
public class QuestObjective
{
    public string objectiveID;
    public string target;
    public ObjectiveType type;
    public int requiredAmount;
    public int currentAmount;
    public string region;

    public bool IsCompleted => currentAmount >= requiredAmount;
}

public enum ObjectiveType { Coletar, Eliminar }

[System.Serializable]

public class QuestProgress
{
    public Quest quest;
    public List<QuestObjective> objectives;

    public QuestProgress(Quest quest)
    {
        this.quest = quest;
        objectives = new List<QuestObjective>();

        //Drop copy avoid modifying original

        foreach (var obj in quest.objectives)
        {
            objectives.Add(new QuestObjective
            {
                objectiveID = obj.objectiveID,
                target = obj.target,
                type = obj.type,
                requiredAmount = obj.requiredAmount,
                currentAmount = 0,
                region = obj.region
            });
        }
    }

    public QuestProgress(Quest quest, List<QuestObjective> savedObjectives)
    {
        this.quest = quest;
        objectives = new List<QuestObjective>();

        foreach (var obj in savedObjectives)
        {
            objectives.Add(new QuestObjective
            {
                objectiveID = obj.objectiveID,
                target = obj.target,
                type = obj.type,
                requiredAmount = obj.requiredAmount,
                currentAmount = obj.currentAmount,
                region = obj.region
            });
        }
    }

    public bool IsCompleted => objectives.TrueForAll(o => o.IsCompleted);

    public string QuestID => quest.questID;
}



[System.Serializable]
public class QuestReward
{
    public RewardType type;
    public int rewardID;
    public int amount = 1;
}

public enum RewardType { Item, Ouro, Experiência }