using UnityEngine;

public class MovimientoEnemigo : MonoBehaviour
{
    [SerializeField] private float velocidad = 3f;
    [SerializeField] private float distanciaRodeo = 10f;
    [SerializeField] private float maxTiempoRodeo = 3f;

    private Rigidbody rb;
    private int direccionX = 1;
    private bool rodeando = false;
    private Vector3 posicionObjetivo;
    private float tiempoRodeando = 0f;
    private bool colisionesActivas = false;
    private float rotacionBase;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.isKinematic = false;
        rb.freezeRotation = true;
        rb.constraints = RigidbodyConstraints.FreezePositionY | RigidbodyConstraints.FreezeRotation;
        rb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
        rotacionBase = transform.rotation.eulerAngles.y;

        Invoke("ActivarColisiones", 0.5f);
    }

    void ActivarColisiones()
    {
        colisionesActivas = true;
    }

    void FixedUpdate()
    {

        //rotar segun direccion
        if (direccionX > 0)
            transform.rotation = Quaternion.Euler(0, rotacionBase, 0);
        else
            transform.rotation = Quaternion.Euler(0, rotacionBase + 180f, 0);



        if (!rodeando)
        {
            rb.linearVelocity = new Vector3(velocidad * direccionX, 0, 0);
        }
        else
        {
            tiempoRodeando += Time.fixedDeltaTime;

            if (tiempoRodeando > maxTiempoRodeo)
            {
                rodeando = false;
                tiempoRodeando = 0f;
                direccionX *= -1;
                return;
            }

            Vector3 dir = (posicionObjetivo - transform.position).normalized;
            rb.linearVelocity = new Vector3(dir.x, 0, dir.z) * velocidad;

            if (Vector3.Distance(transform.position, posicionObjetivo) < 1.5f)
            {
                rodeando = false;
                tiempoRodeando = 0f;
                rb.linearVelocity = new Vector3(velocidad * direccionX, 0, 0);
            }

        }   
    }

    void OnCollisionEnter(Collision collision)
    {
        if (!colisionesActivas) return;

        if (!rodeando)
        {
            rodeando = true;
            tiempoRodeando = 0f;

            Vector3 normal = collision.contacts[0].normal;
            posicionObjetivo = transform.position + new Vector3(
                direccionX * distanciaRodeo,
                0,
                normal.z * distanciaRodeo
            );

            direccionX *= -1;
        }
    }
}