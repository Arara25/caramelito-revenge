using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using UnityEngine;
using UnityEngine.UI;



public class spawnEnemy : MonoBehaviour
{
    public GameObject enemy;
   
    public GameObject boss;
    public GameObject bossArena;
    public GameObject bossSpawnMark;
    public Text bossWarning;
    public bool bossSpawnFlag;
    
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
        bossSpawnFlag = false;
       
    }

    // Update is called once per frame
    void Update()
    {
      
        CameraSize = new Vector3 (mainCam.aspect * mainCam.orthographicSize, mainCam.orthographicSize, 0);

        if (gameManager.timer <= 0 && !bossSpawnFlag)
        {
            bossSpawnFlag = true;
            goToBossArena();
        }
    }

    void spawnInimigos()
    {
        
        Vector2 spawnPosi = RandomizeSpawn(RandomizeSide());
        int enemyV = Random.Range(0, enemies.Count);

        GameObject inimigo = Instantiate(enemy, spawnPosi, Quaternion.identity);
        inimigo.GetComponent<Enemy>().enemyOBJ = enemies[enemyV];
        inimigo.GetComponent<EnemyAI>().enemyOBJ = enemies[enemyV];

    

        if (gameManager.timer >= 3) StartCoroutine("startSpawn");
    }

    void goToBossArena()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        
        bossArena.SetActive(true);

        
        GameObject[] enemies = GameObject.FindGameObjectsWithTag("enemy");
        foreach(GameObject enemy in enemies)
        {
            Destroy(enemy);
        }

        player.transform.position = bossArena.transform.position;
        bossWarning.gameObject.SetActive(true);
        StartCoroutine(SpawnBoss(bossSpawnMark.transform.position, boss));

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
        yield return new WaitForSeconds(intervaloSpawn);
        spawnInimigos();
    }
    
    IEnumerator SpawnBoss(Vector3 spawnLoc, GameObject bossObj)
    {

        yield return new WaitForSeconds(1.5f);
        bossWarning.gameObject.SetActive(false);
        yield return new WaitForSeconds(2f);
        Instantiate(bossObj, spawnLoc, Quaternion.identity);
        bossSpawnMark.SetActive(false);

    }
}
