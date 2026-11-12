using System.Collections;
using Cinemachine;
using UnityEngine;

public class MapTransation : MonoBehaviour
{
    [SerializeField] private PolygonCollider2D mapEdges;
    [SerializeField] private Direction direction;
    [SerializeField] private Transform teleportTargetPosition;
    [SerializeField] private float movePlayer;
    
    private enum Direction { Up, Down, Left, Right, Teleport };
    private CinemachineConfiner cinemachineConfiner;
    private SaveController saveController;
    private RegionEnemies regionEnemies;

    private void Awake()
    {
        cinemachineConfiner = FindAnyObjectByType<CinemachineConfiner>();
        saveController = FindAnyObjectByType<SaveController>();
        regionEnemies = FindAnyObjectByType<RegionEnemies>();
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            FadeTransition(collision.gameObject);
        }
    }

    async void FadeTransition(GameObject player)
    {
        PauseController.SetPause(true);

        await ScreenFader.Instance.FadeOut();

        cinemachineConfiner.m_BoundingShape2D = mapEdges;
        string areaName = mapEdges.gameObject.name;

        if (areaName == "A1_Loja1") areaName = "Vila de Elden";
        else if (areaName == "Caverna") areaName = "Caverna Sombria";
        else if (areaName == "Ruínas") areaName = "Ruínas Antigas";

        RegionEnemies currentRegionEnemies = mapEdges.GetComponent<RegionEnemies>();
        RegionItems currentRegionItems = mapEdges.GetComponent<RegionItems>();

        if (currentRegionEnemies != null)
        {
            currentRegionEnemies.ResetEnemies();
        }

        if (currentRegionItems != null)
        {
            currentRegionItems.ResetItems();
        }

        if (!StatsPlayer.Instance.unlockedAreas.Contains(areaName))
        {
            saveController.UnlockArea(areaName);
        }

        UpdatePlayerDirection(player);

        await ScreenFader.Instance.FadeIn();

        PauseController.SetPause(false);
    }

    public void ResetMap(PolygonCollider2D  initialMap)
    {
        cinemachineConfiner.m_BoundingShape2D = initialMap;
    }

    private void UpdatePlayerDirection(GameObject player)
    {
        Vector2 newPosition = player.transform.position;

        if (direction == Direction.Teleport)
        {
            player.transform.position = teleportTargetPosition.position;
            return;
        }

        switch (direction)
        {
            case Direction.Up:
                newPosition.y += movePlayer;
                break;
            case Direction.Down:
                newPosition.y -= movePlayer;
                break;
            case Direction.Right:
                newPosition.x += movePlayer;
                break;
            case Direction.Left:
                newPosition.x -= movePlayer;
                break;
        }

        player.transform.position = newPosition;
    }
}
