using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpawnStatic : MonoBehaviour
{
    public bool spawnVisible;
    public Animator spawnStaticAnim;

    private void Start()
    {
        spawnStaticAnim = GetComponent<Animator>();
    }

    public void AnimationLogic()
    {
        spawnStaticAnim.Play("SpawnStatic_Idle");

        
    }
    private void Update()
    {
        if (GetComponent<Renderer>().isVisible)
        {
            spawnVisible = true;
        }
        else if (!GetComponent<Renderer>().isVisible)
        {
            spawnVisible = false;
        }
    }
}
