using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class SaveData
{
    public Vector3 positionPlayer;
    public string EdgesMap;
    public List<SaveDataInventory> saveDataInventory;
    public List<SaveDataInventory> saveDataHotbar;
    public List<SaveDataChest> saveDataChest;
    //public List<QuestProgress> questProgressData;
    public List<QuestProgressSaveData> questProgressData;
    public List<string> handinQuestIDs;
    public SaveDataplayer saveDataplayer;
    public List<string> npcQuestIDs;
}

[System.Serializable]

public class SaveDataChest
{
    public string chestID;
    public bool isOpened;
}

[System.Serializable]
public class SaveDataplayer
{
    public string id;

    public int damage;

    public int level;
    public int currentExp;
    public int expToLevel;

    public int maxHealth;
    public int currentHealth;

    public int coinAmount;

    public List<string> unlockedAreas;
}