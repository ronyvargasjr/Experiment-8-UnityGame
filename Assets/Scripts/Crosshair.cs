using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Crosshair : MonoBehaviour
{
    private RectTransform crosshairTransform;
    private float distanceLimit;
    

                                        //ADD SIZE CHANGE FEATURE LATER\\

    // Start is called before the first frame update
    void Start()
    {
        Cursor.visible = false;
        crosshairTransform = GetComponent<RectTransform>();
    }

                                               //SIZE CHANGE CODE TO BE MODIFIEd\\
    private void sizeChange()
    {
        crosshairTransform.localScale = new Vector3(0.75f, 0.75f, 1f);
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKey(KeyCode.Escape))
        {
            Cursor.visible = true;
        }
        else if (Input.GetKey(KeyCode.Mouse0))
        {
            Cursor.visible = false;
        }

        this.transform.position = Input.mousePosition;
        sizeChange();
    }
}
