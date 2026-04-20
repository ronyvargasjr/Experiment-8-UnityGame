using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class PauseMenu2 : MonoBehaviour
{
    [SerializeField] private GameObject playerCanvas;
    [SerializeField] private bool gameIsPaused;

    private void Start()
    {
        playerCanvas = GameObject.Find("Player Canvas");
        gameIsPaused = false;
    }

    public void Paused(InputAction.CallbackContext ctx)
    {
        if (!gameIsPaused)
        {
            if (ctx.performed)
            {
                PauseGame();
            }
        }
        else if (gameIsPaused)
        {
            if (ctx.performed)
            {
                ResumeGame();
            }
        }
    }

    public void PauseGame()
    {
        Time.timeScale = 0f;
    }

    public void ResumeGame()
    {
        Time.timeScale = 1f;
    }

    private void Update()
    {

    }
}
