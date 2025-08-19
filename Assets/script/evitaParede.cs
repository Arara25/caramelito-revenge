using UnityEngine;

public class evitaParede : MonoBehaviour
{
    public float moveSpeed = 3f;
    public float rotateSpeed = 200f;
    public float rayDistance = 2f;
    public LayerMask wallLayer;

    void Update()
    {
        // Lança um Raycast à frente
        if (Physics.Raycast(transform.position, transform.forward, out RaycastHit hit, rayDistance, wallLayer))
        {
            // Se colidir com uma parede, gira aleatoriamente
            float randomDirection = Random.Range(-1f, 1f);
            transform.Rotate(Vector3.up, randomDirection * rotateSpeed * Time.deltaTime);
        }
        else
        {
            // Move para frente
            transform.Translate(Vector3.forward * moveSpeed * Time.deltaTime);
        }
    }

    // Visualização no Editor
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawRay(transform.position, transform.forward * rayDistance);
    }
}
