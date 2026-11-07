using System.Collections;
using Cinemachine;
using UnityEditor.Experimental.GraphView;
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
    private void Awake()
    {
        cinemachineConfiner = FindAnyObjectByType<CinemachineConfiner>();
        saveController = FindAnyObjectByType<SaveController>();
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

        saveController.UnlockArea(mapEdges.gameObject.name);

        UpdatePlayerDirection(player);

        await ScreenFader.Instance.FadeIn();

        PauseController.SetPause(false);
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
