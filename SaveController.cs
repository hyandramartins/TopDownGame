using UnityEngine;
using System.IO;
using Cinemachine;
using System.Collections.Generic;
using System.Linq;
using System;
using System.Collections;

public class SaveController : MonoBehaviour
{
    private string saveFilePath;

    private InventoryController inventory;
    private HotbarController hotbar;
    private Chest[] chests;

    void Start()
    {
        saveFilePath = Path.Combine(Application.persistentDataPath, "saveData.json");
        Debug.Log(saveFilePath);
        InitializeComponents();
        LoadGame();
    }

    private void InitializeComponents()
    {
        inventory = FindAnyObjectByType<InventoryController>();
        hotbar = FindAnyObjectByType<HotbarController>();
        chests = FindObjectsByType<Chest>(FindObjectsSortMode.None);
    }

    public void SaveGame()
    {
        SaveData saveData = new SaveData();

        saveData.positionPlayer = GameObject.FindWithTag("Player").transform.position;
        saveData.EdgesMap = FindAnyObjectByType<CinemachineConfiner>().m_BoundingShape2D.gameObject.name;
        saveData.saveDataInventory = inventory.GetInventoryItems();
        saveData.saveDataHotbar = hotbar.GetHotbarItems();
        saveData.saveDataChest = GetChestsState();
        saveData.questProgressData = QuestController.Instance.activateQuests;
        saveData.handinQuestIDs = QuestController.Instance.handinQuestIDs;
        saveData.saveDataplayer = StatsPlayer.Instance.GetStatsPlayer();

        File.WriteAllText(saveFilePath, JsonUtility.ToJson(saveData));
    }

    private List<SaveDataChest> GetChestsState()
    {
        List<SaveDataChest> chestStates = new List<SaveDataChest>();

        foreach (Chest chest in chests)
        {
            SaveDataChest saveDataChest = new SaveDataChest
            {
                chestID = chest.ChestID,
                isOpened = chest.IsOpened
            };
            chestStates.Add(saveDataChest);
        }
        return chestStates;
    }
    public void LoadGame()
    {   //File.Delete(saveFilePath);
        if (File.Exists(saveFilePath))
        {
            SaveData saveData = JsonUtility.FromJson<SaveData>(File.ReadAllText(saveFilePath));
            GameObject.FindWithTag("Player").transform.position = saveData.positionPlayer;
            FindAnyObjectByType<CinemachineConfiner>().m_BoundingShape2D = GameObject.Find(saveData.EdgesMap).GetComponent<PolygonCollider2D>();

            inventory.SetInventoryItems(saveData.saveDataInventory);

            hotbar.SetHotbarItems(saveData.saveDataHotbar);
            LoadChestStates(saveData.saveDataChest);

            QuestController.Instance.LoadQuestProgress(saveData.questProgressData);
            QuestController.Instance.handinQuestIDs = saveData.handinQuestIDs;

            StatsPlayer.Instance.SetStatsPlayer(saveData.saveDataplayer);
            
        }
        else
        {
            SaveGame();
            inventory.SetInventoryItems(new List<SaveDataInventory>());
            hotbar.SetHotbarItems(new List<SaveDataInventory>());
        }
    }

    public void UnlockArea(string nameArea)
    {
        if(!StatsPlayer.Instance.unlockedAreas.Contains(nameArea))
        {
            StatsPlayer.Instance.unlockedAreas.Add(nameArea);
            StartCoroutine(TimeForSave(3));
        }
    }


    private IEnumerator TimeForSave(int time)
    {
        yield return new WaitForSeconds(time);
        SaveGame();
    }
    private void LoadChestStates(List<SaveDataChest> chestStates)
    {
        foreach (Chest chest in chests)
        {
            SaveDataChest saveDataChest = chestStates.FirstOrDefault(c => c.chestID == chest.ChestID);

            if (saveDataChest != null)
            {
                chest.SetOpened(saveDataChest.isOpened);
            }
        }
    }
}
