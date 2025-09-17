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
    public string opcoes;
    public string recomp;
    public string sair;

    public void IniciarJogo()
    {
        SceneManager.LoadScene(play);
    }

}
