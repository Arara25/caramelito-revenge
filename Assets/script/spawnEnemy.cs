using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class spawnEnemy : MonoBehaviour
{
    public GameObject enemy;
    public List<EnemyOBJ> enemies = new List<EnemyOBJ>();
    public float intervaloSpawn;
    public float rangeSpawnX;
    public float rangeSpawnY;
    void Start()
    {
        spawnInimigos();
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.P)){
            spawnInimigos();
        }
    }

    void spawnInimigos()
    {
        float posiY = Random.Range(-rangeSpawnY,rangeSpawnY);
        float posiX = Random.Range(-rangeSpawnX, rangeSpawnX);
        Vector3 spawnPosi = new Vector3(posiX, posiY, 0);
        int enemyV = Random.Range(0, enemies.Count);

        GameObject inimigo = Instantiate(enemy, spawnPosi, Quaternion.identity);
        inimigo.GetComponent<Enemy>().enemyOBJ = enemies[enemyV];

        Invoke("spawnInimigos", intervaloSpawn);
    }
}
