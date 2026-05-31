using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class OpenWindow : MonoBehaviour
{
    [Header("Maleta")]
    public GameObject maleta;
    public bool maletaAberta;


    private void Update()
    {
        MaletaWindow();
    }



    public void MaletaWindow()
    {
        if (Input.GetKeyDown(KeyCode.B))
        {
            if (maleta.activeInHierarchy == false)
            {
                maleta.SetActive(true);
                maletaAberta = true;
                Time.timeScale = 0f;
            }
            else
            {
                maleta.SetActive(false);
                Time.timeScale = 1f;
            }
        }
    }

    public void OpenMaletaWindow()
    {
        if (maleta == null)
            return;

        if (!maleta.activeInHierarchy)
        {
            maleta.SetActive(true);
            maletaAberta = true;
            Time.timeScale = 0f;
        }
    }
}
