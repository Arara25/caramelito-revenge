using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class armaControle : MonoBehaviour
{
    [Header("---Componentes/Objetos---")]
    public GameObject bullet;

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
    public float fireRateEquipado;
    public float fireTimer;
    bool autoEquipado;
    public bool podeDisparar = true;
    [Space(15)]




    public List<GameObject> armas = new List<GameObject>();
    Coroutine disparando;


    void Start()
    {

        canoArma = transform.GetChild(0).gameObject;
        spriteRenderer = GetComponent<SpriteRenderer>();
        player = transform.root.gameObject;
        if (armas.Count > 0)
        {
            EquipaArma(0);
        }
    }

    void Update()
    {
        if (armas.Count < EquipmentManager.Instance.armas.Count)
        {
            for (int i = 0; i < EquipmentManager.Instance.armas.Count; i++)
            {
                armas.Add(EquipmentManager.Instance.armas[i]);

            }
        }
        Vector3 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        direcao = mousePos - transform.position;
        if (Input.GetKeyDown(KeyCode.Alpha1)) EquipaArma(0);
        else if (Input.GetKeyDown(KeyCode.Alpha2)) EquipaArma(1);
        else if (Input.GetKeyDown(KeyCode.Alpha3)) EquipaArma(2);
        else if (Input.GetKeyDown(KeyCode.Alpha4)) EquipaArma(3);
        //mantendo sempre a arma na frente do player
        spriteRenderer.sortingOrder = player.gameObject.GetComponent<MovimentacaoPlayer>().side.Equals("up") ? player.GetComponent<SpriteRenderer>().sortingOrder - 3 : player.GetComponent<SpriteRenderer>().sortingOrder + 3;

        fireTimer += Time.deltaTime;

    }

    private void FixedUpdate()
    {

        if (Input.GetMouseButton(0) && fireTimer > fireRateEquipado)
        {
            if (podeDisparar) Fire(numProjeteis);
            fireTimer = 0;
        }




    }

    void EquipaArma(int i)
    {


        if (i < armas.Count)
        {
            armaEquipada = armas[i];
            gameObject.GetComponent<SpriteRenderer>().sprite = armas[i].GetComponent<arma>().ArmaObj.armaSprite;

            var obj = armaEquipada.GetComponent<arma>().ArmaObj;
            AudioManager.Instance.PlaySFX(obj.switchSound, 1f);
            danoEquipado = obj.dano;
            fireRateEquipado = obj.fireRate;
            autoEquipado = obj.auto;
            numProjeteis = obj.numProjeteis;

            transform.localPosition = obj.gunPosition;
            canoArma.transform.localPosition = obj.barrelPosition;
            spriteRenderer = GetComponent<SpriteRenderer>();

            if (obj.melee)
            {
                Faca meeleeControl = gameObject.AddComponent<Faca>();
                meeleeControl.enabled = true;
                BoxCollider2D meleeHitbox = GetComponent<BoxCollider2D>();
                meleeHitbox.enabled = true;
                
                
                
            }
            else
            {
                
                Faca meeleeControl = GetComponent<Faca>();
                if (meeleeControl != null) Destroy(meeleeControl);
                BoxCollider2D meleeHitbox = GetComponent<BoxCollider2D>();
                if (meleeHitbox != null) meleeHitbox.enabled = false;

            }

        }
    }

    IEnumerator disparo(int numProjeteis)
    {
        podeDisparar = true;
        yield return new WaitForSeconds(fireRateEquipado);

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
                AudioManager.Instance.PlaySFX(armaEquipada.GetComponent<arma>().ArmaObj.shotAudio, .3f);
            }
            else
            {

                for (int i = 0; i < numProjeteis; i++)
                {
                    GameObject bala = Instantiate(bullet, canoArma.transform.position, Quaternion.identity);
                    bala.GetComponent<bulletScript>().dano = danoEquipado;
                    bala.GetComponent<Rigidbody2D>().AddForce(direcao.normalized * forca);
                    AudioManager.Instance.PlaySFX(armaEquipada.GetComponent<arma>().ArmaObj.shotAudio, .2f);
                }
            }
            yield return new WaitForSeconds(fireRateEquipado);
        }
    }

    public void Fire(int numProjeteis)
    {
        if (!armaEquipada.GetComponent<arma>().ArmaObj.melee)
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
                AudioManager.Instance.PlaySFX(armaEquipada.GetComponent<arma>().ArmaObj.shotAudio, .3f);
            }
            else
            {

                for (int i = 0; i < numProjeteis; i++)
                {
                    GameObject bala = Instantiate(bullet, canoArma.transform.position, Quaternion.identity);
                    bala.GetComponent<bulletScript>().dano = danoEquipado;
                    bala.GetComponent<Rigidbody2D>().AddForce(direcao.normalized * forca);
                    AudioManager.Instance.PlaySFX(armaEquipada.GetComponent<arma>().ArmaObj.shotAudio, .2f);
                }
            }
        }
    }
}
