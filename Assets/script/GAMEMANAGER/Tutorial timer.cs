using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Tutorialtimer : MonoBehaviour
{
    private Animator anim;
    private float timer;
    void Start()
    {
        anim = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        timer -= Time.deltaTime;
        if (timer < -10)
        {
            anim.SetTrigger("TutorialFechado");
        }
    }
}
