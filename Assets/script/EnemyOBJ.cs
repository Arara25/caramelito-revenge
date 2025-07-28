using UnityEngine;

[CreateAssetMenu(fileName = "inimigo", menuName = "Novo Inimigo")]
public class EnemyOBJ : ScriptableObject
{
    public Sprite aparencia;
    public float vida;
    public int dano;
    public Sprite mao;
    public bool atirador;
    public float velocidade;
}