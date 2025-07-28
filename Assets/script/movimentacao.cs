using System.Collections;
using UnityEngine;

public class movimentacaoPlayer : MonoBehaviour
{
    Rigidbody2D rb;
    public float velocidade;
    public float gastoEst;
    public float multiplicadorSpeed;
    estamina est;
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        est = GetComponent<estamina>();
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
        
        if (Input.GetKeyDown(KeyCode.LeftControl) && gastoEst <= estamina.estaminaValor)
        {
            velocidade *= multiplicadorSpeed;
            est.mudancaEstamina(gastoEst);
            StartCoroutine(cooldownSprint());
        }
    }

    IEnumerator cooldownSprint()
    {
        yield return new WaitForSeconds(5);
        velocidade /= multiplicadorSpeed;
    }
}
