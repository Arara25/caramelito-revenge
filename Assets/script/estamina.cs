using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class estamina : MonoBehaviour
{
    public static float estaminaValor = 20;
    public Image barraEstamina;
    float estaminaValorReserva;
    public TextMeshProUGUI estaminaTela;
    
    void Start()
    {
        estaminaTela.text = estaminaValor.ToString();
        estaminaValorReserva = estaminaValor;
    }
    void estaminaBarra()
    {
        float fillAmount = estaminaValor * estaminaValorReserva / 100;
        barraEstamina.fillAmount = fillAmount;
        estaminaTela.text = estaminaValor.ToString();
    }

    public void mudancaEstamina(int valor)
    {
        estaminaValor -= valor;
        estaminaBarra();
    }
}
