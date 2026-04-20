using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    private int totalSpawns = 0;

    [SerializeField] private GameObject gameOver;
    [SerializeField] private GameObject restart;

    private void Start()
    {

        gameOver.SetActive(false);
        restart.SetActive(false);
    }

    public void RegisterSpawn()
    {
        totalSpawns++;
    }

    public void UnregisterSpawn()
    {
        totalSpawns--;

        if (totalSpawns <= 0)
        {
            GameOver();
        }
    }

    public void GameOver()
    {
        gameOver.SetActive(true);
        restart.SetActive(true);
        Debug.Log("GAME OVER!!!");
        Time.timeScale = 0f;
        Cursor.visible = true;
    }

    public void Restart()
    {
        SceneManager.LoadScene("Start");
        Debug.Log("Restart");
        Time.timeScale = 1f;
        Cursor.visible = true;
    }

    // Update is called once per frame
    void Update()
    {
        //Debug.Log($"Total Spawn: {totalSpawns}");
    }
}
