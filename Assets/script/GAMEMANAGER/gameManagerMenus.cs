using System.Collections;
using System.Collections.Generic;
using UnityEditor.SearchService;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
public class gameManagerMenus : MonoBehaviour
{
    [Header("Cenas")]
    public string play;

    [Header("Janelas")]
    public GameObject opcoes;
    private bool opcoesAberto;
    public string recomp;
    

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
            }
    }
    public void FecharOpcoes()
    {
        if (opcoes.activeInHierarchy == true && opcoesAberto == true)
        {
            opcoes.SetActive(false);
        }
    }

    public void FecharJogo()
    {
        Application.Quit();
        Debug.Log("Jogo fechado");

    }

}
