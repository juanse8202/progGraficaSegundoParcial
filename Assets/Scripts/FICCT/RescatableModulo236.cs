using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent), typeof(PersonaEvacuando))]
public sealed class RescatableModulo236 : MonoBehaviour
{
    public enum Situacion { EsperandoAyuda, Siguiendo, EsperandoRuta, A_Salvo }
    public Situacion estado;
    public string identificador;
    public string ubicacion;
    public bool esGuia;
    public int orden;
    public Modulo236Misiones misiones;
    public NPCModulo236 npcOriginal;
    public TextMesh aviso;
    public Vector3 puestoEncuentro;
    public int reintentos;
    public int rutasSolicitadas;
    public string motivo;
    public float distanciaRecorrida;
    NavMeshAgent agente;
    PersonaEvacuando motor;
    Vector3 anterior;
    float proximaRuta, tiempoQuieto;
    bool haciaEncuentro;
    public bool A_Salvo => estado == Situacion.A_Salvo;

    void Awake()
    {
        agente = GetComponent<NavMeshAgent>(); motor = GetComponent<PersonaEvacuando>();
        estado = Situacion.EsperandoAyuda; anterior = transform.position;
    }
    public bool Ayudar()
    {
        if (!misiones || misiones.Finalizado || !misiones.emergencia.evacuacion.alarmaActiva || A_Salvo || estado == Situacion.Siguiendo) return false;
        if (!agente.isActiveAndEnabled || !agente.isOnNavMesh) { motivo = "Fuera de NavMesh"; return false; }
        if (npcOriginal) { npcOriginal.enabled = false; npcOriginal.estado = NPCModulo236.Actividad.Evacuando; }
        estado = Situacion.Siguiendo; reintentos = 0; proximaRuta = 0; tiempoQuieto = 0; motivo = "";
        agente.speed = 3.6f; agente.acceleration = 12; agente.angularSpeed = 540;
        agente.autoRepath = true; agente.stoppingDistance = .3f; motor.Detener();
        return true;
    }
    void FalloRuta(string detalle)
    {
        motor.Detener(); tiempoQuieto = 0; reintentos++;
        if (reintentos >= 3) { estado = Situacion.EsperandoRuta; motivo = detalle + ": busca un paso seguro y vuelve a pulsar E"; }
        else { proximaRuta = Time.time + 2 * reintentos; motivo = detalle; }
    }
    void Update()
    {
        float avance = Vector3.Distance(anterior, transform.position); anterior = transform.position;
        distanciaRecorrida += avance;
        if (!misiones || misiones.Finalizado || estado != Situacion.Siguiendo) return;
        if (!agente.isActiveAndEnabled || !agente.isOnNavMesh) { estado = Situacion.EsperandoRuta; motivo = "Agente no disponible"; return; }
        haciaEncuentro = misiones.EnEncuentro(misiones.jugador.position);
        if (haciaEncuentro && misiones.EnEncuentro(transform.position) && Vector3.Distance(transform.position, puestoEncuentro) < .55f)
        {
            estado = Situacion.A_Salvo; motor.Detener(); motivo = "En el punto de encuentro";
            if (npcOriginal) npcOriginal.estado = NPCModulo236.Actividad.EnEncuentro;
            return;
        }
        float separacion = 1.6f + orden * .3f;
        if (!haciaEncuentro && Vector3.Distance(transform.position, misiones.jugador.position) < separacion && Mathf.Abs(transform.position.y - misiones.jugador.position.y) < .4f &&
            !Physics.Linecast(transform.position + Vector3.up, misiones.jugador.position + Vector3.up, 1 << 6, QueryTriggerInteraction.Ignore))
        { motor.Detener(); tiempoQuieto = 0; return; }
        if (agente.hasPath && !agente.pathPending) tiempoQuieto = avance < .001f ? tiempoQuieto + Time.deltaTime : 0;
        if (tiempoQuieto > 10) { FalloRuta("Seguimiento detenido"); return; }
        if (Time.time < proximaRuta) return;
        proximaRuta = Time.time + .65f;
        Vector3 destino = haciaEncuentro ? puestoEncuentro : misiones.jugador.position - misiones.jugador.forward * separacion + misiones.jugador.right * (orden % 2 == 0 ? -.4f : .4f);
        NavMeshHit hit;
        bool muestra = NavMesh.SamplePosition(destino, out hit, .8f, NavMesh.AllAreas) && Mathf.Abs(hit.position.y - misiones.jugador.position.y) < .5f;
        if (!haciaEncuentro && !muestra) muestra = NavMesh.SamplePosition(misiones.jugador.position, out hit, .8f, NavMesh.AllAreas) && Mathf.Abs(hit.position.y - misiones.jugador.position.y) < .5f;
        if (!muestra || !motor.IntentarDestino(hit.position)) { FalloRuta("No hay ruta completa"); return; }
        rutasSolicitadas++; motivo = "";
    }
    public string Descripcion
    {
        get
        {
            if (A_Salvo) return identificador + ": a salvo";
            if (estado == Situacion.Siguiendo) return identificador + ": te sigue";
            if (estado == Situacion.EsperandoRuta) return identificador + ": E para reintentar por un paso seguro";
            return identificador + (misiones && misiones.emergencia.evacuacion.alarmaActiva ? ": E para ayudar" : ": espera la alarma");
        }
    }
    void LateUpdate()
    {
        if (!aviso) return;
        aviso.text = A_Salvo ? "A SALVO" : estado == Situacion.Siguiendo ? "SIGUIENDO" : estado == Situacion.EsperandoRuta ? "SIN RUTA - E" : esGuia ? "ESPERA GUIA - E" : "NECESITA AYUDA - E";
        if (Camera.main) aviso.transform.rotation = Camera.main.transform.rotation;
    }
}
