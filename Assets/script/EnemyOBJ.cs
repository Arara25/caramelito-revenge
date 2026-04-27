using UnityEngine;

[CreateAssetMenu(fileName = "inimigo", menuName = "Novo Inimigo")]
public class EnemyOBJ : ScriptableObject
{
    public Sprite sprite;
    public float vida;
    public int dano;
    public Sprite mao;
    public bool atirador;
    public float velocidade;
    public Vector3 weaponPos;
    [Header("Dados para os atiradores")]
    public float rangeRadius;
    public float fireRate;
    public Vector3 barrelPos;

    public Sprite[] sprite_variation;
 

}