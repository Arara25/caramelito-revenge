using System.Collections;
using System.Collections.Generic;
using UnityEditor.SearchService;
using UnityEngine;


public class gameManager : MonoBehaviour
{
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
        
        carregarCenaScript = FindObjectOfType<chamarCenas>();
    }

    private void Update()
    {
        AbrirPausa();
        ChamarDerrota();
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

    public void ChamarDerrota()
    {
        if (playerAtributos.vidaAtual <= 0)
        {
            carregarCenaScript.CarregarCena(cenaDerrota);
        }  
    }
}
