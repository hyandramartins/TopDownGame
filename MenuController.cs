using UnityEngine;
using UnityEngine.InputSystem;
public class MenuController : MonoBehaviour
{
    public GameObject menu;
    public GameObject exit;
    void Start()
    {
        menu.SetActive(false);
        exit.SetActive(false);
    }

    void Update()
    {
        if (Keyboard.current.tabKey.wasPressedThisFrame)
        {
            if (!menu.activeSelf && PauseController.IsGamePaused)
            {
                return;
            }
            menu.SetActive(!menu.activeSelf);
            PauseController.SetPause(menu.activeSelf);
        }

        if (Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            if (!exit.activeSelf && PauseController.IsGamePaused)
            {
                return;
            }
            exit.SetActive(!exit.activeSelf);
            Debug.Log("Pressed ESC");
            PauseController.SetPause(exit.activeSelf);
        }
    }

    public void CloseMenu()
    {
        menu.SetActive(false);
        PauseController.SetPause(false);
    }

    public void ExitGame()
    {
        Application.Quit();
        Debug.Log("Exit the game");
    }

    public void Continue()
    {
        exit.SetActive(false);
        PauseController.SetPause(false);
    }

    public void NewGame()
    {
        SaveController saveController = FindAnyObjectByType<SaveController>();
        saveController.NewGame();
        exit.SetActive(false);
        PauseController.SetPause(false);
    }
}
