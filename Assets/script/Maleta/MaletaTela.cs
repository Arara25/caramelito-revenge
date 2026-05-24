using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class MaletaTela : MonoBehaviour
{
    public TextMeshProUGUI Slot_text;
    public Image slot_arma1;
    public Image slot_arma2;

    private int slot_atual = 1;

    private void Start()
    {
        if (Slot_text != null)
            Slot_text.text = "Slot 1";
    }

    public void AdicionarArma( Sprite img_arma, string nome_arma, ArmaOBJ armaOBJ)
    {
        if(slot_atual == 1)
        {
            Slot_text.text = "Slot 1";

            slot_arma1.sprite = img_arma;
            slot_arma1.color = Color.white;

            slot_atual = 2;

            Debug.Log("Adicionou a arma: " + nome_arma + " no slot 1, slot 2 liberado");
            Slot_text.text = "Slot 2";
        }
        else
        {
            Slot_text.text = "Slot 2";

            slot_arma2.sprite = img_arma;
            slot_arma2.color = Color.white;

            slot_atual = 1;

            Debug.Log("Adicionou a arma: " + nome_arma + " no slot 2");
            Slot_text.text = "PLAY!!!";
        }
    }
}
