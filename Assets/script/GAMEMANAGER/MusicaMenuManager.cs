using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class MusicaMenuManager : MonoBehaviour
{
    [Header("Musica")]
    public AudioSource musica;

    [Header("Comecar após x tempo")]
    public float startTime;

    private bool hasRestarted = false;

    [Header("Controladora de Volume")]
    public Slider volumeMusica;

    // Start is called before the first frame update
    void Start()
    {
        musica = GetComponent<AudioSource>();
        musica.time = startTime;
        musica.Play();

        volumeMusica.value = 0.5f;

        if (volumeMusica != null)
        {
            volumeMusica.onValueChanged.AddListener(SetVolume);

            SetVolume(volumeMusica.value);
        }

    }

    // Update is called once per frame
    void Update()
    {
        if (!musica.isPlaying && !hasRestarted)
        {

            musica.time = 0;
            musica.loop = true;
            musica.Play();

            hasRestarted = true;

        }
    }


    public void SetVolume(float valor)
    {
        musica.volume = valor;
    }
}
