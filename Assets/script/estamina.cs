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
    public float recoverValor;
    public TextMeshProUGUI estaminaTela;
    Coroutine recover;
    
    void Start()
    {
        estaminaTela.text = estaminaValor.ToString();
        estaminaValorReserva = estaminaValor;
    }
    void estaminaBarra()
    {
        float fillAmount = (estaminaValor / estaminaValorReserva);
        barraEstamina.fillAmount = fillAmount;
        estaminaTela.text = estaminaValor.ToString();
        if(recover == null) recover = StartCoroutine(recoverEstamiana());
    }

    public void mudancaEstamina(float valor)
    {
        estaminaValor -= valor;
        estaminaBarra();
    }

    IEnumerator recoverEstamiana()
    {
        while (estaminaValor < estaminaValorReserva)
        {
            yield return new WaitForSeconds(0.5f);
            estaminaValor += recoverValor;
            estaminaBarra();
            if (estaminaValor >= estaminaValorReserva)
            {
                estaminaValor = estaminaValorReserva;
                StopCoroutine(recover);
                recover = null;
                break;
            }
        }
    }
}
