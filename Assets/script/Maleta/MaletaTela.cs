using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class MaletaTela : MonoBehaviour
{
    public TextMeshProUGUI Slot_text;
    public ArmaOBJ slot_arma1;
    public ArmaOBJ slot_arma2;
    public Image slot_arma1_img;
    public Image slot_arma2_img;
    private int slot_atual = 1;

    private void Start()
    {
        if (Slot_text != null)
            Slot_text.text = "Slot 1";
    }

    public bool AdicionarArma(ArmaOBJ nova_arma)
    {

        // VERIFGICAÇÃO PARA VER SE A ARMA JÁ FOI SELECIONADA
        if (slot_arma1 == nova_arma || slot_arma2 == nova_arma)
        {
            Slot_text.text = "Arma: " + nova_arma.nome + " Ja escolhida";
            return false;
        }


        if(slot_atual == 1)
        {
            Slot_text.text = "SLOT 1";

            slot_arma1 = nova_arma;
            slot_arma1_img.sprite = nova_arma.armaSprite;
            
            //slot_arma1.color = Color.white;

            slot_atual = 2;

            Debug.Log("Adicionou a arma: " + nova_arma.nome + " no slot 1, slot 2 liberado");
            Slot_text.text = "Slot 2";
        }
        else
        {
            Slot_text.text = "Slot 2";

            slot_arma2 = nova_arma;
            slot_arma2_img.sprite = nova_arma.armaSprite;

            //slot_arma2.color = Color.white;

            slot_atual = 1;

            Debug.Log("Adicionou a arma: " + nova_arma.nome + " no slot 2");
            Slot_text.text = "SLOT 1";
        }

        AtualizarEquipmentManager();
        return true;
    }

    private void AtualizarEquipmentManager()
    {
        if (EquipmentManager.Instance != null)
        {
            EquipmentManager.Instance.AtualizarArmasDeMaleta(slot_arma1, slot_arma2);
        }
    }
}
