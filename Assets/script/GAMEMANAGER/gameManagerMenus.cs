using System.Collections;
using System.Collections.Generic;
using UnityEditor.SearchService;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using Unity.VisualScripting;
public class gameManagerMenus : MonoBehaviour
{
    [Header("Cenas")]
    public string play;

    [Header("Janelas")]
    public GameObject opcoes;
    public bool opcoesAberto;
    public GameObject audioJanela;
    public GameObject idiomas;
    public GameObject creditos;



    [Header("Selecionados")]
    private  GameObject sinal;
    

    public void IniciarJogo()
    {
        SceneManager.LoadScene(play);
    }

    public void AbrirOpcoes()
    {
            if (opcoes.activeInHierarchy == false)
            {
                opcoes.SetActive(true); // Abre o menu
                opcoesAberto = true;
                if (opcoes.activeInHierarchy == true)
                {
                opcoesAberto = true;
                }
            }
    }

    public void AparecerSinal(GameObject novoSinal)
    {
        if (sinal != null)
        {
            sinal.SetActive(false);
        }

        novoSinal.SetActive(true);

        sinal = novoSinal;
    }

    public void AbrirAudio()
    {
        if (audioJanela.activeInHierarchy == false)
        {
            FecharTodos();
            audioJanela.SetActive(true);
             
        }
    }
    public void AbrirCreditos()
    {
        if (creditos.activeInHierarchy == false)
        {
            FecharTodos();
            creditos.SetActive(true);
             
        }
    }
    public void AbrirIdiomas()
    {
        if (idiomas.activeInHierarchy == false)
        {

            FecharTodos();
            idiomas.SetActive(true);
             
        }
    }

    public void FecharTodos()
    {
        idiomas.SetActive(false);
        audioJanela.SetActive(false);
        creditos.SetActive(false);
    }
    public void FecharOpcoes()
    {
        if (opcoes.activeInHierarchy == true && opcoesAberto == true)
        {
            FecharTodos();
            opcoes.SetActive(false);
        }
    }

    public void FecharJogo()
    {
        Application.Quit();
        Debug.Log("Jogo fechado");

    }

}
