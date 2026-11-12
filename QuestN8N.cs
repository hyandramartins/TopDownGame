using System.Collections;
using System.Collections.Generic;
using System.Text;
using UnityEngine;
using UnityEngine.Networking;
using System;

public class QuestN8N : MonoBehaviour
{
    [System.Serializable]
    public class PlayerProgress
    {
        public string id_jogador;
        public int nivel;
        public List<string> areas_desbloqueadas;
    }

    public void GenerateQuest(Action<Quest> onQuestGenerated)
    {
        StartCoroutine(SendRequest(onQuestGenerated));
    }

    private string url = "https://n8n.incluc0de.com.br/webhook/UnityQuest";

    public IEnumerator SendRequest(Action<Quest> onQuestGenerated)
    {
        string json = CreatePlayerProgressJSON();

        byte[] bodyRaw = Encoding.UTF8.GetBytes(json);

        using (UnityWebRequest request = new UnityWebRequest(url, "POST"))
        {
            request.uploadHandler = new UploadHandlerRaw(bodyRaw);
            request.downloadHandler = new DownloadHandlerBuffer();

            request.SetRequestHeader("Content-Type", "application/json");

            yield return request.SendWebRequest();

            if (request.result == UnityWebRequest.Result.Success)
            {
                Debug.Log("Enviado com sucesso!");

                string response = request.downloadHandler.text;

                Debug.Log(response);

                QuestResponse.QuestData quest = JsonUtility.FromJson<QuestResponse.QuestData>(response);

                QuestController.Instance.AddGeneratedQuest(quest);
                onQuestGenerated?.Invoke(QuestController.Instance.pendingQuest);
            }
            else
            {   
                onQuestGenerated?.Invoke(null);
                Debug.LogError(request.error);
            }
        }
    }

    // private string CreatePlayerProgressJSON()
    // {
    //     PlayerProgress player = new PlayerProgress();
    //     // Teste
    //     player.id_jogador = "123";
    //     player.nivel = 2;
    //     player.areas_desbloqueadas = new List<string>()
    //     {
    //         "Vila de Elden",
    //         "Floresta Sombria",
    //         "Cavernas de Pedra"
    //     };

    //     // player.id_jogador = StatsPlayer.Instance.id;
    //     // player.nivel = StatsPlayer.Instance.level;
    //     // player.areas_desbloqueadas = StatsPlayer.Instance.unlockedAreas;

    //     return JsonUtility.ToJson(player);
    // }
    private string CreatePlayerProgressJSON()
    {
        PlayerProgress player = new PlayerProgress();

        player.id_jogador = StatsPlayer.Instance.id;
        player.nivel = StatsPlayer.Instance.level;
        player.areas_desbloqueadas = StatsPlayer.Instance.unlockedAreas;
        // player.areas_desbloqueadas = new List<string>()
        // {
        //      "Vila de Elden",
        //      "Floresta Sombria",
        //      "Montanhas Rochosas",
        //      "Caverna Sombria",
        //      "Ruínas Antigas"
        // };

        return JsonUtility.ToJson(player);
    }
}