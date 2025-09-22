using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class chamarCenas : MonoBehaviour
{
    
    public void CarregarCena(string nomeCena)
    {
        if (!string.IsNullOrEmpty(nomeCena))
        {
            SceneManager.LoadScene(nomeCena);
        }
        else
        {
            Debug.LogWarning("Nenhuma cena definida para carregar.");
        }
    }

   
}
