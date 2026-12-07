using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class NPC : MonoBehaviour, InteractableInterface
{
    public NPCDialogue dialogueData;
    private DialogueController dialogueUI;
    private int dialogueIndex;
    private bool isTyping, isDialogueActive;
    public QuestType questType;
    private List<string> generatedQuestIDs = new List<string>();

    private enum QuestState { NotStarted, InProgress, Completed }
    private QuestState questState = QuestState.NotStarted;

    private bool isGeneratingQuest;
    private void Start()
    {
        dialogueUI = DialogueController.Instance;
    }
    public bool CanInteract()
    {
        return !isDialogueActive;
    }

    public void Interact()
    {
        if (isGeneratingQuest) return;
        //No dialogue data or game is paused and dialogue is active
        if (dialogueData == null || PauseController.IsGamePaused && !isDialogueActive)
        {
            return;
        }
        if (isDialogueActive)
        {
            NextLine();
        }
        else
        {
            StartDialogue();
        }
    }

    void StartDialogue()
    {
        SysncQuestState();

        if (questState == QuestState.NotStarted)
        {
            dialogueIndex = 0;
        }
        else if (questState == QuestState.InProgress)
        {
            dialogueIndex = dialogueData.questInProgressIndex;
        }
        else if (questState == QuestState.Completed)
        {
            dialogueIndex = dialogueData.questCompletedIndex;
        }

        isDialogueActive = true;
        //dialogueIndex = 0;

        dialogueUI.SetNPCInfo(dialogueData.npcName, dialogueData.npcFace);
        dialogueUI.ShowDialogueIU(true);

        PauseController.SetPause(true);

        DisplayCurrentLine();
    }

    private void SysncQuestState()
    {
        foreach (string questID in generatedQuestIDs)
        {
            if (QuestController.Instance.IsQuestCompleted(questID) &&
                !QuestController.Instance.IsQuestHandedIn(questID))
            {
                questState = QuestState.Completed;
                return;
            }
        }

        foreach (string questID in generatedQuestIDs)
        {
            if (QuestController.Instance.IsQuestActive(questID))
            {
                questState = QuestState.InProgress;
                return;
            }
        }

        questState = QuestState.NotStarted;
    }

    void NextLine()
    {
        if (isTyping)
        {
            StopAllCoroutines();
            dialogueUI.SetDialogueText(dialogueData.dialogueLines[dialogueIndex]);
            isTyping = false;
            return;
        }

        //Clear Choices
        dialogueUI.ClearChoices();
        //CheckCheck endDialogues
        if (dialogueData.endDialogueLines.Length > dialogueIndex && dialogueData.endDialogueLines[dialogueIndex])
        {
            EndDialogue();
            return;
        }
        //Check if choices 

        foreach (DialogueChoice dialogueChoice in dialogueData.choices)
        {
            if (dialogueChoice.dialogueIndex == dialogueIndex)
            {
                DisplayChoices(dialogueChoice);
                return;
            }
        }

        if (++dialogueIndex < dialogueData.dialogueLines.Length)
        {
            //If another line, type next line
            DisplayCurrentLine();
        }
        else
        {
            EndDialogue();
        }
    }

    IEnumerator TypeLine()
    {
        isTyping = true;
        dialogueUI.SetDialogueText("");

        foreach (char letter in dialogueData.dialogueLines[dialogueIndex])
        {
            dialogueUI.SetDialogueText(dialogueUI.dialogueText.text += letter);
            yield return new WaitForSeconds(dialogueData.typingSpeed);
        }

        isTyping = false;

        if (dialogueData.autoProgressLines.Length > dialogueIndex && dialogueData.autoProgressLines[dialogueIndex])
        {
            yield return new WaitForSeconds(dialogueData.autoProgressDelay);
            NextLine();
        }
    }

    void DisplayChoices(DialogueChoice choice)
    {
        for (int i = 0; i < choice.choices.Length; i++)
        {
            int nextIndex = choice.nextDialogueIndexes[i];
            bool givesQuest = choice.givesQuest[i];
            dialogueUI.CreateChoiceButton(choice.choices[i], () => ChooseOption(nextIndex, givesQuest));
        }
    }

    IEnumerator WaitAndEndDialogue(float waitTime)
    {
        yield return new WaitForSeconds(waitTime);
        EndDialogue();
    }

    void ChooseOption(int nextIndex, bool givesQuest)
    {
        if (givesQuest)
        {
            if (questType == QuestType.N8N)
            {
                if (QuestController.Instance.activateQuests.Count >= 3)
                {
                    Debug.Log("Jogador possui 3 quest");
                    dialogueUI.ClearChoices();
                    dialogueUI.SetDialogueText("Calma lá! Você precisa concluir algumas tarefas antes de pegar mais!");
                    StartCoroutine(WaitAndEndDialogue(2f));
                    return;
                }

                QuestN8N questN8N = FindAnyObjectByType<QuestN8N>();

                if (questN8N == null)
                {
                    Debug.LogError("QuestN8N não encontrado na cena!");
                    return;
                }

                Debug.Log("N8N fazendo mission");
                isGeneratingQuest = true;

                dialogueUI.ClearChoices();
                dialogueUI.SetDialogueText("Aguarde, Kortai! Estou verificando a agenda...");

                questN8N.GenerateQuest((generatedQuest) =>
                {
                    isGeneratingQuest = false;
                    if (generatedQuest == null)
                    {
                        Debug.LogError("Unity não recebeu a resposta do n8n");
                        return;
                    }

                    QuestController.Instance.AcceptQuest(generatedQuest);

                    generatedQuestIDs.Add(generatedQuest.questID);
                    QuestController.Instance.pendingQuest = null;

                    questState = QuestState.InProgress;

                    FindAnyObjectByType<SaveController>()?.SaveGame();

                    dialogueIndex = nextIndex;
                    dialogueUI.ClearChoices();
                    DisplayCurrentLine();

                    Debug.Log("Missão aceita: " + generatedQuest.questTitle);
                });

                return;
            }
            else if (questType == QuestType.Unity)
            {
                if (dialogueData.quest != null)
                {
                    QuestController.Instance.AcceptQuest(dialogueData.quest);
                    questState = QuestState.InProgress;
                }
            }
        }

        dialogueIndex = nextIndex;
        dialogueUI.ClearChoices();
        DisplayCurrentLine();
    }

    void DisplayCurrentLine()
    {
        StopAllCoroutines();
        StartCoroutine(TypeLine());
    }

    public void EndDialogue()
    {
        if (questState == QuestState.Completed)
        {
            foreach (string questID in generatedQuestIDs)
            {
                if (!QuestController.Instance.IsQuestCompleted(questID))
                    continue;

                if (QuestController.Instance.IsQuestHandedIn(questID))
                    continue;

                QuestProgress progress = QuestController.Instance.activateQuests
                    .Find(q => q.QuestID == questID);

                if (progress != null)
                {
                    RewardController.Instance.GiveQuestReward(progress.quest);
                    QuestController.Instance.HandInQuest(questID);
                    SysncQuestState();
                    break;
                }
            }
        }

        StopAllCoroutines();
        isDialogueActive = false;
        dialogueUI.SetDialogueText("");
        dialogueUI.ShowDialogueIU(false);
        PauseController.SetPause(false);
    }

    public List<string> GeneratedQuestIDs => generatedQuestIDs;

    public void LoadGeneratedQuestIDs(List<string> questIDs)
    {
        generatedQuestIDs = questIDs ?? new List<string>();
        SysncQuestState();
    }

    public void ResetGeneratedQuestIDs()
    {
        generatedQuestIDs.Clear();
    }
}

public enum QuestType { N8N, Unity }