using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class gunrotation : MonoBehaviour
{
    private Vector3 dir;
    private GameObject player;
    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player"); 
    }

    // Update is called once per frame
    void Update()
    {
        Vector3 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        dir = mousePos - transform.position;
        float angulo = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0, 0, angulo);

        transform.localScale = angulo > 90 || angulo < -90 ? new Vector3(1, -1, 1) : new Vector3(1, 1, 1);

        player.GetComponent<SpriteRenderer>().flipX = angulo > 90 || angulo < -90 ? true : false;
        player.GetComponent<SpriteRenderer>().sortingOrder = player.GetComponent<SpriteRenderer>().sortingOrder + 1;
    }
}
