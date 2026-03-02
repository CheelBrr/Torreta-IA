using UnityEngine;

public class GeneradorEnemigos : MonoBehaviour
{
    public GameObject enemigoPrefab; // Aquí arrastraremos el prefab azul
    public float tiempoEntreEnemigos = 3f; // Segundos entre cada uno
    public float rangoAleatorioX = 10f; // Para que no salgan todos en el mismo punto

    void Start()
    {
        // Llama a la función "CrearEnemigo" repetidamente
        InvokeRepeating("CrearEnemigo", 2f, tiempoEntreEnemigos);
    }

    void CrearEnemigo()
    {
        // Calcula una posición aleatoria para que sea más divertido
        Vector3 posicionAleatoria = transform.position + new Vector3(Random.Range(-rangoAleatorioX, rangoAleatorioX), 0, 0);
        
        // Crea el clon del enemigo
        Instantiate(enemigoPrefab, posicionAleatoria, Quaternion.identity);
    }
}