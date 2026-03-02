using UnityEngine;

public class VidaEnemigo : MonoBehaviour
{
    [SerializeField] private float vidaActual = 10f;

    // Esta función se activa automáticamente cuando algo choca con el enemigo
    private void OnCollisionEnter(Collision collision)
    {
        // Si lo que nos golpeó tiene el Tag "Bala"
        if (collision.gameObject.CompareTag("Bala"))
        {
            vidaActual -= 30f; // Restamos vida
            
            // Destruimos la bala para que no siga atravesando cosas
            Destroy(collision.gameObject);

            if (vidaActual <= 0)
            {
                Morir();
            }
        }
    }

    void Morir()
    {
        // Aquí podrías poner un efecto de explosión después
        Destroy(gameObject);
    }
}