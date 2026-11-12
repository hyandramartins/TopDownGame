using UnityEngine;
using System;
using System.Collections.Generic;

[Serializable]
public class QuestProgressSaveData
{
    public string questID;
    public string questTitle;
    public string questText;

    public List<QuestObjective> questObjectives;
    public List<QuestObjective> progressObjectives;

    public List<QuestReward> questRewards;

    public QuestProgressSaveData(QuestProgress progress)
    {
        questID = progress.quest.questID;
        questTitle = progress.quest.questTitle;
        questText = progress.quest.questText;

        questObjectives = progress.quest.objectives;
        progressObjectives = progress.objectives;

        questRewards = progress.quest.questRewards;
    }

    public QuestProgress ToQuestProgress()
    {
        Quest quest = ScriptableObject.CreateInstance<Quest>();

        // Recupera os dados originais da missão
        quest.questID = questID;
        quest.questTitle = questTitle;
        quest.questText = questText;
        quest.objectives = questObjectives;
        quest.questRewards = questRewards;

        return new QuestProgress(quest, progressObjectives);
    }
}
