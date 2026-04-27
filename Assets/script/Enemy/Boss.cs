using System.Collections;
using UnityEngine;

public class Boss : MonoBehaviour
{
    [Header("Dados do inimigo")]
    public float forca;
    public LayerMask playerMask;
    public int dano;

    [Header("Componentes")]
    public Rigidbody2D rb;
    private SpriteRenderer srCorpo;

    public GameObject alvo;
    public float vida;
    public float speedBase;
    public float speed;
    private float tempoDebuff;

    private GameObject gm;
    private Vector3 direcao;

    [Header("Controle de ataque")]
    public float fireRate;
    private float tempoUltimoTiro;
    private float meleeHitCooldown;
    private float meleeDamage;




    void Start()
    {
        alvo = GameObject.FindWithTag("Player");

        gm = GameObject.Find("gameManager");
        rb = GetComponent<Rigidbody2D>();
        srCorpo = GetComponent<SpriteRenderer>();
       
        speed = speedBase;
        


    }

    void Update()
    {
        if (alvo == null) return;

        direcao = alvo.transform.position - transform.position;
        fireRate -= Time.deltaTime;
        meleeHitCooldown += Time.deltaTime;



        //flipando o inimigo dependendo do lado que ele estiver do player
        transform.localScale = new Vector3(Mathf.Sign(alvo.transform.position.x - transform.position.x), 1f, 1f);
    }
    private void FixedUpdate()
    {
        if (alvo == null) return;

        //perseguindo o player
        rb.velocity = direcao.normalized * speed;


        

    }


    public void vidaManager(int dano)
    {
        vida -= dano;
        if (vida <= 0)
        {
            gm.GetComponent<chamarCenas>().CarregarCena("Vitoria");
            Destroy(gameObject);
        }
    }

    public void slowDown(float timer, float reducao)
    {
        if (!IsInvoking("ResetSpeed"))
        {
            speed *= reducao;
            Invoke("ResetSpeed", timer);
        }
    }

    void ResetSpeed()
    {
        speed = speedBase;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.green;
    }

    public void OnTriggerStay2D(Collider2D collision)
    {
        playerAtributos playerAtt = collision.GetComponent<playerAtributos>();
        if (playerAtt != null)
        {

            if (meleeHitCooldown > .2f)
            {
                playerAtt.hitVida(dano);
                meleeHitCooldown = 0;
            }
        }
    }
}
