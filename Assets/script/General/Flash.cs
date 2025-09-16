using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DamageFlash : MonoBehaviour
{
    public Material defaultMaterial;
    public Material flashMaterial;
    public SpriteRenderer spriteRenderer;

    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        defaultMaterial = spriteRenderer.material;
        flashMaterial = Resources.Load<Material>("Materials/FlashMaterial");

    }

    void Update()
    {
        
    }

    public void Flash()
    {
        spriteRenderer.material = flashMaterial;
        Invoke("TurnBackToNormal", .15f);
    }

    public void TurnBackToNormal()
    {
        spriteRenderer.material = defaultMaterial;
    }
}
