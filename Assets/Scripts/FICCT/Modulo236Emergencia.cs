using UnityEngine;
using UnityEngine.AI;

public sealed class Modulo236Emergencia : MonoBehaviour
{
    public bool interfazCentralizada;
    public enum Estado { Normal, EmergenciaActiva, EmergenciaControlada }
    public Estado estado;
    public Modulo236Evacuacion evacuacion;
    public FocoIncendioModulo236[] focos;
    public AudioSource alarma;
    public GameObject bloqueoOeste;
    public float segundosBloqueo = 18;
    public bool rutaBloqueada;
    public int activaciones;
    public int replanificados;
    public float inicio;
    public Vector3 salidaAlternativa = new Vector3(-18, 0, -11);

    void OnEnable() { if (evacuacion) evacuacion.alActivarAlarma.AddListener(IniciarEmergencia); }
    void OnDisable() { if (evacuacion) evacuacion.alActivarAlarma.RemoveListener(IniciarEmergencia); }
    void Awake()
    {
        estado = Estado.Normal; rutaBloqueada = false; activaciones = 0;
        if (bloqueoOeste) bloqueoOeste.SetActive(false);
        if (alarma) alarma.Stop();
    }
    public void IniciarEmergencia()
    {
        if (estado != Estado.Normal) return;
        estado = Estado.EmergenciaActiva; activaciones++; inicio = Time.time;
        if (alarma && !alarma.isPlaying) alarma.Play();
        foreach (var foco in focos) if (foco && foco.inicial) foco.Encender();
    }
    void Update()
    {
        if (estado != Estado.EmergenciaActiva) return;
        float transcurrido = Time.time - inicio;
        foreach (var foco in focos)
            if (foco && !foco.FueEncendido && transcurrido >= foco.retraso) foco.Encender();
        if (!rutaBloqueada && transcurrido >= segundosBloqueo) BloquearRuta();
        bool todosEncendidos = true, algunoActivo = false;
        foreach (var foco in focos) if (foco) { todosEncendidos &= foco.FueEncendido; algunoActivo |= foco.Encendido; }
        if (todosEncendidos && !algunoActivo)
        {
            estado = Estado.EmergenciaControlada;
            if (alarma) alarma.Stop();
        }
    }
    public void BloquearRuta()
    {
        if (rutaBloqueada || estado != Estado.EmergenciaActiva) return;
        rutaBloqueada = true;
        if (bloqueoOeste) bloqueoOeste.SetActive(true);
        foreach (var npc in evacuacion.personas)
            if (npc && npc.ReplanificarSalida(salidaAlternativa)) replanificados++;
    }
    public float DanoEn(Vector3 posicion, bool agachado, out bool humo)
    {
        float dano = 0; humo = false;
        foreach (var foco in focos)
        {
            if (!foco) continue;
            bool local; dano = Mathf.Max(dano, foco.DanoEn(posicion, agachado, out local)); humo |= local;
        }
        return dano; // Un unico dano por cuadro: solapamientos no multiplican el dano.
    }
    public int Activos { get { int n = 0; foreach (var foco in focos) if (foco && foco.Encendido) n++; return n; } }
    void OnGUI()
    {
        if(interfazCentralizada)return;
        GUI.Box(new Rect(18, 135, 650, 95), "");
        GUI.Label(new Rect(30, 143, 625, 23), "PRUEBA ETAPA 4 | F8: emergencia | E: recoger extintor | clic: descargar");
        GUI.Label(new Rect(30, 168, 625, 23), "Ctrl: agacharse | Estado: " + estado + " | Focos: " + Activos);
        GUI.Label(new Rect(30, 193, 625, 23), rutaBloqueada ? "SALIDA OESTE BLOQUEADA: usa la salida frontal hacia el patio." : "Fuegos grandes: el extintor no los apaga. Evacua por una ruta segura.");
    }
}
