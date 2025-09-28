using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PreventSpriteBleed : MonoBehaviour
{
    private Vector3 pos;

    private void LateUpdate()
    {
        pos = transform.position;
        transform.position = new Vector3(Mathf.Round(pos.x * 1000) / 1000,
                                     Mathf.Round(pos.y * 1000) / 1000,
                                     pos.z);
    }
}
