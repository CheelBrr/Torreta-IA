using UnityEngine;

public class VidaEnemigo : MonoBehaviour
{
    [SerializeField] private float vidaActual = 10f;

    void Start()
    {
        // Verificamos que el enemigo tiene bien configurado su Tag
        Debug.Log($"[VidaEnemigo] Enemigo creado. Tag: {gameObject.tag}");
    }

    // Probamos AMBOS métodos a la vez para ver cuál responde
    private void OnCollisionEnter(Collision collision)
    {
        Debug.Log($"[COLLISION] Me golpeó: {collision.gameObject.name} | Tag: {collision.gameObject.tag}");
        ProcesarGolpe(collision.gameObject);
    }

    private void OnTriggerEnter(Collider other)
    {
        Debug.Log($"[TRIGGER] Me tocó: {other.gameObject.name} | Tag: {other.gameObject.tag}");
        ProcesarGolpe(other.gameObject);
    }

    private void ProcesarGolpe(GameObject objetoQueGolpeo)
    {
        if (objetoQueGolpeo.CompareTag("Bala"))
        {
            Debug.Log("[VidaEnemigo] ¡Bala detectada! Restando vida...");
            vidaActual -= 30f;
            Destroy(objetoQueGolpeo);

            if (vidaActual <= 0)
            {
                Morir();
            }
        }
        else
        {
            Debug.Log($"[VidaEnemigo] Ignorado, el tag era: '{objetoQueGolpeo.tag}' (se esperaba 'Bala')");
        }
    }

    void Morir()
    {
        Debug.Log("[VidaEnemigo] ¡Enemigo muerto!");
        Destroy(gameObject);
    }
}