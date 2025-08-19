using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class AgentAI : MonoBehaviour
{
    public Transform target;             // player ou ponto fixo
    public float speed = 2.0f;
    public float repathInterval = 0.5f;  // quanto tempo entre pedidos (manager também faz cooldown)
    public float reachThreshold = 0.25f;

    private List<Vector3> path = null;
    private int pathIndex = 0;
    private float nextRequest = 0f;

    private void Start()
    {
        target = GameObject.FindWithTag("Player").transform;
    }

    void FixedUpdate()
    {
       
        if (target == null) return;

        if (Time.time >= nextRequest)
        {
            RequestPathToTarget();
            nextRequest = Time.time + repathInterval;
        }

        FollowPath();
    }

    private void RequestPathToTarget()
    {
        if (PathfindingManager.Instance == null) return;
        PathfindingManager.Instance.RequestPath(transform.position, target.position, OnPathReceived, requesterId: GetInstanceID());
    }

    private void OnPathReceived(List<Vector3> newPath)
    {
        if (newPath == null || newPath.Count == 0)
        {
            // sem caminho
            path = null;
            pathIndex = 0;
            return;
        }

        // converter Z para 0 caso necessário
        for (int i = 0; i < newPath.Count; i++) newPath[i] = new Vector3(newPath[i].x, newPath[i].y, 0f);

        path = newPath;
        pathIndex = 0;
    }

    private void FollowPath()
    {
        if (path == null || pathIndex >= path.Count) return;

        Vector3 targetPos = path[pathIndex];
        Vector3 dir = (targetPos - transform.position);
        dir.z = 0;
        float dist = dir.magnitude;
        if (dist < reachThreshold)
        {
            pathIndex++;
            return;
        }

        Vector3 move = dir.normalized * speed * Time.deltaTime;
        if (move.magnitude > dist) move = dir;
        transform.position += move;
    }
}
