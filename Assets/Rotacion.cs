using UnityEngine;

/// <summary>
/// Rotacion.cs — Torreta con IA inteligente
/// ─────────────────────────────────────────
/// FSM: Idle → Searching → Tracking → Firing → Cooldown
/// • Prioriza enemigos cercanos con más vida (más peligrosos)
/// • Nunca dispara si hay un Aliado en medio (tu lógica original)
/// • Comparte objetivos con torretas aliadas cercanas
/// • Compatible con VidaEnemigo, BalaColision, GeneradorEnemigos
/// </summary>
public class Rotacion : MonoBehaviour
{
    // ══════════════════════════════════════════════
    //  ESTADOS
    // ══════════════════════════════════════════════
    public enum Estado { Idle, Searching, Tracking, Firing, Cooldown }

    // ══════════════════════════════════════════════
    //  INSPECTOR — mismos campos que antes
    // ══════════════════════════════════════════════
    [Header("Configuracion de IA")]
    public float rangoDeteccion = 50f;

    [Header("Configuracion de Disparo")]
    public GameObject balaPrefab;
    public Transform  puntoDisparo;
    public float      fuerzaBala = 500f;

    [Tooltip("Balas por segundo")]
    [Range(1f, 10f)]
    public float balasPerSegundo = 5f;

    [Header("Precision")]
    public float velocidadBala       = 200f;
    public float distanciaPrediccion = 15f;
    public float anguloDisparo       = 20f;

    [Header("FSM — Tiempos")]
    public float tiempoIdleAntesDeBarrer = 3f;
    public float tiempoCooldown          = 1.5f;

    [Header("Trabajo en Equipo")]
    public float  radioCompartirInfo = 60f;
    public string tagTorretas        = "Torreta"; // pon este Tag a tus torretas en Unity

    [Header("Debug")]
    public bool mostrarGizmos = true;

    // ══════════════════════════════════════════════
    //  VARIABLES INTERNAS
    // ══════════════════════════════════════════════
    private Estado    _estado   = Estado.Idle;
    private Transform _target;
    private Rigidbody _targetRb;

    private float _timerIdle     = 0f;
    private float _timerCooldown = 0f;
    private float _tiempoSiguienteDisparo;

    // Barrido (Searching)
    private float      _anguloBarrido = 0f;
    private int        _dirBarrido    = 1;
    private Quaternion _rotacionBase;

    // Info compartida por aliada
    private Transform _objetivoCompartido;
    private float     _timerCompartido = 0f;
    private const float DURACION_COMPARTIDO = 6f;

    // ══════════════════════════════════════════════
    //  UNITY LIFECYCLE
    // ══════════════════════════════════════════════
    void Start()
    {
        _rotacionBase = transform.rotation;
        CambiarEstado(Estado.Idle);
    }

    void Update()
    {
        // Countdown de objetivo compartido
        if (_objetivoCompartido != null)
        {
            _timerCompartido -= Time.deltaTime;
            if (_timerCompartido <= 0f) _objetivoCompartido = null;
        }

        switch (_estado)
        {
            case Estado.Idle:      FSM_Idle();      break;
            case Estado.Searching: FSM_Searching(); break;
            case Estado.Tracking:  FSM_Tracking();  break;
            case Estado.Firing:    FSM_Firing();    break;
            case Estado.Cooldown:  FSM_Cooldown();  break;
        }
    }

    // ══════════════════════════════════════════════
    //  MÁQUINA DE ESTADOS
    // ══════════════════════════════════════════════

    void FSM_Idle()
    {
        _timerIdle += Time.deltaTime;

        Transform enemigo = EncontrarMejorObjetivo();
        if (enemigo != null) { AsignarObjetivo(enemigo); CambiarEstado(Estado.Tracking); return; }

        // Usar objetivo que nos pasó una aliada
        if (_objetivoCompartido != null)
        {
            AsignarObjetivo(_objetivoCompartido);
            CambiarEstado(Estado.Tracking);
            return;
        }

        if (_timerIdle >= tiempoIdleAntesDeBarrer)
            CambiarEstado(Estado.Searching);
    }

    void FSM_Searching()
    {
        // Barrido suave de ±60 grados
        _anguloBarrido += 40f * _dirBarrido * Time.deltaTime;
        if (Mathf.Abs(_anguloBarrido) > 60f) _dirBarrido *= -1;

        transform.rotation = Quaternion.Lerp(
            transform.rotation,
            _rotacionBase * Quaternion.Euler(0, _anguloBarrido, 0),
            Time.deltaTime * 3f
        );

        Transform enemigo = EncontrarMejorObjetivo();
        if (enemigo != null) { AsignarObjetivo(enemigo); CambiarEstado(Estado.Tracking); return; }

        if (_objetivoCompartido != null)
        {
            AsignarObjetivo(_objetivoCompartido);
            CambiarEstado(Estado.Tracking);
        }
    }

