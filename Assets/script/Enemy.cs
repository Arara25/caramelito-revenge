using System.Collections;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    [Header("Dados do inimigo")]
    public EnemyOBJ enemyOBJ;
    public GameObject bullet;
    public float forca;

    [Header("Componentes")]
    private Rigidbody2D rb;
    private SpriteRenderer srCorpo;
    private SpriteRenderer srMao;

    private GameObject alvo;
    private float vida;
    private float speedBase;
    private float speed;
    private float tempoDebuff;

    private Vector3 direcao;

    [Header("Controle de ataque")]
    public float intervaloTiro = 1.5f;
    private float tempoUltimoTiro;

    void Start()
    {
        alvo = GameObject.FindWithTag("Player");

        rb = GetComponent<Rigidbody2D>();
        srCorpo = GetComponent<SpriteRenderer>();
        srMao = transform.Find("mao").GetComponent<SpriteRenderer>();

        srCorpo.sprite = enemyOBJ.aparencia;
        srMao.sprite = enemyOBJ.mao;

        vida = enemyOBJ.vida;
        speedBase = enemyOBJ.velocidade;
        speed = speedBase;
        tempoUltimoTiro = Time.time;
    }

    void Update()
    {
        if (alvo == null) return;

        direcao = alvo.transform.position - transform.position;

        if (enemyOBJ.atirador)
        {
            PerseguirComAtaque();
        }
        else
        {
            PerseguirCorpoACorpo();
        }
    }

    void PerseguirCorpoACorpo()
    {
        if (direcao.magnitude > 1f)
        {
            transform.position = Vector3.MoveTowards(transform.position, alvo.transform.position, speed * Time.deltaTime);
        }
    }

    void PerseguirComAtaque()
    {
        if (direcao.magnitude > 7f)
        {
            transform.position = Vector3.MoveTowards(transform.position, alvo.transform.position, speed * Time.deltaTime);
        }
        else
        {
            if (Time.time - tempoUltimoTiro > intervaloTiro)
            {
                Atirar();
                tempoUltimoTiro = Time.time;
            }
        }
    }

    void Atirar()
    {
        GameObject bala = Instantiate(bullet, transform.position, Quaternion.identity);
        bala.GetComponent<bulletEnemyScript>().dano = enemyOBJ.dano;
        bala.GetComponent<Rigidbody2D>().AddForce(direcao.normalized * forca);
    }

    public void vidaManager(int dano)
    {
        vida -= dano;
        if (vida <= 0 )
        {
            Destroy(gameObject);
        }
    }

    public void slowDown(float timer, float reducao)
    {
        if (!IsInvoking("ResetSpeed"))
        {
            speed /= reducao;
            Invoke("ResetSpeed", timer);
        }
    }

    void ResetSpeed()
    {
        speed = speedBase;
    }
}
