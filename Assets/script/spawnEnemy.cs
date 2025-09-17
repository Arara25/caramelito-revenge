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
    public gameManager gameManager;
    
    void Start()
    {
        StartCoroutine("startSpawn");
        gameManager.GetComponent<gameManager>();
       
    }

    // Update is called once per frame
    void Update()
    {
       
        
        CameraSize = new Vector3 (mainCam.aspect * mainCam.orthographicSize, mainCam.orthographicSize, 0);
        if (gameManager.timer < -120)
        {
            intervaloSpawn = 1f;
        }
    }

    void spawnInimigos()
    {

        Vector2 spawnPosi = RandomizeSpawn(RandomizeSide());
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

   public Vector2 RandomizeSpawn(string side)
    {

        Vector2 spawnLocation = Vector2.zero;
        Dictionary<string, Vector2> basePosition = new Dictionary<string, Vector2>();
        basePosition.Add("right", new Vector2(1,0));
        basePosition.Add("left", new Vector2(-1,0));
        basePosition.Add("up", new Vector2(0, 1));
        basePosition.Add("down", new Vector2(0, -1));
        Vector2 spawnSide = basePosition[side];
        Vector2 spawnOffset = spawnSide * 2;
        Vector2 pos = mainCam.transform.position;
        Vector3 spawnArea = (CameraSize * spawnSide) + pos + spawnOffset;
        if (spawnSide.x == 0) spawnLocation = new Vector2(spawnArea.x + Random.Range(-10f, 10f), spawnArea.y);
        if (spawnSide.y == 0) spawnLocation = new Vector2(spawnArea.x, spawnArea.y + Random.Range(-10f, 10f));
        return spawnLocation;

    }

    IEnumerator startSpawn()
    {
        yield return new WaitForSeconds(5f);
        spawnInimigos();
    }
}
