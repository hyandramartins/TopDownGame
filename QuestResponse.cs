using UnityEngine;
using System.Collections.Generic;
public class QuestResponse
{
    [System.Serializable]
    public class QuestData
    {
        public string id_jogador;
        public string titulo;
        public string texto;
        public List<ObjetivoItem> objetivos;
        public List<RecompensaItem> recompensas;
    }

    [System.Serializable]
    public class ObjetivoItem
    {
        public string tipo_objetivo;
        public string id_objetivo;
        public string alvo;
        public int quantidade_necessaria;
        public string regiao;
    }

    [System.Serializable]
    public class RecompensaItem
    {
        public string tipo_recompensa;
        public int id_recompensa;
        public int quantidade;
    }
}
