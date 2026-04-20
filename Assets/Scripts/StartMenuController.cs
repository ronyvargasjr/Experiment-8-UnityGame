using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class StartMenuController : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        
    }

    public void OnStartClick()
    {
        SceneManager.LoadScene("Scene 2");
        Cursor.visible = false;
    }

    /*
    public void OnExitClick()
    {
        if (UnityEditor.EditorApplication.isPlaying == true)
        {
            Application.Quit();
        }
    }
    */

    // Update is called once per frame
    void Update()
    {
        
    }
}
