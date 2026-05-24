using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Portrait_Armas : MonoBehaviour
{
    public Sprite img_arma;
    public string nome_arma;

    public ArmaOBJ armaOBJ; 

    public MaletaTela maletaTela;

    public void Selecionar_Arma()
    {
        maletaTela.AdicionarArma(img_arma, nome_arma, armaOBJ);
    }    
}
