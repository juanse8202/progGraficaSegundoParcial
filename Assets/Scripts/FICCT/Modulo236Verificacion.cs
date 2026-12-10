using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public sealed class Modulo236Verificacion : MonoBehaviour
{
    public bool ejecutando;
    public bool terminado;
    public bool aprobado;
    [TextArea(8,40)] public string informe;
    bool fondoAnterior;
    float escalaAnterior;
    GameObject prueba;
    ControladorPrimeraPersona motor;
    Vector3 posicionAnterior;
    Quaternion rotacionAnterior;
    bool motorAnterior;

    void Preparar()
    {
        ejecutando=true;terminado=false;aprobado=true;informe="";
        fondoAnterior=Application.runInBackground;escalaAnterior=Time.timeScale;
        Application.runInBackground=true;Time.timeScale=6;
    }
    void Finalizar()
    {
        if(prueba)Destroy(prueba);
        Application.runInBackground=fondoAnterior;Time.timeScale=escalaAnterior;
        ejecutando=false;terminado=true;
        Debug.Log("[Etapa3/Pruebas] "+(aprobado?"PASS":"FAIL")+"\n"+informe);
    }
    void Registrar(bool ok,string texto){aprobado &= ok;informe+=(ok?"PASS ":"FAIL ")+texto+"\n";}
    public void ProbarNavegacion(){if(Application.isPlaying&&!ejecutando)StartCoroutine(Navegacion());}
    IEnumerator Navegacion()
    {
        Preparar();
        try
        {
            for(int piso=0;piso<5;piso++)
            {
                Vector3 origen=new Vector3(piso==4?7:0,piso*Modulo236Dimensiones.AlturaPiso,piso==0?0:-4);
                NavMeshHit inicio,fin;
                if(!NavMesh.SamplePosition(origen,out inicio,.8f,NavMesh.AllAreas)||
                   !NavMesh.SamplePosition(new Vector3(0,0,-23),out fin,.8f,NavMesh.AllAreas))
                {Registrar(false,"Muestra piso "+piso);continue;}
                var path=new NavMeshPath();
                if(!NavMesh.CalculatePath(inicio.position,fin.position,NavMesh.AllAreas,path)||path.status!=NavMeshPathStatus.PathComplete)
                {Registrar(false,"Ruta completa piso "+piso);continue;}
                prueba=new GameObject("Agente_Prueba_Piso_"+piso);prueba.transform.position=inicio.position;
                var agent=prueba.AddComponent<NavMeshAgent>();
                agent.radius=.28f;agent.height=1.8f;agent.speed=3.5f;agent.acceleration=16;
                agent.angularSpeed=720;agent.stoppingDistance=.18f;
                agent.obstacleAvoidanceType=ObstacleAvoidanceType.NoObstacleAvoidance;
                agent.SetPath(path);
                float tiempo=0,distancia=0;Vector3 anterior=agent.transform.position;
                while(tiempo<150&&agent.isOnNavMesh&&(agent.pathPending||Vector3.Distance(agent.transform.position,fin.position)>.35f))
                {yield return null;tiempo+=Time.deltaTime;distancia+=Vector3.Distance(anterior,agent.transform.position);anterior=agent.transform.position;}
                bool llego=agent.isOnNavMesh&&Vector3.Distance(agent.transform.position,fin.position)<=.35f;
                Registrar(llego,"Agente real piso "+piso+" -> encuentro; recorrido="+distancia.ToString("F1")+"m; tiempo="+tiempo.ToString("F1")+"s");
                Destroy(prueba);prueba=null;yield return null;
            }
        }
        finally{Finalizar();}
    }
    public void ProbarJugador(){if(Application.isPlaying&&!ejecutando)StartCoroutine(Jugador());}
    IEnumerator Jugador()
    {
        Preparar();
        var go=GameObject.Find("Jugador");
        var cc=go.GetComponent<CharacterController>();motor=go.GetComponent<ControladorPrimeraPersona>();
        motorAnterior=motor.enabled;posicionAnterior=go.transform.position;rotacionAnterior=go.transform.rotation;
        var recorrido=go.GetComponent<Modulo236Recorrido>();bool anteriorRecorrido=recorrido.enabled;
        recorrido.enabled=false;motor.enabled=false;motor.Teletransportar(new Vector3(-18,.05f,0));
        try
        {
            var ruta=new List<Vector3>{new Vector3(-15,0,0),new Vector3(-15,0,-8.9f),
                new Vector3(4,0,-8.9f),new Vector3(4,0,-4),new Vector3(4,0,-8.9f),
                new Vector3(-15,0,-8.9f),new Vector3(-15,0,0),new Vector3(-16.5f,0,3.5f)};
            for(int l=0;l<4;l++)
            {
                float y=l*Modulo236Dimensiones.AlturaPiso;
                ruta.Add(new Vector3(-16.5f,y+Modulo236Dimensiones.MedioPiso,7.9f));ruta.Add(new Vector3(-13.5f,y+Modulo236Dimensiones.MedioPiso,7.9f));
                ruta.Add(new Vector3(-13.5f,y+Modulo236Dimensiones.AlturaPiso,3.5f));ruta.Add(new Vector3(-15,y+Modulo236Dimensiones.AlturaPiso,3));
                ruta.Add(new Vector3(-15,y+Modulo236Dimensiones.AlturaPiso,0));float x=l==3?9:0;
                ruta.Add(new Vector3(x,y+Modulo236Dimensiones.AlturaPiso,0));ruta.Add(new Vector3(x,y+Modulo236Dimensiones.AlturaPiso,-4));
                ruta.Add(new Vector3(x,y+Modulo236Dimensiones.AlturaPiso,0));ruta.Add(new Vector3(-15,y+Modulo236Dimensiones.AlturaPiso,0));
                ruta.Add(new Vector3(-16.5f,y+Modulo236Dimensiones.AlturaPiso,3.5f));
            }
            ruta.Add(new Vector3(-13.5f,(4*Modulo236Dimensiones.AlturaPiso),3.5f));
            for(int l=4;l>0;l--)
            {
                float y=l*Modulo236Dimensiones.AlturaPiso;
                ruta.Add(new Vector3(-13.5f,y-Modulo236Dimensiones.MedioPiso,7.9f));ruta.Add(new Vector3(-16.5f,y-Modulo236Dimensiones.MedioPiso,7.9f));
                ruta.Add(new Vector3(-16.5f,y-Modulo236Dimensiones.AlturaPiso,3.5f));
                if(l>1)ruta.Add(new Vector3(-13.5f,y-Modulo236Dimensiones.AlturaPiso,3.5f));
            }
            ruta.Add(new Vector3(-16.5f,0,0));ruta.Add(new Vector3(-16.5f,0,-9));
            ruta.Add(new Vector3(-18,0,-12));ruta.Add(new Vector3(-18,0,-23));ruta.Add(new Vector3(0,0,-23));
            yield return Seguir(cc,ruta,"Jugador: biblioteca, cinco niveles y salida frontal");
            motor.Teletransportar(new Vector3(-18,.05f,0));
            yield return Seguir(cc,new List<Vector3>{new Vector3(-26,0,0),new Vector3(-26,0,-23),new Vector3(0,0,-23)},"Jugador: salida oeste");
        }
        finally
        {
            motor.Teletransportar(posicionAnterior);go.transform.rotation=rotacionAnterior;motor.enabled=motorAnterior;
            recorrido.enabled=anteriorRecorrido;Finalizar();
        }
    }
    IEnumerator Seguir(CharacterController cc,List<Vector3> ruta,string nombre)
    {
        int index=0,pasos=0,quieto=0;Vector3 anterior=cc.transform.position;
        while(index<ruta.Count&&pasos<22000)
        {
            for(int k=0;k<20&&index<ruta.Count;k++)
            {
                Vector3 d=ruta[index]-cc.transform.position;Vector3 h=new Vector3(d.x,0,d.z);
                if(h.magnitude<.14f&&Mathf.Abs(d.y)<.32f){index++;quieto=0;continue;}
                cc.Move(Vector3.ClampMagnitude(h,.065f)+Vector3.down*.10f);pasos++;
                quieto=Vector3.Distance(anterior,cc.transform.position)<.001f?quieto+1:0;anterior=cc.transform.position;
                if(quieto>120){Registrar(false,nombre+" atasco punto "+index+" posicion="+anterior);yield break;}
            }
            yield return null;
        }
        Registrar(index==ruta.Count,nombre+" puntos="+index+"/"+ruta.Count+" pasos="+pasos);
    }

    public void ProbarBanos(){if(Application.isPlaying&&!ejecutando)StartCoroutine(Banos());}
    IEnumerator Banos()
    {
        Preparar();
        var go=GameObject.Find("Jugador");var cc=go.GetComponent<CharacterController>();
        motor=go.GetComponent<ControladorPrimeraPersona>();motorAnterior=motor.enabled;
        posicionAnterior=go.transform.position;rotacionAnterior=go.transform.rotation;
        var recorrido=go.GetComponent<Modulo236Recorrido>();bool antes=recorrido.enabled;
        recorrido.enabled=false;motor.enabled=false;
        try
        {
            for(int l=0;l<5;l++)foreach(int side in new[]{-1,1})
            {
                float y=l*Modulo236Dimensiones.AlturaPiso;
                motor.Teletransportar(new Vector3(17,y+.05f,side*2.1f));
                var ruta=new List<Vector3>{new Vector3(19.7f,y,side*2.1f),new Vector3(22.5f,y,side*2.1f),new Vector3(21.5f,y,side*2.1f)};
                for(int i=0;i<3;i++)
                {
                    float z=side*(4.65f+i*2+.15f);
                    ruta.Add(new Vector3(21.5f,y,z));ruta.Add(new Vector3(19.75f,y,z));
                    ruta.Add(new Vector3(21.5f,y,z));
                }
                ruta.Add(new Vector3(21.5f,y,side*2.1f));ruta.Add(new Vector3(17,y,side*2.1f));
                yield return Seguir(cc,ruta,"Bano "+(side>0?"Hombres":"Mujeres")+" piso "+l+": meson y 3 cabinas");
            }
        }
        finally
        {
            motor.Teletransportar(posicionAnterior);go.transform.rotation=rotacionAnterior;
            motor.enabled=motorAnterior;recorrido.enabled=antes;Finalizar();
        }
    }

    void OnDisable()
    {
        if(!ejecutando)return;
        if(motor){motor.Teletransportar(posicionAnterior);motor.enabled=motorAnterior;}
        Finalizar();
    }
}
