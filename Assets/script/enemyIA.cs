using System.Collections.Generic;
using UnityEngine;

public class EnemyAI : MonoBehaviour
{

    public EnemyOBJ enemyOBJ;
    public Transform player;
    public float speed = 2f;
    public float updateRate = 0.5f;

    //private Pathfinding pathfinder;
    private List<Vector3> path;
    private int currentIndex = 0;


   
    void Start()
    {
        player = GameObject.FindWithTag("Player").transform;
        
        //pathfinder = FindObjectOfType<Pathfinding>();
        
    }

    void UpdatePath()
    {
        //if (player != null && pathfinder != null)
        {
           // path = pathfinder.FindPath(transform.position, player.position);
            currentIndex = 0;
        }
    }

    void Update()
    {
        if (path == null || currentIndex >= path.Count) return;

        Vector3 targetPos = path[currentIndex];
        transform.position = Vector3.MoveTowards(transform.position, targetPos, speed * Time.deltaTime);

        if (Vector3.Distance(transform.position, targetPos) < 0.1f)
            currentIndex++;
    }

    private void FixedUpdate()
    {
        
        
       
    }
}
