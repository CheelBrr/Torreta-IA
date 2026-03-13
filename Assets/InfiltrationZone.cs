using UnityEngine;

public class InfiltrationZone : MonoBehaviour
{
    [HideInInspector] public int enemigosInfiltrados = 0;
    [HideInInspector] public int aliadosCruzados    = 0;

    void Start()
    {
        if (StatsHUD.instancia != null)
            StatsHUD.instancia.RegistrarZonaInfiltracion(this);
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Enemy"))
        {
            enemigosInfiltrados++;
            if (StatsHUD.instancia != null)
                StatsHUD.instancia.ActualizarUI();
        }
        else if (other.CompareTag("Aliado"))
        {
            aliadosCruzados++;
            if (StatsHUD.instancia != null)
                StatsHUD.instancia.ActualizarUI();
        }
    }
}