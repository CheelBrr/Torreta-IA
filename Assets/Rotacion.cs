using UnityEngine;

public class Rotacion : MonoBehaviour
{
    [Header("Configuracion de IA")]
    public float rangoDeteccion = 50f;

    private Transform _target;
    private Rigidbody _targetRb;

    [Header("Configuracion de Disparo")]
    public GameObject balaPrefab;
    public Transform puntoDisparo;
    public float fuerzaBala = 500f;

    [Tooltip("Balas por segundo")]
    [Range(1f, 10f)]
    public float balasPerSegundo = 5f;

    [Header("Precision")]
    public float velocidadBala = 200f;
    public float distanciaPrediccion = 15f;
    public float anguloDisparo = 20f;

    private float tiempoSiguienteDisparo;

    void Update()
    {
        EncontrarObjetivoCercano();

        if (_target != null)
        {
            Vector3 puntoObjetivo = PredecirPosicionEnemigo();

            Vector3 direccion = puntoObjetivo - transform.position;
            if (direccion != Vector3.zero)
                transform.rotation = Quaternion.LookRotation(direccion);

            float angulo = Vector3.Angle(transform.forward, _target.position - transform.position);

            if (angulo < anguloDisparo && Time.time >= tiempoSiguienteDisparo)
            {
                // ✅ Solo dispara si no hay aliado en medio
                if (!HayAliadoEnMedio())
                {
                    Disparar();
                    tiempoSiguienteDisparo = Time.time + (1f / balasPerSegundo);
                }
            }
        }
    }

    
    bool HayAliadoEnMedio()
    {
        Vector3 direccion = _target.position - puntoDisparo.position;
        float distancia = direccion.magnitude;

        RaycastHit[] golpes = Physics.RaycastAll(puntoDisparo.position, direccion.normalized, distancia);

        foreach (RaycastHit golpe in golpes)
        {
            if (golpe.collider.CompareTag("Aliado"))
                return true; //Aliado en medio, no disparar
        }

        return false; // Camino libre
    }

    Vector3 PredecirPosicionEnemigo()
    {
        if (_targetRb == null) return _target.position;

        float distancia = Vector3.Distance(puntoDisparo.position, _target.position);

        if (distancia < distanciaPrediccion) return _target.position;

        float tiempoVuelo = distancia / velocidadBala;
        return _target.position + _targetRb.linearVelocity * tiempoVuelo * 0.5f;
    }

    void EncontrarObjetivoCercano()
    {
        GameObject[] enemigos = GameObject.FindGameObjectsWithTag("Enemy");
        float distanciaCorta = Mathf.Infinity;
        GameObject enemigoCercano = null;

        foreach (GameObject e in enemigos)
        {
            float distancia = Vector3.Distance(transform.position, e.transform.position);

            if (distancia < distanciaCorta && distancia <= rangoDeteccion)
            {
                Vector3 direccion = e.transform.position - transform.position;
                RaycastHit hit;

                if (Physics.Raycast(transform.position, direccion.normalized, out hit, distancia))
                {
                    if (hit.transform.gameObject != e)
                        continue;
                }

                distanciaCorta = distancia;
                enemigoCercano = e;
            }
        }

        if (enemigoCercano != null)
        {
            _target = enemigoCercano.transform;
            _targetRb = enemigoCercano.GetComponent<Rigidbody>();
        }
        else
        {
            _target = null;
            _targetRb = null;
        }
    }

    void Disparar()
    {
        if (balaPrefab != null && puntoDisparo != null)
        {
            GameObject clonBala = Instantiate(balaPrefab, puntoDisparo.position, puntoDisparo.rotation);
            Rigidbody rb = clonBala.GetComponent<Rigidbody>();
            if (rb != null) rb.AddForce(puntoDisparo.forward * fuerzaBala, ForceMode.Impulse);
            Destroy(clonBala, 3f);
        }
    }

    void OnDrawGizmosSelected()
    {
        // Rango de detección
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, rangoDeteccion);

        // Radio sin predicción
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, distanciaPrediccion);

        if (_target != null && Application.isPlaying)
        {
            // Línea verde al enemigo
            Gizmos.color = Color.green;
            Gizmos.DrawLine(transform.position, _target.position);

            // Línea amarilla al punto predicho
            Gizmos.color = Color.yellow;
            Vector3 predicho = PredecirPosicionEnemigo();
            Gizmos.DrawLine(puntoDisparo.position, predicho);
            Gizmos.DrawWireSphere(predicho, 0.3f);

            // Línea roja si hay aliado bloqueando
            if (HayAliadoEnMedio())
            {
                Gizmos.color = Color.red;
                Gizmos.DrawLine(puntoDisparo.position, _target.position);
            }
        }
    }
}