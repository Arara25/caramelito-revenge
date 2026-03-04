using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SkillCast : MonoBehaviour
{

    [Header("Skills")]
    public GameObject objetoLatido;
    
    //Dados de rotação do player
    int side;
    Vector2 rotation;
    float rot;

    //custo da skill
    float custo;

    //referência dos objetos
    MovimentacaoPlayer playerMov;
    SpriteRenderer spriteRenderer;
    gunrotation gunrot;
    Rigidbody2D rb;
    playerAtributos playerAtt;


    //Dados de skill
    public float forcaDash;
    public float healBuffer;

    //Dicionários
    string playerRotation;
    string playerSide;

    Dictionary<string, int> playerSideIndex = new Dictionary<string, int>();
    Dictionary<string,Vector2> playerRotationIndex = new Dictionary<string,Vector2>();
  
    void Start()
    {
        playerMov = GetComponent<MovimentacaoPlayer>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        gunrot = GetComponentInChildren<gunrotation>();
        rb = GetComponent<Rigidbody2D>();
        playerAtt = GetComponent<playerAtributos>();

        playerRotationIndex["up"] = new Vector2(0, 1);
        playerRotationIndex["down"] = new Vector2(0, -1);
        playerSideIndex["up"] = 90;
        playerSideIndex["down"] = -90;


    }


    void Update()
    {
        //Pegando o lado que o player está olhando
        playerRotationIndex["side"] = spriteRenderer.flipX ? new Vector2(-1,0) : new Vector2(1, 0);
        playerSideIndex["side"] = spriteRenderer.flipX ? 179 : 1;


        playerRotation = playerMov.GetSide();
        playerSide = playerMov.GetSide();


        rotation = playerRotationIndex[playerRotation];
        side = playerSideIndex[playerSide];

        rot = gunrot.angulo;

        healBuffer -= Time.deltaTime;

        if (Input.GetKeyDown(KeyCode.Q)) Latido();
        if (Input.GetKeyDown(KeyCode.LeftControl)) Dash();
        if (Input.GetKeyDown(KeyCode.LeftAlt)) Heal();
    }

    private void FixedUpdate()
    {
       
    }


    public void Latido()
    {
        custo = 10;
        if (playerMov.valorEstAtual - custo < 0) return;
        GameObject latidoInstance = Instantiate(objetoLatido, new Vector2 (transform.position.x, transform.position.y + 2), Quaternion.Euler(0,0,side - 90));
        Latido latido = latidoInstance.GetComponent<Latido>();
        latido.direction = rotation;
       
        playerMov.valorEstAtual -= custo;
    }

    public void Dash()
    {
        custo = 15;
        if (playerMov.valorEstAtual - custo < 0 || playerMov.isDashing) return;
        playerMov.isDashing = true;
        playerMov.valorEstAtual -= custo;
    }

    public void Heal()
    {
        custo = 10;
        if (playerMov.valorEstAtual - custo < 0 || healBuffer > 0) return;
        playerMov.valorEstAtual -= custo;
        playerAtt.HealPlayer(Convert.ToInt32(custo / 10));
        healBuffer = .2f;

    }

}
