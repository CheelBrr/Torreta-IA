using UnityEngine;

public class GeneradorAliados : MonoBehaviour
{
    public GameObject aliadoPrefab;
    public float tiempoEntreAliados = 5f;
    public float rangoAleatorioX = 10f;

    void Start()
    {
        InvokeRepeating("CrearAliado", 2f, tiempoEntreAliados);
    }

    void CrearAliado()
    {
        Vector3 posicionAleatoria = transform.position + new Vector3(
            Random.Range(-rangoAleatorioX, rangoAleatorioX), 0, 0);

        Instantiate(aliadoPrefab, posicionAleatoria, Quaternion.identity);
    }
}