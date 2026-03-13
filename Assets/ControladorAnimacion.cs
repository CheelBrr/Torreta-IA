using UnityEngine;

public class ControladorPersonaje : MonoBehaviour
{
    private Animator anim;
    private Rigidbody rb;

    void Start()
    {
        anim = GetComponent<Animator>();
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        // Toma la velocidad real del Rigidbody y se la pasa al Animator
        float velocidad = rb.linearVelocity.magnitude;
        anim.SetFloat("Velocidad", velocidad);
    }
}