using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "arma", menuName = "Nova arma")]
public class ArmaOBJ : ScriptableObject
{
    public Sprite armaSprite;
    public string nome;
    public float skillCost;
    public int dano;
    public bool auto;
    public int numProjeteis;
    public float fireRate;
    public AudioClip shotAudio;
    public AudioClip switchSound;
    public Vector3 gunPosition;
    public Vector3 barrelPosition;
    public bool melee;
}
