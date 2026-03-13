using UnityEngine;

public class MovimientoAliado : MonoBehaviour
{
    [SerializeField] private float velocidad = 2f;
    [SerializeField] private float distanciaRelativa = 6f;

    private Vector3 posicionInicial;

    void Start()
    {
        posicionInicial = transform.position;
    }

    void Update()
    {
        float movimiento = Mathf.PingPong(Time.time * velocidad, distanciaRelativa);
        transform.position = posicionInicial + new Vector3(movimiento, 0, 0);
    }
}