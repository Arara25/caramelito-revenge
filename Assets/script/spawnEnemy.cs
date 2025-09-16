using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using UnityEngine;

public class spawnEnemy : MonoBehaviour
{
    public GameObject enemy;
    public List<EnemyOBJ> enemies = new List<EnemyOBJ>();
    public float intervaloSpawn;
    public float rangeSpawnX;
    public float rangeSpawnY;
    public string[] sides;
    public Camera mainCam;
    public Vector2 CameraSize;
    
    
    void Start()
    {
        spawnInimigos();
        sides = new string[] { "left, right, up, down" };
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.P)){
            spawnInimigos();
        }
        
        CameraSize = new Vector2 (mainCam.aspect * mainCam.orthographicSize, mainCam.orthographicSize);
        
    }

    void spawnInimigos()
    {

        float posiY = Random.Range(-rangeSpawnY,rangeSpawnY);
        float posiX = Random.Range(-rangeSpawnX, rangeSpawnX);
        Vector3 spawnPosi = new Vector3(posiX, posiY, 0);
        int enemyV = Random.Range(0, enemies.Count);

        GameObject inimigo = Instantiate(enemy, spawnPosi, Quaternion.identity);
        inimigo.GetComponent<Enemy>().enemyOBJ = enemies[enemyV];
        inimigo.GetComponent<EnemyAI>().enemyOBJ = enemies[enemyV];

        Invoke("spawnInimigos", intervaloSpawn);
    }

   public string RandomizeSide()
    {
        int sideIndex = Random.Range(0, sides.Length-1);
        string sideChosen = sides[sideIndex];
        return sideChosen;

    }
}
