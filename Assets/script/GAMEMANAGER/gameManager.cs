using System.Collections;
using System.Collections.Generic;
using TMPro;
//using UnityEditor.SearchService;
using UnityEngine;


public class gameManager : MonoBehaviour
{
    [Header("Cronometro")]
    [Min(0)]
    public float timer;
    public TextMeshProUGUI timerTexto;

    [Header("Pausa Menu")]
    public GameObject mapa;
    public bool mapaAberto;

    [Header("Config Derrota")]
    public string cenaDerrota;
    chamarCenas carregarCenaScript;


    [Header("Status do Player")]
    public playerAtributos playerAtributos;

    private void Start()
    {
        Time.timeScale = 1;
        carregarCenaScript = FindObjectOfType<chamarCenas>();
    }

    private void Update()
    {
        AbrirPausa();
        ChamarDerrota();
        //ChamarVitoria();


        if (timer - Time.deltaTime > 0) timer -= Time.deltaTime;
        else timer = 0;

            AtualizarUICronometro();


    }

    public void AbrirPausa()
    {
        if (Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(KeyCode.M))
        {
            if (mapa.activeInHierarchy == false)
            {
                mapa.SetActive(true); // Abre o menu
                Time.timeScale = 0f;  // pausa o jogo
                mapaAberto = true;

                //Libera cursor do mouse
                Cursor.lockState = CursorLockMode.None;
                Cursor.visible = true;

            }
            else
            {
                mapa.SetActive(false);
                Time.timeScale = 1f;
                mapaAberto =false;
            }
        }
    }

    public void FecharPausa()
    {
        if (mapa.activeInHierarchy == true)
        {
            mapa.SetActive(false);
           
            Time.timeScale = 1f;
            mapaAberto = false;

            
        }
    }

    public void ChamarDerrota()
    {
        if (playerAtributos.vidaAtual <= 0)
        {
            carregarCenaScript.CarregarCena(cenaDerrota);
        }  
    }

    public void ChamarVitoria()
    {
        if (timer < 0) carregarCenaScript.CarregarCena("Vitoria");
    }

    public void AtualizarUICronometro()
    {
        int minutos = Mathf.FloorToInt(timer / 60);
        int segundos = Mathf.FloorToInt(timer % 60);
        timerTexto.text = string.Format("{0:00}:{1:00}", minutos, segundos);
    }


}
