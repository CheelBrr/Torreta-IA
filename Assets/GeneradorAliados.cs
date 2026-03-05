using UnityEngine;

public class GeneradorAliados : MonoBehaviour
{
    public GameObject aliadoPrefab;
    public float tiempoEntreAliados = 5f;

    private BoxCollider areaSpawn;

    void Start()
    {
        areaSpawn = GetComponent<BoxCollider>();
        InvokeRepeating("CrearAliado", 2f, tiempoEntreAliados);
    }

    void CrearAliado()
    {
        Bounds bounds = areaSpawn.bounds;

        Vector3 posicionAleatoria = new Vector3(
            Random.Range(bounds.min.x, bounds.max.x),
            Random.Range(bounds.min.y, bounds.max.y),
            Random.Range(bounds.min.z, bounds.max.z)
        );

        Instantiate(aliadoPrefab, posicionAleatoria, Quaternion.identity);
    }
}