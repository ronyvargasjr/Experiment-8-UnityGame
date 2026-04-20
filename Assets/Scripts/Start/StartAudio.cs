using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StartAudio : MonoBehaviour
{
    [SerializeField] private AudioSource exp8SFX;
    // Start is called before the first frame update

    private void TitleExp8SFX()
    {
        exp8SFX.Play();
    }

    private void Update()
    {
        //TitleExp8SFX();
    }
}
