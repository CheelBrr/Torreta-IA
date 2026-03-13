using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class StatsHUD : MonoBehaviour
{
    public static StatsHUD instancia;

    [Header("Referencias UI")]
    public Text textoPantalla;

    [Header("Estilo")]
    public string titulo = "ESTADISTICAS";

    private List<TurretStats> _torretas    = new List<TurretStats>();
    private InfiltrationZone  _zona;
    private float             _tiempoJuego = 0f;
    private int               _totalKills  = 0;

    void Awake()
    {
        instancia = this;
    }

    void Update()
    {
        _tiempoJuego += Time.deltaTime;
        ActualizarUI();
    }

    public void RegistrarTorreta(TurretStats torreta)
    {
        if (!_torretas.Contains(torreta))
            _torretas.Add(torreta);
        ActualizarUI();
    }

    public void RegistrarZonaInfiltracion(InfiltrationZone zona)
    {
        _zona = zona;
    }

    public void ActualizarUI()
    {
        if (textoPantalla == null) return;

        _totalKills = 0;
        foreach (TurretStats t in _torretas)
            _totalKills += t.kills;

        int minutos  = Mathf.FloorToInt(_tiempoJuego / 60f);
        int segundos = Mathf.FloorToInt(_tiempoJuego % 60f);

        int enemigosInfiltrados = _zona != null ? _zona.enemigosInfiltrados : 0;
        int aliadosCruzados     = _zona != null ? _zona.aliadosCruzados     : 0;

        string txt = "";
        txt += $"{titulo}\n";
        txt += $" TIEMPO:  {minutos:00}:{segundos:00}\n";
        txt += $" TORRETAS: {_torretas.Count}\n\n";

        foreach (TurretStats t in _torretas)
        {
            txt += $" {t.nombreTorreta}\n";
            txt += $" KILLS: {t.kills:D3}\n\n";
        }

        txt += $" TOTAL BAJAS:    {_totalKills}\n";
        txt += $"━━━━━━━━━━━━━━━━━━━\n";
        txt += $" INFILTRADOS:  {enemigosInfiltrados}\n";
        txt += $" ALIADOS:      {aliadosCruzados}\n";

        textoPantalla.text = txt;
    }
}