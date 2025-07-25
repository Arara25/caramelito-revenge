using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class movimentacaoPlayer : MonoBehaviour
{
    Rigidbody2D rb;
    public float velocidade;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void FixedUpdate()
    {
        float hori = Input.GetAxis("Horizontal");
        float vert = Input.GetAxis("Vertical");

        Vector2 direcaoFrente = transform.up;
        Vector2 direcaoDireita = transform.right;

        Vector2 direcaoMovimento = (direcaoFrente * vert + direcaoDireita * hori).normalized;

        if (direcaoMovimento != Vector2.zero)
        {
            rb.MovePosition(rb.position + direcaoMovimento * velocidade * 1.5f * Time.fixedDeltaTime);
        }
    }
}
