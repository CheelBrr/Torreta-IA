using UnityEngine;

public class GeneradorEnemigos : MonoBehaviour
{
    public GameObject enemigoPrefab;
    public float tiempoEntreEnemigos = 3f;

    private BoxCollider areaSpawn;

    void Start()
    {
        areaSpawn = GetComponent<BoxCollider>();

        if (areaSpawn == null)
            Debug.LogError("No hay BoxCollider en SpawnArea!");

        if (enemigoPrefab == null)
            Debug.LogError("No hay prefab asignado!");

        InvokeRepeating("CrearEnemigo", 2f, tiempoEntreEnemigos);
    }

    void CrearEnemigo()
    {
        Bounds bounds = areaSpawn.bounds;
        Vector3 posicionAleatoria = new Vector3(
            Random.Range(bounds.min.x, bounds.max.x),
            Random.Range(bounds.min.y, bounds.max.y),
            Random.Range(bounds.min.z, bounds.max.z)
        );

        Instantiate(enemigoPrefab, posicionAleatoria, Quaternion.identity);
    }
}