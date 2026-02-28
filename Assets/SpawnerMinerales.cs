using UnityEngine;

public class SpawnerMinerales : MonoBehaviour
{
    public GameObject mineralPrefab;
    public float tiempoEntreSpawn = 1f;
    public float rangoX = 8f;

    void Start()
    {
        InvokeRepeating("SpawnMineral", 1f, tiempoEntreSpawn);
    }

    void SpawnMineral()
    {
        Vector3 posicionSpawn = new Vector3(
            Random.Range(-rangoX, rangoX),
            transform.position.y,
            0f
        );

        Instantiate(mineralPrefab, posicionSpawn, Quaternion.identity);
    }
}