    void FSM_Tracking()
    {
        if (!ObjetivoValido()) { CambiarEstado(Estado.Searching); return; }

        // Apuntar (tu lógica original)
        Vector3 puntoObjetivo = PredecirPosicionEnemigo();
        Vector3 direccion     = puntoObjetivo - transform.position;
        if (direccion != Vector3.zero)
            transform.rotation = Quaternion.LookRotation(direccion);

        float angulo = Vector3.Angle(transform.forward, _target.position - transform.position);
        if (angulo < anguloDisparo && Time.time >= _tiempoSiguienteDisparo)
            if (!HayAliadoEnMedio()) CambiarEstado(Estado.Firing);

        // Cambiar a objetivo más cercano si aparece uno 25% más cerca
        Transform mejor = EncontrarMejorObjetivo();
        if (mejor != null && mejor != _target)
        {
            float dActual = Vector3.Distance(transform.position, _target.position);
            float dNuevo  = Vector3.Distance(transform.position, mejor.position);
            if (dNuevo < dActual * 0.75f) AsignarObjetivo(mejor);
        }
    }

    void FSM_Firing()
    {
        if (!ObjetivoValido()) { CambiarEstado(Estado.Searching); return; }

        // Seguir apuntando mientras dispara
        Vector3 dir = PredecirPosicionEnemigo() - transform.position;
        if (dir != Vector3.zero) transform.rotation = Quaternion.LookRotation(dir);

        float angulo = Vector3.Angle(transform.forward, _target.position - transform.position);

        if (angulo < anguloDisparo && Time.time >= _tiempoSiguienteDisparo)
        {
            if (!HayAliadoEnMedio())
            {
                Disparar();
                _tiempoSiguienteDisparo = Time.time + (1f / balasPerSegundo);
                CambiarEstado(Estado.Cooldown);
            }
        }
        else
        {
            CambiarEstado(Estado.Tracking); // desalineado → reagrupar
        }
    }

    void FSM_Cooldown()
    {
        _timerCooldown += Time.deltaTime;

        // Seguir apuntando durante la recarga
        if (_target != null)
        {
            Vector3 dir = PredecirPosicionEnemigo() - transform.position;
            if (dir != Vector3.zero) transform.rotation = Quaternion.LookRotation(dir);
        }

        if (_timerCooldown >= tiempoCooldown)
        {
            _timerCooldown = 0f;
            CambiarEstado(ObjetivoValido() ? Estado.Tracking : Estado.Searching);
        }
    }

    // ══════════════════════════════════════════════
    //  DETECCIÓN Y PRIORIZACIÓN
    // ══════════════════════════════════════════════

    /// Score = distancia − (vidaNormalizada × 3)
    /// Menor score = mayor prioridad → prefiere enemigos cercanos con mucha vida
    Transform EncontrarMejorObjetivo()
    {
        GameObject[] enemigos   = GameObject.FindGameObjectsWithTag("Enemy");
        Transform    mejorTarget = null;
        float        mejorScore  = Mathf.Infinity;

        foreach (GameObject e in enemigos)
        {
            float distancia = Vector3.Distance(transform.position, e.transform.position);
            if (distancia > rangoDeteccion) continue;

            // Línea de visión (tu raycast original)
            Vector3 direccion = e.transform.position - transform.position;
            if (Physics.Raycast(transform.position, direccion.normalized, out RaycastHit hit, distancia))
                if (hit.transform.gameObject != e) continue;

            // Leer vida desde VidaEnemigo (tu componente)
            float vidaNorm = ObtenerVidaNormalizada(e);
            float score    = distancia - (vidaNorm * 3f);

            if (score < mejorScore)
            {
                mejorScore  = score;
                mejorTarget = e.transform;
            }
        }

        if (mejorTarget != null)
            CompartirObjetivoConAliadas(mejorTarget);

        return mejorTarget;
    }

    /// Lee vidaActual de VidaEnemigo mediante reflection (campo privado).
    /// Si prefieres, haz vidaActual public en VidaEnemigo y simplifica esto.
    float ObtenerVidaNormalizada(GameObject enemigo)
    {
        VidaEnemigo vida = enemigo.GetComponent<VidaEnemigo>();
        if (vida != null)
        {
            // vidaActual es SerializeField (privado), lo leemos por reflection
            var campo = typeof(VidaEnemigo).GetField(
                "vidaActual",
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance
            );
            if (campo != null)
            {
                float v = (float)campo.GetValue(vida);
                return Mathf.Clamp01(v / 100f) * 10f; // normalizado 0-10
            }
        }
        return 5f; // neutro si no se puede leer
    }

    /// Nunca dispara si un Aliado está en la trayectoria
    bool HayAliadoEnMedio()
    {
        if (_target == null || puntoDisparo == null) return false;
 
        Vector3 direccion = _target.position - puntoDisparo.position;
        float   distancia = direccion.magnitude;
 
        RaycastHit[] golpes = Physics.SphereCastAll(
            puntoDisparo.position,
            1f,                        // radio de la esfera
            direccion.normalized,
            distancia
        );
 
        foreach (RaycastHit golpe in golpes)
        {
            if (golpe.collider.CompareTag("Aliado"))
                return true;
        }
 
        GameObject[] aliados = GameObject.FindGameObjectsWithTag("Aliado");
        foreach (GameObject aliado in aliados)
        {

            Vector3 toAliado = aliado.transform.position - puntoDisparo.position;
            float   proyeccion = Vector3.Dot(toAliado, direccion.normalized);
 
            if (proyeccion < 0f || proyeccion > distancia) continue;
 
            Vector3 puntoMasCercano = puntoDisparo.position + direccion.normalized * proyeccion;
            float   distanciaLinea  = Vector3.Distance(aliado.transform.position, puntoMasCercano);
 
            if (distanciaLinea < 2f) // 2 metros de margen
                return true;
        }
 
        return false;
    }

