using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameAudio : MonoBehaviour
{
    [SerializeField] private AudioSource exp8SFX;
    [SerializeField] private AudioSource pistolSFX;


    private void Start()
    {
        Invoke(nameof(Exp8SFX), 0.5f);
    }
    public void PistolSFX()
    {
        pistolSFX.Play();
    }

    public void Exp8SFX()
    {
        StartCoroutine(Theme1());
    }

    IEnumerator Theme1()
    {
        exp8SFX.Play();
        yield return null;
    }
}
