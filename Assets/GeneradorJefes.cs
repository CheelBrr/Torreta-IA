using UnityEngine;

public class GeneradorJefes : MonoBehaviour
{
    public GameObject jefePrefab;
    public float tiempoEntreJefes = 3f;

    private BoxCollider areaSpawn;

    void Start()
    {
        areaSpawn = GetComponent<BoxCollider>();

        if (areaSpawn == null)
            Debug.LogError("No hay BoxCollider en SpawnArea!");

        if (jefePrefab == null)
            Debug.LogError("No hay prefab asignado!");

        InvokeRepeating("CrearJefe", 2f, tiempoEntreJefes);
    }

    void CrearJefe()
    {
        Bounds bounds = areaSpawn.bounds;
        Vector3 posicionAleatoria = new Vector3(
            Random.Range(bounds.min.x, bounds.max.x),
            Random.Range(bounds.min.y, bounds.max.y),
            Random.Range(bounds.min.z, bounds.max.z)
        );

        Instantiate(jefePrefab, posicionAleatoria, Quaternion.identity);
    }
}