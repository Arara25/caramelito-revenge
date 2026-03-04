using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Latido : MonoBehaviour
{
    public Rigidbody2D rb;
    public float forca;
    public Vector2 direction;


    private float lifeTime = 5;
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.AddForce(direction * forca);
    }

    // Update is called once per frame
    void Update()
    {

        lifeTime -= Time.deltaTime;

        if (lifeTime < 0) Destroy(gameObject);

    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        Enemy enemyScript = collision.gameObject.GetComponent<Enemy>();
        if (enemyScript != null)
        {
            enemyScript.slowDown(5, .5f);
        }
    }
}
