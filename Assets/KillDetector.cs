using UnityEngine;

/// <summary>
/// KillDetector.cs — Ponlo en el prefab del enemigo junto a VidaEnemigo.
/// Detecta cuando el enemigo es destruido y registra el kill
/// en la torreta más cercana automáticamente.
/// No modifica VidaEnemigo.
/// </summary>
public class KillDetector : MonoBehaviour
{
    void OnDestroy()
    {
        // Evitar que se ejecute al cerrar el juego
        if (!Application.isPlaying) return;

        // Buscar la torreta más cercana y registrar el kill
        TurretStats[] torretas = FindObjectsOfType<TurretStats>();
        TurretStats torretaMasCercana = null;
        float distMin = Mathf.Infinity;

        foreach (TurretStats t in torretas)
        {
            float dist = Vector3.Distance(transform.position, t.transform.position);
            if (dist < distMin)
            {
                distMin = dist;
                torretaMasCercana = t;
            }
        }

        if (torretaMasCercana != null)
            torretaMasCercana.RegistrarKill();
    }
}