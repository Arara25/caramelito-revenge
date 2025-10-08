using System.Collections;
using System.Collections.Generic;
//using UnityEditor.SearchService;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using Unity.VisualScripting;
public class gameManagerMenus : MonoBehaviour
{
    [Header("Cenas")]
    public string play;
    public string menu;

    [Header("Janelas")]
    public GameObject opcoes;
    public bool opcoesAberto;
    public GameObject audioJanela;
    public GameObject idiomas;
    public GameObject creditos;
    public GameObject video;



    [Header("Selecionados")]
    public  GameObject sinal;


    [Header("Sons dos botões")]
    public AudioSource audioSource;
    public AudioClip clickSound;
    
    private void Start()
    {
        //Voltando o cursor ao normal, caso o player saia do jogo
        Cursor.SetCursor(null, Vector2.zero, CursorMode.Auto);

        //Colocando o som de click em todos os botões da cena
        Button[] btns = FindObjectsOfType<Button>();
        foreach(Button btn in btns)
        {
            btn.onClick.AddListener(() => PlayClickSound());
        }

    }
    public void IniciarJogo()
    {
        LoadingScene.CarregarCena(play);

        
    }

    public void VoltarMenu()
    {
        SceneManager.LoadScene(menu);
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
    public void AbrirVideo()
    {
        if (video.activeInHierarchy == false)
        {
            FecharTodos();
            video.SetActive(true);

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
        if (opcoes.activeInHierarchy == true)
        {
            StartCoroutine(FecharOpcoesCoroutine());
        }
    }

    private IEnumerator FecharOpcoesCoroutine()
    {
        
        yield return new WaitForSeconds(1.5f);

        FecharTodos(); 
        opcoes.SetActive(false);
    }



    public void FecharJogo()
    {
        Application.Quit();
        Debug.Log("Jogo fechado");

    }

    public void PlayClickSound()
    {
        if (audioSource != null && clickSound != null) audioSource.PlayOneShot(clickSound);
    }
}
