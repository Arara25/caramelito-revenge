using FMODUnity;
using FMOD.Studio;
using UnityEngine;

public class MusicManager : MonoBehaviour
{
    [EventRef]
    public string musicEventPath; // Ex: "event:/Musica/TemaPrincipal"

    private EventInstance musicInstance;

    void Start()
    {
        musicInstance = RuntimeManager.CreateInstance(musicEventPath);

    }
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.M)) PlayMusic();
    }
    public void PlayMusic()
    {
        musicInstance.start();
    }

    public void StopMusic()
    {
        musicInstance.stop(FMOD.Studio.STOP_MODE.ALLOWFADEOUT); // ou .IMMEDIATE
    }

    public void PauseMusic(bool pause)
    {
        musicInstance.setPaused(pause);
    }

    public void SetParameter(string paramName, float value)
    {
        musicInstance.setParameterByName(paramName, value);
    }

    void OnDestroy()
    {
        musicInstance.release(); // Liberar recursos quando não precisar mais
    }
}
