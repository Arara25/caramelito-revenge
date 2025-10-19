using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SortingOrderByY : MonoBehaviour
{
    // Start is called before the first frame update
    public SpriteRenderer spriteRenderer;
    private bool OnHUB;

    public int offset = -10;
    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        OnHUB = SceneManager.GetActiveScene().name.Equals("HUB") ? true : false;
        this.enabled = OnHUB;
    }

    // Update is called once per frame
    void Update()
    {
        //definindo a Sorting Order do sprite renderer de acordo com a posição Y no mapa
        spriteRenderer.sortingOrder = Mathf.RoundToInt(transform.position.y) * offset;
    }
}
