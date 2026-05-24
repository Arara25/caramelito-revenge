using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;


public class Portrait_Armas : MonoBehaviour
{
    public ArmaOBJ armaOBJ; 

    public MaletaTela maletaTela;

    Button botao;
    private void Start()
    {
        botao = GetComponent<Button>();
    }
    public void Selecionar_Arma()
    {
        maletaTela.AdicionarArma(armaOBJ);
    }   
}
