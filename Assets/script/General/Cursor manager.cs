using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class Cursormanager : MonoBehaviour
{
    public Texture2D cursorTexture;
    public Vector2 cursorHotspotDefault = Vector2.zero;
    public Vector2 cursorHotspotMiddle;
    
    void Start()
    {
        cursorHotspotMiddle  = new Vector2(cursorTexture.width /1.2f, cursorTexture.height / 1.2f);
    }

    // Update is called once per frame
    void Update()
    {
        Cursor.SetCursor(cursorTexture, cursorHotspotMiddle, CursorMode.Auto);
        
    }
}
