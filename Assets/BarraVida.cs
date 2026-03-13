
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// BarraVida.cs — Barra de vida sobre la cabeza del enemigo (World Space Canvas)
/// ─────────────────────────────────────────────────────────────────────────────
/// SETUP:
/// 1. Crea un Canvas hijo del enemigo:
///       Enemigo → (hijo) Canvas  → (hijo) BgBarra → (hijo) RellenoVerde
/// 2. Canvas: Render Mode = World Space, ancho ~1, alto ~0.15
/// 3. BgBarra: Image color gris oscuro, ocupa todo el canvas
/// 4. RellenoVerde: Image color verde, ancho = 100%, alto = 100% (Pivot X = 0)
/// 5. Pon este script en el Canvas hijo del enemigo
/// 6. Arrastra "rellenoVerde" y "camara" en el Inspector
/// </summary>
public class BarraVida : MonoBehaviour
{
    [Header("Referencias UI")]
    public Image rellenoVerde;   // La imagen verde que se achica al recibir daño

    [Header("Posición")]
    public float alturaOffset = 2.2f;  // Cuánto sube sobre el enemigo

    private Camera    _cam;
    private Transform _enemigo;   // El padre (el enemigo)
    private float     _vidaMax;
    private float     _vidaActual;

    // ──────────────────────────────────────────────
    void Start()
    {
        _cam    = Camera.main;
        _enemigo = transform.parent; // El Canvas es hijo del enemigo

        // Leer vida máxima desde VidaEnemigo
        VidaEnemigo vida = _enemigo.GetComponent<VidaEnemigo>();
        if (vida != null)
        {
            _vidaMax    = vida.ObtenerVidaMaxima();
            _vidaActual = _vidaMax;
        }
        else
        {
            Debug.LogWarning($"[BarraVida] No se encontró VidaEnemigo en {_enemigo.name}");
            _vidaMax = _vidaActual = 100f;
        }

        ActualizarBarra();
    }

    void LateUpdate()
    {
        // Siempre mirar hacia la cámara (billboard)
        if (_cam != null)
            transform.rotation = Quaternion.LookRotation(transform.position - _cam.transform.position);

        // Seguir al enemigo con offset de altura
        if (_enemigo != null)
            transform.position = _enemigo.position + Vector3.up * alturaOffset;
    }

    // ──────────────────────────────────────────────
    //  API pública — llamada desde VidaEnemigo
    // ──────────────────────────────────────────────

    /// Actualiza la barra con la vida actual del enemigo
    public void ActualizarVida(float vidaActual, float vidaMaxima)
    {
        _vidaActual = vidaActual;
        _vidaMax    = vidaMaxima;
        ActualizarBarra();
    }

    // ──────────────────────────────────────────────
    //  PRIVADO
    // ──────────────────────────────────────────────

    void ActualizarBarra()
    {
        if (rellenoVerde == null) return;

        float porcentaje = Mathf.Clamp01(_vidaActual / _vidaMax);
        rellenoVerde.fillAmount = porcentaje;

        // Verde cuando está sano, rojo cuando está bajo
        rellenoVerde.color = Color.Lerp(Color.red, Color.green, porcentaje);
    }
}