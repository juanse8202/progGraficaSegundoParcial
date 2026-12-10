using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent),typeof(PersonaEvacuando))]
public sealed class NPCModulo236 : MonoBehaviour
{
    public enum Actividad { Estudiando, Caminando, Evacuando, EsperandoGuia, EnEncuentro, SinRuta }
    public string zona;
    public bool caminarAntes;
    public bool desorientado;
    public Vector3[] recorridoNormal;
    public Vector3 salidaIntermedia;
    public Vector3 destinoEncuentro;
    public float velocidadNormal=1;
    public float velocidadEvacuacion=1.6f;
    public float demoraAlarma;
    public Actividad estado;
    public int reintentos;
    public bool pasoPorSalida;
    public bool alarmaRecibida;
    public string motivoDetencion;
    NavMeshAgent agente;
    PersonaEvacuando motor;
    Vector3 origen,objetivo,ultimaPosicion;
    int punto;
    float siguienteAccion,proximaRevision,quieto;
    bool tieneObjetivo,evacuando,pendiente;
    float rutaInvalidaDesde=-1;
    public bool Atascado => quieto>8;
    public bool Llego => estado==Actividad.EnEncuentro;

    void Awake(){agente=GetComponent<NavMeshAgent>();motor=GetComponent<PersonaEvacuando>();}
    void Start()
    {
        origen=transform.position;ultimaPosicion=origen;agente.speed=velocidadNormal;
        estado=caminarAntes?Actividad.Caminando:Actividad.Estudiando;siguienteAccion=Time.time+demoraAlarma+1;
        if(!agente.isOnNavMesh)Fallar("Aparicion fuera de NavMesh");
    }
    public void RecibirAlarma()
    {
        if(alarmaRecibida)return;
        alarmaRecibida=true;motor.Detener();tieneObjetivo=false;quieto=0;
        if(desorientado){estado=Actividad.EsperandoGuia;motivoDetencion="Espera guia del jugador; rescate pendiente de etapa posterior";return;}
        evacuando=true;estado=Actividad.Evacuando;agente.speed=velocidadEvacuacion;
        pendiente=true;siguienteAccion=Time.time+demoraAlarma;objetivo=salidaIntermedia;
    }
    public bool SolicitarRutaControlada(Vector3 destino)
    {
        objetivo=destino;
        if(motor.IntentarDestino(destino)){tieneObjetivo=true;pendiente=false;quieto=0;return true;}
        Fallar("Destino sin ruta completa");return false;
    }
    public bool ReplanificarSalida(Vector3 nuevaSalida)
    {
        if(!alarmaRecibida || desorientado || pasoPorSalida || Llego || salidaIntermedia.x>=-24)return false;
        salidaIntermedia=nuevaSalida;objetivo=nuevaSalida;motor.Detener();
        estado=Actividad.Evacuando;evacuando=true;tieneObjetivo=false;pendiente=true;
        siguienteAccion=Time.time+.6f;quieto=0;reintentos=0;motivoDetencion="Salida oeste bloqueada: recalcular hacia salida frontal";
        return true;
    }

    void Fallar(string motivo)
    {
        motor.Detener();estado=Actividad.SinRuta;tieneObjetivo=false;pendiente=false;motivoDetencion=motivo;
    }
    void Reintentar(string motivo)
    {
        motor.Detener();tieneObjetivo=false;quieto=0;
        if(reintentos>=3){Fallar(motivo+"; agotados 3 reintentos");return;}
        reintentos++;pendiente=true;siguienteAccion=Time.time+2*reintentos;
    }
    void Update()
    {
        if(estado==Actividad.EsperandoGuia||estado==Actividad.EnEncuentro||estado==Actividad.SinRuta)return;
        if(!agente.isActiveAndEnabled||!agente.isOnNavMesh){Fallar("Agente fuera de NavMesh");return;}
        if(pendiente)
        {
            if(Time.time<siguienteAccion)return;
            pendiente=false;
            if(!motor.IntentarDestino(objetivo)){Reintentar("Ruta no disponible");return;}
            tieneObjetivo=true;ultimaPosicion=transform.position;quieto=0;
        }
        if(evacuando&&!tieneObjetivo)return;
        if(!evacuando&&!tieneObjetivo)
        {
            if(!caminarAntes||Time.time<siguienteAccion)return;
            if(recorridoNormal==null||recorridoNormal.Length==0){caminarAntes=false;estado=Actividad.Estudiando;return;}
            objetivo=recorridoNormal[punto%recorridoNormal.Length];punto++;
            if(!motor.IntentarDestino(objetivo)){Fallar("Recorrido normal sin ruta");return;}
            tieneObjetivo=true;ultimaPosicion=transform.position;
        }
        if(!tieneObjetivo||agente.pathPending)return;
        if(Time.time>=proximaRevision)
        {
            proximaRevision=Time.time+1;
            if(agente.pathStatus!=NavMeshPathStatus.PathComplete)
            {
                // Carving puede invalidar un camino durante varios cuadros de recalculo.
                if(rutaInvalidaDesde<0)rutaInvalidaDesde=Time.time;
                if(Time.time-rutaInvalidaDesde<2)return;
                rutaInvalidaDesde=-1;
                if(evacuando)Reintentar("Ruta invalidada");else Fallar("Ruta normal invalidada");return;
            }
            rutaInvalidaDesde=-1;
        }
        float delta=Vector3.Distance(transform.position,ultimaPosicion);ultimaPosicion=transform.position;
        quieto=delta<.003f?quieto+Time.deltaTime:0;
        if(quieto>10){if(evacuando)Reintentar("Agente atascado");else Fallar("Recorrido normal atascado");return;}
        if(agente.remainingDistance>agente.stoppingDistance+.15f||Vector3.Distance(transform.position,objetivo)>.6f)return;
        motor.Detener();tieneObjetivo=false;quieto=0;
        if(evacuando)
        {
            if(!pasoPorSalida){pasoPorSalida=true;objetivo=destinoEncuentro;pendiente=true;siguienteAccion=Time.time+.1f;}
            else{estado=Actividad.EnEncuentro;motivoDetencion="";}
        }
        else siguienteAccion=Time.time+2+demoraAlarma;
    }
}
