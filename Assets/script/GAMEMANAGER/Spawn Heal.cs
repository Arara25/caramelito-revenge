using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class SpawnHeal : MonoBehaviour
{
    private spawnEnemy spawnEnemyScript;

    public Vector3 spawnPoint;
    public GameObject healObject;
    public float spawnSpeed;
    public float spawnTime;
    void Start()
    {
        spawnEnemyScript = GetComponent<spawnEnemy>();
        
    }

    // Update is called once per frame
    void Update()
    {
        spawnSpeed += Time.deltaTime;
        if (spawnTime > spawnSpeed)
        {
            SpawnHealObject();
            spawnTime = 0;
        }
        if (Input.GetKeyDown(KeyCode.G)) SpawnHealObject();
    }

    public void SpawnHealObject()
    {
        spawnPoint = spawnEnemyScript.RandomizeSpawn(spawnEnemyScript.RandomizeSide());
        Instantiate(healObject, spawnPoint, Quaternion.identity);
    }
}

