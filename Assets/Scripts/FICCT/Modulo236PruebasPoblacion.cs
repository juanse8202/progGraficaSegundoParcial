using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public sealed class Modulo236PruebasPoblacion : MonoBehaviour
{
    public bool ejecutando,terminado,aprobado;
    [TextArea(8,40)]public string informe;
    bool fondoAnterior;float escalaAnterior;
    public void Probar(){if(Application.isPlaying&&!ejecutando)StartCoroutine(Verificar());}
    void Registrar(bool ok,string texto){aprobado &= ok;informe+=(ok?"PASS ":"FAIL ")+texto+"\n";}
    IEnumerator Verificar()
    {
        ejecutando=true;terminado=false;aprobado=true;informe="";
        fondoAnterior=Application.runInBackground;escalaAnterior=Time.timeScale;
        Application.runInBackground=true;Time.timeScale=6;
        var control=GetComponent<Modulo236Evacuacion>();GameObject prueba=null;
        try
        {
            yield return null;
            var personas=control.personas;Registrar(personas.Length>=20,"Poblacion="+personas.Length);
            var originales=new Dictionary<NPCModulo236,Vector3>();int sobreMalla=0,estudiando=0;
            foreach(var p in personas){originales[p]=p.transform.position;if(p.GetComponent<NavMeshAgent>().isOnNavMesh)sobreMalla++;if(!p.caminarAntes)estudiando++;}
            Registrar(sobreMalla==personas.Length,"Apariciones en NavMesh="+sobreMalla);
            Registrar(!control.alarmaActiva,"Alarma inicialmente inactiva");
            yield return new WaitForSeconds(12);
            int movidos=0;foreach(var p in personas)if(Vector3.Distance(originales[p],p.transform.position)>.3f)movidos++;
            Registrar(movidos>=8&&estudiando>=4,"Actividad normal: movidos="+movidos+" quietos/estudiando="+estudiando);
            float min=100,max=0;foreach(var p in personas){min=Mathf.Min(min,p.velocidadEvacuacion);max=Mathf.Max(max,p.velocidadEvacuacion);}
            Registrar(max-min>.4f,"Velocidades evacuacion="+min.ToString("F1")+".."+max.ToString("F1"));
            control.ActivarAlarmaPrueba();yield return null;
            int avisados=0;foreach(var p in personas)if(p.alarmaRecibida)avisados++;
            Registrar(avisados==personas.Length,"Transicion alarma="+avisados);
            float t=0;
            while(t<240&&control.Llegaron<personas.Length-1){yield return null;t+=Time.deltaTime;}
            int esperados=0,atascados=0,oeste=0,frente=0;
            foreach(var p in personas)
            {
                if(p.desorientado)esperados++;
                if(p.Atascado)atascados++;
                if(p.pasoPorSalida){if(p.salidaIntermedia.x< -24)oeste++;else frente++;}
                if(!p.Llego&&!p.desorientado)informe+="PENDIENTE "+p.name+" estado="+p.estado+" pos="+p.transform.position+" reintentos="+p.reintentos+" motivo="+p.motivoDetencion+"\n";
            }
            Registrar(control.Llegaron==personas.Length-esperados,"Encuentro="+control.Llegaron+"/"+(personas.Length-esperados)+" tiempo="+t.ToString("F1")+"s");
            Registrar(control.EsperanGuia==1,"Desorientado detenido esperando guia="+control.EsperanGuia);
            Registrar(control.SinRuta==0&&atascados==0,"SinRuta="+control.SinRuta+" atascados="+atascados);
            Registrar(oeste>0&&frente>0,"Salidas usadas: oeste="+oeste+" frontal="+frente);
            int antes=control.Llegaron;control.ActivarAlarmaPrueba();Registrar(control.Llegaron==antes,"Activacion repetida idempotente");

            NavMeshHit hit;
            if(!NavMesh.SamplePosition(new Vector3(-4.2f,0,-24),out hit,.5f,NavMesh.AllAreas)){Registrar(false,"Punto prueba invalida");yield break;}
            prueba=new GameObject("Prueba_Destino_Invalido");prueba.transform.position=hit.position;
            var agent=prueba.AddComponent<NavMeshAgent>();agent.radius=.28f;agent.height=1.8f;
            var motor=prueba.AddComponent<PersonaEvacuando>();var npc=prueba.AddComponent<NPCModulo236>();yield return null;
            bool aceptado=npc.SolicitarRutaControlada(new Vector3(10000,10000,10000));
            yield return new WaitForSeconds(3);
            Registrar(!aceptado&&npc.estado==NPCModulo236.Actividad.SinRuta&&!agent.hasPath,"Destino invalido: detenido sin reintentos infinitos");
            Registrar(!motor.IntentarDestino(new Vector3(float.NaN,0,0)),"Coordenadas no finitas con agente activo: solicitud rechazada");
            agent.enabled=false;
            Registrar(!motor.IntentarDestino(Vector3.zero),"Agente deshabilitado: solicitud rechazada");
        }
        finally
        {
            if(prueba)Destroy(prueba);
            Application.runInBackground=fondoAnterior;Time.timeScale=escalaAnterior;
            ejecutando=false;terminado=true;
            Debug.Log("[Etapa3/Poblacion] "+(aprobado?"PASS":"FAIL")+"\n"+informe);
        }
    }
    void OnDisable(){if(ejecutando){Application.runInBackground=fondoAnterior;Time.timeScale=escalaAnterior;ejecutando=false;}}
}
