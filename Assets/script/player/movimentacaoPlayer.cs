using FMOD.Studio;
using FMODUnity;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class MovimentacaoPlayer : MonoBehaviour
{
    [Header("Movimento")]
    public float velocidade = 5f;


    [Header("Estamina Atributos")]
    public Slider slider;
    public float valorEstMax;
    public float valorEstAtual;
    public float multiplicadorSprint = 2f;
    public float gastoEstPorSegundo = 5f;

    [Header("Estamina Regen")]
    public bool sprintando;
    public float recuperacaoSegundos;

    private Rigidbody2D rb;
    private Vector2 movimento;



    [Header("FMOD")]
    public string musicEventPath;
    private EventInstance musicInstance;
    private bool passosTocando = false;


    void Awake()
    {
        valorEstAtual = valorEstMax;
        if (slider != null)
        {
            slider.maxValue = valorEstMax;
            slider.value = valorEstAtual;
        }
    }

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        musicInstance = RuntimeManager.CreateInstance(musicEventPath);

    }

    void FixedUpdate()
    {
        float hori = Input.GetAxisRaw("Horizontal");
        float vert = Input.GetAxisRaw("Vertical");

        movimento = new Vector2(hori, vert).normalized;

        float velocidadeAtual = velocidade;


        if (Input.GetKey(KeyCode.LeftShift) && valorEstAtual > 0f)
        {
            sprintando = true;

            float gasto = gastoEstPorSegundo * Time.deltaTime;
            valorEstAtual -= gasto;
            valorEstAtual = Mathf.Clamp(valorEstAtual, 0, valorEstMax);

            if (valorEstAtual > 0f)
            {
                velocidadeAtual *= multiplicadorSprint;
            }


        }
        else
        {
            sprintando = false;

            if (valorEstAtual < valorEstMax)
            {
                float recuperacao = recuperacaoSegundos * Time.deltaTime;
                valorEstAtual += recuperacao;
                valorEstAtual = Mathf.Clamp(valorEstAtual, 0, valorEstMax);

            }
        }
        slider.value = valorEstAtual;



        rb.MovePosition(rb.position + movimento * velocidadeAtual * Time.fixedDeltaTime);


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




}
