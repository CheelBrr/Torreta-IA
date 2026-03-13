using UnityEngine;

/// <summary>
/// VidaEnemigo.cs — Actualizado para notificar a BarraVida al recibir daño.
/// Todo lo demás es igual que antes.
/// </summary>
public class VidaEnemigoRandom : MonoBehaviour
{
    private float vidaMaxima = 0f;
    private float vidaActual = 0f;

    private BarraVida _barraVida;

    void Awake()
    {
        vidaMaxima = Random.Range(25f, 50f);
        vidaActual = vidaMaxima;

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

    public float ObtenerVidaMaxima()  => vidaMaxima;
    public float ObtenerVidaActual()  => vidaActual;
}