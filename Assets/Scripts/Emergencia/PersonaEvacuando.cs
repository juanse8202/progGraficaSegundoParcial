using UnityEngine;
using UnityEngine.AI;

/// <summary>Motor y rebote del ejemplo de clase; valida rutas antes de mover.</summary>
[RequireComponent(typeof(NavMeshAgent))]
public class PersonaEvacuando : MonoBehaviour
{
    [SerializeField] Transform puntoEncuentro;
    [SerializeField] Transform cuerpo;
    [SerializeField] float alturaRebote = .08f;
    [SerializeField] float pasosPorSegundo = 3f;
    NavMeshAgent agente;
    Vector3 posicionCuerpo;

    void Awake(){agente=GetComponent<NavMeshAgent>();if(cuerpo)posicionCuerpo=cuerpo.localPosition;}
    public void Configurar(Transform destino,Transform visual)
    {
        puntoEncuentro=destino;cuerpo=visual;
        if(cuerpo)posicionCuerpo=cuerpo.localPosition;
        agente=GetComponent<NavMeshAgent>();
    }
    public void Evacuar(){if(puntoEncuentro)IntentarDestino(puntoEncuentro.position);}
    public bool IntentarDestino(Vector3 destino)
    {
        if(!agente)agente=GetComponent<NavMeshAgent>();
        if(!agente||!agente.isActiveAndEnabled||!agente.isOnNavMesh||
           !float.IsFinite(destino.x)||!float.IsFinite(destino.y)||!float.IsFinite(destino.z))return false;
        NavMeshHit hit;
        if(!NavMesh.SamplePosition(destino,out hit,.65f,agente.areaMask)||Mathf.Abs(hit.position.y-destino.y)>.4f)return false;
        var ruta=new NavMeshPath();
        if(!agente.CalculatePath(hit.position,ruta)||ruta.status!=NavMeshPathStatus.PathComplete)return false;
        // SetDestination recalcula desde el poligono actual tras la validacion completa.
        agente.isStopped=false;return agente.SetDestination(hit.position);
    }
    public void Detener()
    {
        if(agente&&agente.isActiveAndEnabled&&agente.isOnNavMesh){agente.isStopped=true;agente.ResetPath();}
    }
    void Update()
    {
        if(!cuerpo||!agente||!agente.isActiveAndEnabled||!agente.isOnNavMesh)return;
        float rapidez=agente.speed>.01f?Mathf.Clamp01(agente.velocity.magnitude/agente.speed):0;
        cuerpo.localPosition=posicionCuerpo+Vector3.up*(Mathf.Abs(Mathf.Sin(Time.time*pasosPorSegundo*Mathf.PI))*alturaRebote*rapidez);
    }
}
