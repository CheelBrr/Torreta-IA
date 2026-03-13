using UnityEngine;

public class MovimientoEnemigo : MonoBehaviour
{
    [SerializeField] private float velocidad = 3f;
    [SerializeField] private float distanciaRodeo = 10f;
    [SerializeField] private float tiempoRetroceso = 0.3f;   // duración del retroceso
    [SerializeField] private float fuerzaRetroceso = 5f;     // qué tan fuerte retrocede

    private Rigidbody rb;
    private int direccionX = 1;
    private bool rodeando = false;
    private bool retrocediendo = false;
    private Vector3 posicionObjetivo;
    private float tiempoRetrocediendo = 0f;
    private bool colisionesActivas = false;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.isKinematic = false;
        rb.freezeRotation = true;
        rb.constraints = RigidbodyConstraints.FreezePositionY | RigidbodyConstraints.FreezeRotation;
        rb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
        Invoke("ActivarColisiones", 0.1f);
    }

    void ActivarColisiones()
    {
        colisionesActivas = true;
    }

    void FixedUpdate()
    {
        // Rotar hacia la dirección real de movimiento
        Vector3 velocidadActual = rb.linearVelocity;
        velocidadActual.y = 0;
        if (velocidadActual.sqrMagnitude > 0.1f)
        {
            Quaternion rotacionObjetivo = Quaternion.LookRotation(velocidadActual.normalized);
            transform.rotation = Quaternion.Euler(0, rotacionObjetivo.eulerAngles.y, 0);
        }

        // --- FASE 1: Retroceso ---
        if (retrocediendo)
        {
            tiempoRetrocediendo += Time.fixedDeltaTime;
            rb.linearVelocity = new Vector3(-direccionX * fuerzaRetroceso, 0, 0);

            if (tiempoRetrocediendo >= tiempoRetroceso)
            {
                // Retroceso terminado → iniciar rodeo
                retrocediendo = false;
                tiempoRetrocediendo = 0f;
                rodeando = true;
            }
            return;
        }

        // --- FASE 2: Rodeo ---
        if (rodeando)
        {
            Vector3 dir = (posicionObjetivo - transform.position).normalized;
            rb.linearVelocity = new Vector3(dir.x, 0, dir.z) * velocidad;

            if (Vector3.Distance(transform.position, posicionObjetivo) < 1.5f)
            {
                rodeando = false;
                rb.linearVelocity = new Vector3(velocidad * direccionX, 0, 0);
            }

            return;
        }

        // --- FASE 3: Movimiento normal ---
        rb.linearVelocity = new Vector3(velocidad * direccionX, 0, 0);
    }

    void OnCollisionEnter(Collision collision)
{
    if (!colisionesActivas) return;
    if (collision.gameObject.CompareTag("Bala")) return;

    if (!rodeando && !retrocediendo)
    {
        Vector3 normal = collision.contacts[0].normal;
        
        // Dirección perpendicular a la normal (rodea alrededor del obstáculo)
        Vector3 perp = Vector3.Cross(normal, Vector3.up).normalized;
        
        // Elige el lado de la perpendicular que más se alinea con la dirección actual
        if (Vector3.Dot(perp, new Vector3(direccionX, 0, 0)) < 0)
            perp *= -1;

        posicionObjetivo = transform.position + perp * distanciaRodeo;

        direccionX *= 1;
        retrocediendo = true;
        tiempoRetrocediendo = 0f;
    }
}
}