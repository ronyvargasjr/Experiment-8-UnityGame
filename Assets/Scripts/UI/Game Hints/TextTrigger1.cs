using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class TextTrigger1 : MonoBehaviour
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
            gameHintText.text = "Shoot monsters.\nCollect 3 shards!";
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
