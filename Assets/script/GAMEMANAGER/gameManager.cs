using System.Collections;
using System.Collections.Generic;
using UnityEditor.SearchService;
using UnityEngine;
using UnityEngine.SceneManagement;

public class gameManager : MonoBehaviour
{
    [Header("Pausa Menu")]
    public GameObject mapa;
    public bool mapaAberto;
    

    private void Update()
    {
        abrirPausa();
    }
    
    public void abrirPausa()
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
}
