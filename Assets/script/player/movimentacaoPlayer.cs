using FMOD.Studio;
using FMODUnity;
using System.Collections;
using System.Collections.Generic;
//using UnityEditor.Tilemaps;
using UnityEngine;
using UnityEngine.UI;

public class MovimentacaoPlayer : MonoBehaviour
{
    [Header("Movimento")]
    public float velocidade = 5f;
    public string side;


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

    [Header("Components")]
    public Animator anim;
    

    [Header("FMOD")]
    public string musicEventPath;
    private EventInstance musicInstance;
    [SerializeField] private EventReference stepSFX;
    private bool passosTocando = false;
    private EventInstance stepsInstance;
    private float stepTimer;
    private float stepInterval;

    Dictionary<string, int> moveIndex = new Dictionary<string, int>();
    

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
        anim = GetComponent<Animator>();
        
        moveIndex["up"] = 0;
        moveIndex["down"] = 1;
        moveIndex["side"] = 2;
        anim.SetBool("moving", true);
        stepsInstance = AudioManager.Instance.CreateEventInstance(AudioManager.Instance.stepSFX);
        musicInstance = RuntimeManager.CreateInstance(musicEventPath);        
        
    }

    public void Update()
    {
        side = GetSide();
        anim.SetInteger("move index", moveIndex[side]);
        
        //slider.value = valorEstAtual;
        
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
            stepInterval = .25f;
            float gasto = gastoEstPorSegundo * Time.deltaTime;
            valorEstAtual -= gasto;
            valorEstAtual = Mathf.Clamp(valorEstAtual, 0, valorEstMax);
            slider.value = valorEstAtual;

            if (valorEstAtual > 0f)
            {
                velocidadeAtual *= multiplicadorSprint;
            }


        }
        else
        {
            sprintando = false;
            stepInterval = 1.5f;
            if (valorEstAtual < valorEstMax)
            {
                float recuperacao = recuperacaoSegundos * Time.deltaTime;
                valorEstAtual += recuperacao;
                valorEstAtual = Mathf.Clamp(valorEstAtual, 0, valorEstMax);
                slider.value = valorEstAtual;

            }
        }
        



        rb.MovePosition(rb.position + movimento * velocidadeAtual * Time.fixedDeltaTime);


        // Som de passos
        if (movimento != Vector2.zero)
        {        
            stepTimer -= Time.deltaTime;
            if (stepTimer < 0)
            {
                AudioManager.Instance.PlayOneShot(stepSFX, transform.position);
                stepTimer = stepInterval;
            }
        }
        else
        {           
 
                stepTimer = 0;
        }

    }

    private string GetSide()
    {
        gunrotation gunRotation = GetComponentInChildren<gunrotation>();
        float rot = gunRotation.angulo;
        string side = "up";
        Vector2 dirToMouse = Camera.main.ScreenToWorldPoint(Input.mousePosition) - transform.position;
        if (rot > 45 && rot < 135) side = "up";
        else if (rot > -135 && rot < -45) side = "down";
        else side = "side";  
        if (side.Equals("side") && dirToMouse.x < 0) GetComponent<SpriteRenderer>().flipX = true;
        else GetComponent<SpriteRenderer>().flipX = false;
        return side;
    }


   



}
