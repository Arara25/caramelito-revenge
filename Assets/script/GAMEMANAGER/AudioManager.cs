using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using FMODUnity;
using FMOD.Studio;

public class AudioManager : MonoBehaviour
{
    public AudioSource audio_sfx;
    public AudioSource audio_music;
    public AudioSource audio_ambience;

    public AudioClip[] musics;
    public AudioClip feiraAmbience;
   


    [Header("Steps SFX")]
    [SerializeField] public EventReference stepSFX;
    
    private static AudioManager _instance;
    public static AudioManager Instance


    {

        get
        {
            if (_instance == null)
            {
                _instance = FindObjectOfType<AudioManager>();
                if (_instance == null)
                {
                    GameObject AM = Instantiate(Resources.Load<GameObject>("Game Control/AudioManager"));
                    _instance = AM.GetComponent<AudioManager>();
                }

            }

            return _instance;
        }
    }
    
    void Start()
    {
        
    }

    
    void Update()
    {
        
    }

    public void PlaySFX(AudioClip audio,float volumeScale)
    {
        
        audio_sfx.PlayOneShot(audio, volumeScale);
    }

    public void PlayOneShot(EventReference Sound, Vector3 WorldPos)
    {
        RuntimeManager.PlayOneShot(Sound, WorldPos);
    }

    public EventInstance CreateEventInstance(EventReference eventReference)
    {
        EventInstance eventInstance = RuntimeManager.CreateInstance(eventReference);
        return eventInstance;
    }

    public void playAmbienceSound(AudioClip ambienceSound, float volumeScale)
    {
        audio_ambience.clip = ambienceSound;
        audio_ambience.volume = volumeScale;
        audio_ambience.Play();
    }

    public void playMusic(AudioClip music, float volumeScale)
    {
        audio_music.clip = music;
        audio_music.volume = volumeScale;
        audio_music.Play();
    }
}
