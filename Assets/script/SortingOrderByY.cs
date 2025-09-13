using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SortingOrderByY : MonoBehaviour
{
    // Start is called before the first frame update
    public SpriteRenderer spriteRenderer;
    
    public int offset = -10;
    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    // Update is called once per frame
    void Update()
    {
        //definindo a Sorting Order do sprite renderer de acordo com a posição Y no mapa
        spriteRenderer.sortingOrder = Mathf.RoundToInt(transform.position.y) * offset;
    }
}
