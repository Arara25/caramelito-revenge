using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class playerEstamina : MonoBehaviour
{
    [Header("Estamina Atributos")]
    public int valorMax;
    public int valorAtual;
    public Slider slider;

    // Start is called before the first frame update
    void Start()
    {
        valorAtual = valorMax;

        slider.maxValue = valorMax;
        slider.value = valorAtual;

    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
