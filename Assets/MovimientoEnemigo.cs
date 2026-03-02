using UnityEngine;

public class MovimientoEnemigo : MonoBehaviour
{
    [SerializeField] private float velocidad = 3f;

    private Rigidbody rb;
    private int direccion = 1; // 1 = derecha, -1 = izquierda

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.isKinematic = false;
        rb.freezeRotation = true;
        rb.collisionDetectionMode = CollisionDetectionMode.Continuous;
    }

    void FixedUpdate()
    {
        // Movemos con velocidad real de física
        rb.linearVelocity = new Vector3(velocidad * direccion, rb.linearVelocity.y, 0);
    }

    // Cuando choca con algo, invierte la dirección
    void OnCollisionEnter(Collision collision)
    {
        direccion *= -1;
    }
}