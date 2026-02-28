using UnityEngine;

public class Mineral : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Si toca al jugador
        if (collision.CompareTag("Player"))
        {
            GameManager.instancia.sumarPuntos();
            Destroy(gameObject);
        }

        // Si toca el suelo
        if (collision.CompareTag("Suelo"))
        {
            Destroy(gameObject);
        }
    }
}