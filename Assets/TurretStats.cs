using UnityEngine;

/// <summary>
/// TurretStats.cs — Añade este script a cada torreta.
/// Cuenta cuántos enemigos mata y notifica al HUD.
/// </summary>
public class TurretStats : MonoBehaviour
{
    [HideInInspector] public int kills = 0;
    [HideInInspector] public string nombreTorreta = "";

    void Start()
    {
        nombreTorreta = gameObject.name;
        // Registrarse en el HUD
        if (StatsHUD.instancia != null)
            StatsHUD.instancia.RegistrarTorreta(this);
    }

    /// Llamar este método cuando la torreta mata un enemigo
    public void RegistrarKill()
    {
        kills++;
        if (StatsHUD.instancia != null)
            StatsHUD.instancia.ActualizarUI();
    }
}