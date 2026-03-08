using UnityEngine;

public class BalaColision : MonoBehaviour
{
    public GameObject efectoImpactoPrefab;

    private void OnCollisionEnter(Collision collision)
    {
        ContactPoint contacto = collision.contacts[0];
        
        // Efecto visual
        GameObject efecto = Instantiate(efectoImpactoPrefab, contacto.point, Quaternion.LookRotation(contacto.normal));
        ParticleSystem ps = efecto.GetComponent<ParticleSystem>();
        var main = ps.main;

        if (collision.gameObject.CompareTag("Enemy"))
        {
            main.startColor = Color.red;
        }
        else if (collision.gameObject.CompareTag("Pared"))
        {
            main.startColor = Color.gray;
        }

        // ✅ El daño lo maneja VidaEnemigo, aquí solo destruimos la bala
        Destroy(gameObject);
    }
}