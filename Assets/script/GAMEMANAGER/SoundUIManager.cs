using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SoundUIManager : MonoBehaviour
{
    [Header("Controladora")]
    public AudioSource controladora;
    [Header("Sons Ui Botoes MenuPadrao")]
    public AudioClip somClique;
    [Header("Sons UI Botoes opcoes")]
    public AudioClip somOpcoes;

    public void TocarSom()
    {
        if(this.gameObject.tag == "botoesMenu")
        {
            controladora.PlayOneShot(somClique);
        }

        if (this.gameObject.tag == "botoesOpcoes")
        {
            controladora.PlayOneShot(somOpcoes);
        }
    }

}
