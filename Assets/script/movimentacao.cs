using FMOD.Studio;
using FMODUnity;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class MovimentacaoPlayer : MonoBehaviour
{
    [Header("Movimento")]
    public float velocidade = 5f;
    public float multiplicadorSprint = 2f;
    public float gastoEstPorSegundo = 5f;

    [Header("Estamina Atributos")]
    public int valorEstMax;
    public int valorEstAtual;
    public Slider slider;
    public bool sprintando = false;
    public int gastoEst;


    private Rigidbody2D rb;
    private Vector2 movimento;    

    

    [Header("FMOD")]
    public string musicEventPath;
    private EventInstance musicInstance;
    private bool passosTocando = false;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        musicInstance = RuntimeManager.CreateInstance(musicEventPath);

        valorEstAtual = valorEstMax;
        slider.maxValue = valorEstMax;
        slider.value = valorEstAtual;

    }

    void Update()
    {
        float hori = Input.GetAxisRaw("Horizontal");
        float vert = Input.GetAxisRaw("Vertical");

        movimento = new Vector2(hori, vert).normalized;

        float velocidadeAtual = velocidade;


        if (Input.GetKey(KeyCode.LeftControl) && valorEstAtual > 0f)
        {
            sprintando = true;

            
            
            velocidadeAtual *= multiplicadorSprint;
            valorEstAtual -= gastoEst;
            rb.MovePosition(rb.position + movimento * velocidadeAtual * Time.deltaTime);

            valorEstAtual -= Mathf.RoundToInt(gastoEstPorSegundo * Time.deltaTime);




        }
        else
        {
            sprintando = false;
        }

        rb.MovePosition(rb.position + movimento * velocidadeAtual * Time.deltaTime);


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
        
        // Calcula velocidade final
        

        
        
    }

    

    
}
