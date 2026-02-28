using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager instancia;
    public int puntos = 0;
    void Awake()
    {
        if (instancia == null)
        {
            instancia = this;
        }
    }

    public void sumarPuntos()
    {
        puntos += 1;
        Debug.Log(puntos);
    }
}
