using UnityEngine;

public class Node
{
    public Vector2Int position;
    public bool walkable;
    public Node parent;
    public float gCost; // custo desde o início
    public float hCost; // custo até o fim
    public float fCost => gCost + hCost;

    public Node(Vector2Int pos, bool isWalkable)
    {
        position = pos;
        walkable = isWalkable;
    }
}
