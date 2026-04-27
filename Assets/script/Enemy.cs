using System.Collections;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    [Header("Dados do inimigo")]
    public EnemyOBJ enemyOBJ;
    public GameObject bullet;
    public float forca;
    public float tempoTiro;
    public LayerMask playerMask;
    private GameObject weaponObject;
    private GameObject weaponBarrel;
    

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
    public float fireRate;
    private float tempoUltimoTiro;
    private float meleeHitCooldown;
    private float meleeDamage;

    
    

    void Start()
    {
        alvo = GameObject.FindWithTag("Player");

        rb = GetComponent<Rigidbody2D>();
        srCorpo = GetComponent<SpriteRenderer>();
        srMao = transform.Find("mao").GetComponent<SpriteRenderer>();


        srCorpo.sprite = enemyOBJ.sprite_variation[Random.Range(0, enemyOBJ.sprite_variation.Length)];
        //srMao.sprite = enemyOBJ.mao;
        vida = enemyOBJ.vida;
        speedBase = enemyOBJ.velocidade;
        speed = speedBase;
        tempoUltimoTiro = Time.time;

        //Coletando os dados de poscionamento da arma e passando eles pro game object
        weaponObject = transform.GetChild(0).gameObject;
        weaponObject.transform.localPosition = enemyOBJ.weaponPos;
        weaponBarrel = weaponObject.transform.GetChild(0).gameObject;

       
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
        //Se o inimigo for um atirador
        if (enemyOBJ.atirador)
        {
            //Criando a área de detecção de player
            Collider2D shootRange = Physics2D.OverlapCircle(transform.position, enemyOBJ.rangeRadius, playerMask);
            //se o player estiver no alcance o inmigo vai atirar, caso não, o inimigo vai seguir o player até ele chegar no alcance de tiro
            if (shootRange != null)
            {
                //Parando o inimigo
                rb.velocity = Vector2.zero;

                
                if (fireRate <= 0)
                {
                    //Atirando e resetando o contador do fire rate
                    Atirar();
                    fireRate = enemyOBJ.fireRate;
                    
                }
            }
            else
            {
                //perseguindo o player
                rb.velocity = direcao.normalized * speed;
               
            }
            
        }
        //Se o inimigo não for um atirador
        if (!enemyOBJ.atirador)
        {
            //perseguindo o player
            rb.velocity = direcao.normalized * speed;
        }

    }

    void Atirar()
    {
        GameObject bala = Instantiate(bullet, weaponBarrel.transform.position, Quaternion.identity);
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
        Gizmos.DrawWireSphere(transform.position,enemyOBJ.rangeRadius);
    }

    public void OnTriggerStay2D(Collider2D collision)
    {
       playerAtributos playerAtt = collision.GetComponent<playerAtributos>();
        if (playerAtt != null) {

            if (meleeHitCooldown > .2f)
            {
                playerAtt.hitVida(enemyOBJ.dano);
                meleeHitCooldown = 0;
            }
        }
    }
}
