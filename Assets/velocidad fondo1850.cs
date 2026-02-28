using UnityEngine;

public class FondoMovimiento : MonoBehaviour
{
    [Header("Configuración Parallax")]
    [SerializeField] private Vector2 velocidadMovimiento = new Vector2(0.1f, 0f);

    private Material material;
    public Rigidbody2D jugadorRB;
    private Vector2 offset;

    private void Awake()
    {
        material = GetComponent<SpriteRenderer>().material;
    }

    private void Update()
    {
        if (jugadorRB == null) return;

        // Movimiento basado en velocidad del jugador
        offset.x = jugadorRB.linearVelocity.x * velocidadMovimiento.x * Time.deltaTime;
        offset.y = jugadorRB.linearVelocity.y * velocidadMovimiento.y * Time.deltaTime;

        material.mainTextureOffset += offset;
    }
}