using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Events;

public sealed class Modulo236Evacuacion : MonoBehaviour
{
    public bool interfazCentralizada;
    public Transform puntoEncuentro;
    public NPCModulo236[] personas;
    public bool alarmaActiva;
    public UnityEvent alActivarAlarma=new UnityEvent();
    public int Llegaron {get{int n=0;foreach(var p in personas)if(p&&p.Llego)n++;return n;}}
    public int EsperanGuia {get{int n=0;foreach(var p in personas)if(p&&p.estado==NPCModulo236.Actividad.EsperandoGuia)n++;return n;}}
    public int SinRuta {get{int n=0;foreach(var p in personas)if(p&&p.estado==NPCModulo236.Actividad.SinRuta)n++;return n;}}
    void Awake(){personas=GetComponentsInChildren<NPCModulo236>(true);}
    void Update(){if(Keyboard.current!=null&&Keyboard.current.f8Key.wasPressedThisFrame)ActivarAlarmaPrueba();}
    [ContextMenu("PRUEBA: activar alarma (solo Play)")]
    public void ActivarAlarmaPrueba()
    {
        if(!Application.isPlaying||alarmaActiva)return;
        alarmaActiva=true;foreach(var p in personas)if(p&&p.isActiveAndEnabled)p.RecibirAlarma();
        alActivarAlarma.Invoke();Debug.Log("[Etapa3] Alarma de prueba activada");
    }
    void OnGUI()
    {
        if(interfazCentralizada)return;
        if(!Application.isPlaying||personas==null)return;
        var box=new Rect(18,Screen.height-85,600,67);
        GUI.Box(box,"");
        GUI.Label(new Rect(box.x+10,box.y+8,580,24),"HERRAMIENTA DE PRUEBA - ETAPA 3 | F8: activar alarma");
        GUI.Label(new Rect(box.x+10,box.y+32,580,25),alarmaActiva?
            "Evacuados: "+Llegaron+"/"+personas.Length+" | Esperan guia: "+EsperanGuia+" | Sin ruta: "+SinRuta:
            "Actividad normal | "+personas.Length+" personas | Alarma inactiva");
    }
}
