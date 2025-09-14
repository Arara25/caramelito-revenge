using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class armaControle : MonoBehaviour
{
    [Header("---Componentes/Objetos---")]
    public GameObject bullet;
    public GameObject target;
    public GameObject armaEquipada;
    public GameObject canoArma;
    public SpriteRenderer spriteRenderer;
    public GameObject player;
    [Space(15)]

    [Header("---Dados Gerais---")]
    public float forca = 10;
    Vector2 direcao;
    int danoEquipado;
    int numProjeteis;
    float fireRateEquipado;
    bool autoEquipado;
    bool podeDisparar = true;
    [Space(15)]




    public List<GameObject> armas = new List<GameObject>();
    Coroutine disparando;
    //skillManager skill;

    void Start()
    {
        //skill = GetComponentInParent<skillManager>();
        canoArma = transform.GetChild(0).gameObject;
        spriteRenderer = GetComponent<SpriteRenderer>();
        player = transform.parent.gameObject;
        if (armas.Count > 0)
        {
            EquipaArma(0);
        }
    }

    void Update()
    {
        Vector2 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        target.transform.position = mousePos;

        //mantendo sempre a arma na frente do player
        spriteRenderer.sortingOrder = player.GetComponent<SpriteRenderer>().sortingOrder + 1;
        
        direcao = target.transform.position - transform.position;
        float angulo = Mathf.Atan2(direcao.y, direcao.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0, 0, angulo);

        transform.localScale = angulo > 90 || angulo < -90 ? new Vector3(1,-1,1): new Vector3(1, 1, 1);
        
        player.GetComponent<SpriteRenderer>().flipX = angulo > 90 || angulo < -90 ? true : false;

        if (Input.GetKeyDown(KeyCode.Alpha1)) EquipaArma(0);
        else if (Input.GetKeyDown(KeyCode.Alpha2)) EquipaArma(1);
        else if (Input.GetKeyDown(KeyCode.Alpha3)) EquipaArma(2);
    }

    private void FixedUpdate()
    {
        
    }

    void EquipaArma(int i)
    {
        podeDisparar = false;
        if (disparando != null)StopCoroutine(disparando);
        if (i < armas.Count)
        {
            armaEquipada = armas[i];
            gameObject.GetComponent<SpriteRenderer>().sprite = armas[i].GetComponent<arma>().ArmaObj.armaSprite;
            //skill.tradeGun(armas[i].GetComponent<arma>().ArmaObj);
            var obj = armaEquipada.GetComponent<arma>().ArmaObj;
            danoEquipado = obj.dano;
            fireRateEquipado = obj.fireRate;
            autoEquipado = obj.auto;
            numProjeteis = obj.numProjeteis;
            podeDisparar = true;
            disparando = StartCoroutine(disparo(numProjeteis));
        }
    }

    IEnumerator disparo(int numProjeteis)
    {
        while (podeDisparar)
        {
            if (numProjeteis > 1)
            {
                float spreadAngle = 30f; // ângulo total do cone (em graus)
                float angleStep = spreadAngle / (numProjeteis - 1);
                float startAngle = -spreadAngle / 2f;

                Vector2 direcaoBase = direcao.normalized;

                for (int i = 0; i < numProjeteis; i++)
                {
                    float angleOffset = startAngle + angleStep * i;
                    float angleRad = Mathf.Deg2Rad * angleOffset;
                    Vector2 direcaoRotacionada = new Vector2(
                        direcaoBase.x * Mathf.Cos(angleRad) - direcaoBase.y * Mathf.Sin(angleRad),
                        direcaoBase.x * Mathf.Sin(angleRad) + direcaoBase.y * Mathf.Cos(angleRad)
                    );

                    GameObject bala = Instantiate(bullet, canoArma.transform.position, Quaternion.identity);
                    bala.GetComponent<bulletScript>().dano = danoEquipado;
                    bala.GetComponent<Rigidbody2D>().AddForce(direcaoRotacionada * forca);
                    
                }
            }
            else
            {

                for (int i = 0; i < numProjeteis; i++)
                {
                    GameObject bala = Instantiate(bullet, canoArma.transform.position, Quaternion.identity);
                    bala.GetComponent<bulletScript>().dano = danoEquipado;
                    bala.GetComponent<Rigidbody2D>().AddForce(direcao.normalized * forca);
                    
                }
            }
            yield return new WaitForSeconds(fireRateEquipado);
        }
    }
}
