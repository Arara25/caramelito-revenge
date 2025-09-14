//using System.Collections;
//using System.Collections.Generic;
//using Unity.VisualScripting;
//using UnityEngine;
//using UnityEngine.UIElements;

//public class skillManager : MonoBehaviour
//{
//    public estamina est;
//    ArmaOBJ gunCtrl;
//    public GameObject latido;
//    public float forca;
//    public GameObject target;
//    Vector2 direcao;
//    float angulo;
    

//    void Start()
//    {
//        //est = GetComponent<estamina>();
//    }

//    // Update is called once per frame
//    void Update()
//    {
//        direcao = target.transform.position - transform.position;
//        angulo = Mathf.Atan2(direcao.y, direcao.x) * Mathf.Rad2Deg;
//        if (Input.GetKeyDown(KeyCode.Mouse0) && gunCtrl.skillCost <= est.estaminaValor)
//        {
//            est.mudancaEstamina(gunCtrl.skillCost);
//        }
//        if (Input.GetKeyDown(KeyCode.E) && latido.GetComponent<latidoSkill>().costEst <= est.estaminaValor)
//        {
//            persongemSkill(latido);
//            est.mudancaEstamina(latido.GetComponent<latidoSkill>().costEst);
//        }
//        if (Input.GetKeyDown(KeyCode.M))
//        {
//            GetComponent<MusicManager>().PlayMusic();
//        }
//        if (Input.GetKeyDown(KeyCode.N))
//        {
//            GetComponent<MusicManager>().StopMusic();
//        }   
//    }

//    public void tradeGun(ArmaOBJ gun)
//    {
//        gunCtrl = gun;
//    }

//    void persongemSkill(GameObject skill)
//    {
//        GameObject atk = Instantiate(skill, transform.position, Quaternion.identity);
//        atk.GetComponent<Rigidbody2D>().AddForce(direcao.normalized * forca);
//        atk.transform.rotation = Quaternion.Euler(0, 0, angulo);
//    }
//}
