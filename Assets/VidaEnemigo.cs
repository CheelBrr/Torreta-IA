using UnityEngine;

/// <summary>
/// VidaEnemigo.cs — Actualizado para notificar a BarraVida al recibir daño.
/// Todo lo demás es igual que antes.
/// </summary>
public class VidaEnemigo : MonoBehaviour
{
    [SerializeField] private float vidaMaxima = 10f;
    [SerializeField] private float vidaActual = 10f;

    private BarraVida _barraVida;

    void Awake()
    {
        vidaActual = vidaMaxima;

        // Buscar la barra de vida en los hijos (el Canvas)
        _barraVida = GetComponentInChildren<BarraVida>();
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Bala"))
        {
            vidaActual -= 30f;
            Destroy(collision.gameObject);

            // ── Notificar a la barra de vida ──
            if (_barraVida != null)
                _barraVida.ActualizarVida(vidaActual, vidaMaxima);

            if (vidaActual <= 0)
                Morir();
        }
    }

    void Morir()
    {
        Destroy(gameObject);
    }

    /// Permite que BarraVida y Rotacion.cs lean la vida máxima
    public float ObtenerVidaMaxima()  => vidaMaxima;
    public float ObtenerVidaActual()  => vidaActual;
}