    /// Predicción de posición futura del enemigo usando su Rigidbody.linearVelocity
    Vector3 PredecirPosicionEnemigo()
    {
        if (_target == null)   return transform.position + transform.forward * 5f;
        if (_targetRb == null) return _target.position;

        float distancia = Vector3.Distance(puntoDisparo.position, _target.position);
        if (distancia < distanciaPrediccion) return _target.position;

        float tiempoVuelo = distancia / velocidadBala;
        return _target.position + _targetRb.linearVelocity * tiempoVuelo * 0.5f;
    }

    /// Instancia la bala y le aplica fuerza (igual que antes)
    void Disparar()
    {
        if (balaPrefab == null || puntoDisparo == null) return;

        GameObject clonBala = Instantiate(balaPrefab, puntoDisparo.position, puntoDisparo.rotation);
        Rigidbody  rb       = clonBala.GetComponent<Rigidbody>();
        if (rb != null) rb.AddForce(puntoDisparo.forward * fuerzaBala, ForceMode.Impulse);
        Destroy(clonBala, 3f);

        Debug.Log($"[{gameObject.name}] DISPARO → {_target?.name} | Estado: {_estado}");
    }

    // ══════════════════════════════════════════════
    //  COMUNICACIÓN ENTRE TORRETAS
    // ══════════════════════════════════════════════

    void CompartirObjetivoConAliadas(Transform objetivo)
    {
        GameObject[] torretas = GameObject.FindGameObjectsWithTag(tagTorretas);
        foreach (GameObject t in torretas)
        {
            if (t == gameObject) continue;
            if (Vector3.Distance(transform.position, t.transform.position) > radioCompartirInfo) continue;

            Rotacion aliada = t.GetComponent<Rotacion>();
            if (aliada != null) aliada.RecibirObjetivoCompartido(objetivo);
        }
    }

    /// Llamado por una torreta aliada — acepta info solo si estamos desocupados
    public void RecibirObjetivoCompartido(Transform objetivo)
    {
        if (_estado == Estado.Idle || _estado == Estado.Searching)
        {
            _objetivoCompartido = objetivo;
            _timerCompartido    = DURACION_COMPARTIDO;
            Debug.Log($"[{gameObject.name}] Objetivo recibido de aliada → {objetivo.name}");
        }
    }

    // ══════════════════════════════════════════════
    //  UTILIDADES
    // ══════════════════════════════════════════════

    void CambiarEstado(Estado nuevo)
    {
        if (_estado == nuevo) return;
        Debug.Log($"[{gameObject.name}] {_estado} → {nuevo}");
        _estado = nuevo;
        if (nuevo == Estado.Idle)     _timerIdle     = 0f;
        if (nuevo == Estado.Cooldown) _timerCooldown = 0f;
    }

    void AsignarObjetivo(Transform t)
    {
        _target   = t;
        _targetRb = t != null ? t.GetComponent<Rigidbody>() : null;
    }

    bool ObjetivoValido()
    {
        if (_target == null) return false;
        if (Vector3.Distance(transform.position, _target.position) > rangoDeteccion * 1.2f)
        {
            AsignarObjetivo(null);
            return false;
        }
        return true;
    }

    // ══════════════════════════════════════════════
    //  GIZMOS 
    // ══════════════════════════════════════════════
    void OnDrawGizmosSelected()
    {
        if (!mostrarGizmos) return;

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, rangoDeteccion);

        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, distanciaPrediccion);

        Gizmos.color = Color.blue;
        Gizmos.DrawWireSphere(transform.position, radioCompartirInfo);

#if UNITY_EDITOR
        UnityEditor.Handles.Label(
            transform.position + Vector3.up * 3f,
            $"[{gameObject.name}]  {_estado}");
#endif

        if (_target != null && Application.isPlaying)
        {
            Gizmos.color = Color.green;
            Gizmos.DrawLine(transform.position, _target.position);

            Gizmos.color = Color.yellow;
            Vector3 predicho = PredecirPosicionEnemigo();
            Gizmos.DrawLine(puntoDisparo.position, predicho);
            Gizmos.DrawWireSphere(predicho, 0.3f);

            if (HayAliadoEnMedio())
            {
                Gizmos.color = Color.red;
                Gizmos.DrawLine(puntoDisparo.position, _target.position);
            }
        }

        if (_objetivoCompartido != null && Application.isPlaying)
        {
            Gizmos.color = Color.magenta;
            Gizmos.DrawLine(transform.position, _objetivoCompartido.position);
            Gizmos.DrawWireSphere(_objetivoCompartido.position, 0.5f);
        }
    }
}