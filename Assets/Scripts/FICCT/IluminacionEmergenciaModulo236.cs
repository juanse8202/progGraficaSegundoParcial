using UnityEngine;
using UnityEngine.Rendering;

[DefaultExecutionOrder(100)]
public sealed class IluminacionEmergenciaModulo236 : MonoBehaviour
{
    public Modulo236Emergencia emergencia;
    public Light[] normales, reserva, fuego, independientes;
    public Renderer[] panelesNormales;
    public SenalEmergenciaModulo236[] senales;
    public bool EnEmergencia { get; private set; }
    public bool OesteBloqueado { get; private set; }
    bool[] encendidas;
    MaterialPropertyBlock[] panelesOriginales;
    AmbientMode modo; Color ambiente, cielo, ecuador, suelo; float intensidad;
    bool capturado;
    void Awake()
    {
        encendidas = new bool[normales.Length];
        for (int i=0;i<normales.Length;i++) if(normales[i]) encendidas[i]=normales[i].enabled;
        panelesOriginales=new MaterialPropertyBlock[panelesNormales.Length];
        for(int i=0;i<panelesNormales.Length;i++) { panelesOriginales[i]=new MaterialPropertyBlock(); if(panelesNormales[i])panelesNormales[i].GetPropertyBlock(panelesOriginales[i]); }
        modo=RenderSettings.ambientMode; ambiente=RenderSettings.ambientLight; intensidad=RenderSettings.ambientIntensity;
        cielo=RenderSettings.ambientSkyColor; ecuador=RenderSettings.ambientEquatorColor; suelo=RenderSettings.ambientGroundColor;
        capturado=true; Aplicar(false,false);
    }
    void LateUpdate()
    {
        bool alarma=emergencia && emergencia.estado!=Modulo236Emergencia.Estado.Normal;
        bool bloqueo=alarma && emergencia.rutaBloqueada;
        if(alarma!=EnEmergencia || bloqueo!=OesteBloqueado)Aplicar(alarma,bloqueo);
        foreach(var s in senales)if(s)s.Mostrar(alarma,bloqueo);
    }
    void Aplicar(bool alarma,bool bloqueo)
    {
        EnEmergencia=alarma; OesteBloqueado=bloqueo;
        for(int i=0;i<normales.Length;i++)if(normales[i])normales[i].enabled=!alarma && encendidas[i];
        foreach(var l in reserva)if(l)l.enabled=alarma;
        if(alarma) { RenderSettings.ambientMode=AmbientMode.Flat; RenderSettings.ambientLight=new Color(.13f,.16f,.20f); RenderSettings.ambientIntensity=1; }
        else RestaurarAmbiente();
        for(int i=0;i<panelesNormales.Length;i++)if(panelesNormales[i]) {
            if(!alarma){panelesNormales[i].SetPropertyBlock(panelesOriginales[i]);continue;}
            var b=new MaterialPropertyBlock();panelesNormales[i].GetPropertyBlock(b);b.SetColor("_BaseColor",new Color(.19f,.20f,.21f));b.SetColor("_EmissionColor",Color.black);panelesNormales[i].SetPropertyBlock(b);
        }
        foreach(var s in senales)if(s)s.Mostrar(alarma,bloqueo);
    }
    void RestaurarAmbiente() { RenderSettings.ambientMode=modo;RenderSettings.ambientLight=ambiente;RenderSettings.ambientSkyColor=cielo;RenderSettings.ambientEquatorColor=ecuador;RenderSettings.ambientGroundColor=suelo;RenderSettings.ambientIntensity=intensidad; }
    void OnDisable()
    {
        if(!capturado)return;
        Aplicar(false,false);
        foreach(var s in senales)if(s)s.Restaurar();
    }
}
