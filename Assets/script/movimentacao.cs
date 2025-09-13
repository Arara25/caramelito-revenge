using FMOD.Studio;
using FMODUnity;
using System.Collections;
using UnityEngine;

public class MovimentacaoPlayer : MonoBehaviour
{
    [Header("Movimento")]
    public float velocidade = 5f;
    public float multiplicadorSprint = 2f;
    public float gastoEstPorSegundo = 5f; 

    private Rigidbody2D rb;
    private Vector2 movimento;

    [Header("Corrida")]
    public bool sprintando = false;

    [Header("Estamina")]
    public estamina est; 

    [Header("FMOD")]
    public string musicEventPath;
    private EventInstance musicInstance;
    private bool passosTocando = false;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        musicInstance = RuntimeManager.CreateInstance(musicEventPath);
    }

    void Update()
    {
        
        float hori = Input.GetAxisRaw("Horizontal");
        float vert = Input.GetAxisRaw("Vertical");
        movimento = new Vector2(hori, vert).normalized;

        
        if (Input.GetKey(KeyCode.LeftControl) && est.estaminaValor > 0f)
        {
            sprintando = true;
        }
        else
        {
            sprintando = false;
        }

        // Som de passos
        if (movimento != Vector2.zero)
        {
            if (!passosTocando)
            {
                musicInstance.start();
                passosTocando = true;
            }
        }
        else
        {
            if (passosTocando)
            {
                musicInstance.stop(FMOD.Studio.STOP_MODE.ALLOWFADEOUT);
                passosTocando = false;
            }
        }
    }

    void FixedUpdate()
    {
        // Calcula velocidade final
        float velocidadeAtual = velocidade;
        if (sprintando && est.estaminaValor > 0)
        {
            velocidadeAtual *= multiplicadorSprint;
            est.mudancaEstamina(Time.fixedDeltaTime * gastoEstPorSegundo); 
        }

        // Movimento físico
        rb.MovePosition(rb.position + movimento * velocidadeAtual * Time.fixedDeltaTime);
    }

    
}
