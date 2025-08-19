using FMOD.Studio;
using FMODUnity;
using System.Collections;
using UnityEngine;

public class movimentacaoPlayer : MonoBehaviour
{
    Rigidbody2D rb;
    public float velocidade;
    public float gastoEst;
    public float multiplicadorSpeed;
    estamina est;

    //audio dos passos
    public string musicEventPath; // Ex: "event:/Musica/TemaPrincipal"
    private EventInstance musicInstance;

    void Start()
    {
        musicInstance = RuntimeManager.CreateInstance(musicEventPath);
        
        rb = GetComponent<Rigidbody2D>();
        est = GetComponent<estamina>();
    }

    void FixedUpdate()
    {
        PLAYBACK_STATE state;
        musicInstance.getPlaybackState(out state);
        float hori = Input.GetAxis("Horizontal");
        float vert = Input.GetAxis("Vertical");

        Vector2 direcaoFrente = transform.up;
        Vector2 direcaoDireita = transform.right;

        Vector2 direcaoMovimento = (direcaoFrente * vert + direcaoDireita * hori).normalized;

        if (direcaoMovimento != Vector2.zero)
        {
            rb.MovePosition(rb.position + direcaoMovimento * velocidade * 1f * Time.fixedDeltaTime);
            if(state != PLAYBACK_STATE.PLAYING) PlayMusic();
        }
        else
        {
            StopMusic();
        }

        if (Input.GetKeyDown(KeyCode.LeftControl) && gastoEst <= estamina.estaminaValor)
        {
            velocidade *= multiplicadorSpeed;
            est.mudancaEstamina(gastoEst);
            StartCoroutine(cooldownSprint());
        }
    }

    IEnumerator cooldownSprint()
    {
        yield return new WaitForSeconds(5);
        velocidade /= multiplicadorSpeed;
    }

    public void PlayMusic()
    {
        musicInstance.start();
    }

    public void StopMusic()
    {
        musicInstance.stop(FMOD.Studio.STOP_MODE.ALLOWFADEOUT); // ou .IMMEDIATE
    }
}
