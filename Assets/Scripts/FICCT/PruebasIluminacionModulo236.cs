using System.Collections;
using System.Linq;
using System.Text;
using UnityEngine;

public sealed class PruebasIluminacionModulo236 : MonoBehaviour
{
    public bool ejecutando,terminado,aprobado;
    [TextArea(8,30)]public string informe;
    StringBuilder log;
    void Check(bool ok,string detalle){log.AppendLine((ok?"PASS ":"FAIL ")+detalle);if(!ok)aprobado=false;informe=log.ToString();}
    public void Probar(){if(!ejecutando)StartCoroutine(Run());}
    IEnumerator Run()
    {
        ejecutando=true;terminado=false;aprobado=true;log=new StringBuilder();var c=GetComponent<IluminacionEmergenciaModulo236>();
        yield return null;
        Check(!c.EnEmergencia && c.normales.All(l=>l&&l.enabled)&&c.reserva.All(l=>l&&!l.enabled),"Normal: normales encendidas, reserva apagada");
        Check(c.senales.All(s=>s&&s.panel&&s.texto&&s.Actual==SenalEmergenciaModulo236.Estado.Normal),"Senales normales y referencias completas: "+c.senales.Length);
        Check(c.fuego.Length==5&&c.independientes.Length==1,"Clasificacion: cinco luces de fuego y sol independientes");
        Check(c.senales.All(s=>s.panel.sharedMaterial.shader.isSupported),"Shader Graph soportado por el pipeline activo");
        var mats=c.senales.Select(s=>s.panel.sharedMaterial).Distinct().ToArray();var old=mats.Select(m=>m.GetFloat("_Emergencia")).ToArray();
        c.emergencia.evacuacion.ActivarAlarmaPrueba();yield return null;yield return new WaitForEndOfFrame();
        Check(c.EnEmergencia&&c.normales.All(l=>!l.enabled)&&c.reserva.All(l=>l.enabled),"Alarma: corte normal y reserva activa");
        Check(c.senales.All(s=>s.Actual==SenalEmergenciaModulo236.Estado.Emergencia),"Todas las senales cambian a emergencia");
        Check(c.fuego.Count(l=>l.enabled)>=2&&c.independientes.All(l=>l.enabled),"Fuego inicial y sol conservados");
        var block=new MaterialPropertyBlock();c.senales[0].panel.GetPropertyBlock(block);
        Check(block.GetFloat("_Emergencia")==1&&block.GetFloat("_Pulso")>=.79f,"Estado aplicado por renderer, pulso nunca negro");
        c.emergencia.BloquearRuta();yield return null;yield return new WaitForEndOfFrame();
        Check(c.OesteBloqueado&&c.senales.Where(s=>s.dependeSalidaOeste).All(s=>s.Actual==SenalEmergenciaModulo236.Estado.Bloqueada&&s.texto.text.Contains("BLOQUEADA")),"Oeste bloqueada con texto explicito");
        Check(c.senales.Where(s=>!s.dependeSalidaOeste).All(s=>s.Actual==SenalEmergenciaModulo236.Estado.Emergencia),"Resto orienta por ruta disponible");
        Check(c.emergencia.estado==Modulo236Emergencia.Estado.EmergenciaActiva,"Fuegos grandes no se muestran controlados");
        Check(mats.Select((m,i)=>m.GetFloat("_Emergencia")==old[i]).All(x=>x),"Materiales compartidos sin cambios persistentes");
        c.enabled=false;yield return null;
        Check(c.normales.All(l=>l.enabled)&&c.reserva.All(l=>!l.enabled)&&c.senales.All(s=>s.Actual==SenalEmergenciaModulo236.Estado.Normal),"Desactivar controlador restaura luces y senales originales");
        c.enabled=true;yield return null;yield return new WaitForEndOfFrame();
        Check(c.EnEmergencia&&c.OesteBloqueado,"Reactivar conserva la emergencia aun en resultados");
        log.AppendLine("Inventario: normales="+c.normales.Length+", reserva="+c.reserva.Length+", fuego="+c.fuego.Length+", independientes="+c.independientes.Length);
        terminado=true;ejecutando=false;informe=log.ToString();
    }
}
