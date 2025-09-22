using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FeiraAudio : MonoBehaviour
{
    
    void Start()
    {
        AudioManager.Instance.playAmbienceSound(AudioManager.Instance.feiraAmbience, .1f);
        AudioManager.Instance.playMusic(AudioManager.Instance.musics[0], .15f);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
