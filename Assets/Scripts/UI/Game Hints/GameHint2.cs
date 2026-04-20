using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class GameHint2 : MonoBehaviour
{
    private GameObject player;
    public Image gameHintBkgd;
    public TextMeshProUGUI gameHintText;


    private void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player");
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            gameHintText.enabled = true;
            gameHintBkgd.enabled = true;
            gameHintText.text = "Closing the Portal:\nApproach the Portal and press the F key.\nYou need 3 shards to close the Portal.\nMonsters will not spawn when near the Portal.";
        }
    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            gameHintText.enabled = false;
            gameHintBkgd.enabled = false;
        }
    }
}
