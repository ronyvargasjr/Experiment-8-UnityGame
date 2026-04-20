using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class CanvasManager : MonoBehaviour
{
    [Header ("Pause Canvas")]
    [SerializeField] private GameObject pauseUI;
    [SerializeField] private bool gameIsPaused;

    [Header("Inventory Canvas")]
    [SerializeField] private GameObject inventoryUI;
    [SerializeField] private bool inventoryIsOpen;

    [SerializeField] private PlayerInput playerInput;
    private InputAction pauseAction;
    private InputAction openInventoryAction;

    [Header("Dead Canvas")]
    [SerializeField] private GameObject deadUI;
    [SerializeField] private bool playerIsDead;


    private void Awake()
    {
        pauseAction = playerInput.actions.FindAction("Pause");
        openInventoryAction = playerInput.actions.FindAction("OpenInventory");
    }

    public void Start()
    {
        gameIsPaused = false;
        pauseUI.SetActive(false);
        inventoryIsOpen = false;
        inventoryUI.SetActive(false);
    }


    public void Pause(InputAction.CallbackContext ctx)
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

    private void PauseGame()
    {
        Time.timeScale = 0f;
        gameIsPaused = true;
        pauseUI.SetActive(true);
    }

    private void ResumeGame()
    {
        Time.timeScale = 1f;
        gameIsPaused = false;
        pauseUI.SetActive(false);
    }

    public void Inventory(InputAction.CallbackContext ctx)
    {
        if (!inventoryIsOpen)
        {
            if (ctx.performed)
            {
                OpenInventory();
                
            }
        }
        else if (inventoryIsOpen)
        {
            if (ctx.performed)
            {
                CloseInventory();
                
            }
        }
    }

    private void OpenInventory()
    {
        inventoryIsOpen = true;
        inventoryUI.SetActive(true);
        playerInput.SwitchCurrentActionMap("UI");
    }

    private void CloseInventory()
    {
        inventoryIsOpen = false;
        inventoryUI.SetActive(false);
        playerInput.SwitchCurrentActionMap("General");
    }



    private void Update()
    {
        /*
        if (inventoryIsOpen)
        {
            Cursor.visible = true;
        }
        else
        {
            Cursor.visible = false;
        }
        */
        //Debug.Log(playerInput.currentActionMap.name);

        //foreach (var map in playerInput.actions.actionMaps)
        //{
        //    Debug.Log($"{map.name} is {(map.enabled ? "ENABLED" : "DISABLED")}");
        //}
    }
}
