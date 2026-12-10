using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public sealed class PruebasRescatesModulo236 : MonoBehaviour
{
    public bool ejecutando, terminado, aprobado;
    [TextArea(12, 50)] public string informe;
    Modulo236Misiones m;
    ControladorPrimeraPersona motor;
    Camera cam;
    void Registrar(bool ok, string texto) { aprobado &= ok; informe += (ok ? "PASS " : "FAIL ") + texto + "\n"; }
    public void Probar() { if (Application.isPlaying && !ejecutando) StartCoroutine(Verificar()); }
    void Colocar(Vector3 posicion, Vector3 mirar)
    {
        motor.Teletransportar(posicion); cam.transform.LookAt(mirar); Physics.SyncTransforms();
    }
    bool CercaDe(RescatableModulo236 persona)
    {
        foreach (var d in new[] { Vector3.forward, Vector3.back, Vector3.left, Vector3.right })
        {
            NavMeshHit hit; var punto = persona.transform.position + d * 1.7f;
            if (!NavMesh.SamplePosition(punto, out hit, .35f, NavMesh.AllAreas) || Mathf.Abs(hit.position.y - persona.transform.position.y) > .3f) continue;
            if (Physics.CheckCapsule(hit.position + Vector3.up * .4f, hit.position + Vector3.up * 1.45f, .3f, 1 << 6, QueryTriggerInteraction.Ignore)) continue;
            Colocar(hit.position + Vector3.up * .05f, persona.transform.position + Vector3.up);
            var target = m.interaccion.Buscar(); if (target && target.persona == persona) return true;
        }
        return false;
    }
    IEnumerator Verificar()
    {
        ejecutando = true; terminado = false; aprobado = true; informe = "";
        m = GetComponent<Modulo236Misiones>(); motor = m.jugador.GetComponent<ControladorPrimeraPersona>(); cam = Camera.main;
        bool fondo = Application.runInBackground; float escala = Time.timeScale;
        Application.runInBackground = true; Time.timeScale = 6;
        motor.enabled = false; m.exposicion.enabled = false; m.extintor.enabled = false; m.interaccion.enabled = false;
        var recorrido = m.jugador.GetComponent<Modulo236Recorrido>(); bool antesRecorrido = recorrido.enabled; recorrido.enabled = false;
        try
        {
            yield return null;
            int nuevos = 0; foreach (var p in m.personas) if (!p.esGuia) nuevos++;
            Registrar(m.emergencia.evacuacion.personas.Length == 24 && nuevos == 3 && m.personas.Length == 4, "Poblacion original24, rescatables adicionales3 y guia original1");
            Registrar(!m.PulsadorUsado && !m.Iniciado && m.Rescatadas == 0 && !m.GuiaASalvo && !m.Finalizado, "Objetivos iniciales vacios");
            Colocar(new Vector3(-17.8f, .05f, 0), m.extintor.recogida.position);
            int acciones = m.interaccion.accionesRealizadas;
            Registrar(m.interaccion.IntentarInteraccion() && m.extintor.equipado && m.interaccion.accionesRealizadas == acciones + 1 && !m.PulsadorUsado, "E ejecuta una sola accion: recoger extintor");
            var guia = m.personas[3]; Registrar(CercaDe(guia) && !m.interaccion.IntentarInteraccion(), "Guia no comienza antes de la alarma");
            m.emergencia.evacuacion.ActivarAlarmaPrueba(); yield return null;
            Registrar(m.Iniciado && !m.PulsadorUsado && m.emergencia.activaciones == 1, "F8 inicia tiempo/emergencia sin completar pulsador");
            Colocar(new Vector3(-10, .05f, .35f), m.pulsador.position);
            Registrar(!m.interaccion.IntentarInteraccion() && !m.PulsadorUsado, "Pulsador no se activa atravesando su muro");
            Colocar(new Vector3(-14.1f, .05f, .35f), m.pulsador.position);
            acciones = m.interaccion.accionesRealizadas;
            Registrar(m.interaccion.IntentarInteraccion() && m.PulsadorUsado && m.emergencia.activaciones == 1 && m.interaccion.accionesRealizadas == acciones + 1, "Pulsador real completa mision sin duplicar alarma ni recoger otro objeto");
            Registrar(!m.interaccion.IntentarInteraccion() && m.interaccion.accionesRealizadas == acciones + 1, "Pulsador repetido idempotente");
            Colocar(new Vector3(0, .05f, -23), new Vector3(0, 1, -22)); m.EvaluarObjetivos();
            Registrar(!m.Finalizado && m.Rescatadas == 0, "Llegar al encuentro con tareas pendientes permite continuar");
            Registrar(CercaDe(m.personas[0]), "Primera persona tiene aproximacion accesible");
            var muro = GameObject.CreatePrimitive(PrimitiveType.Cube); muro.name = "Sonda_Temporal_Oclusion_Rescate"; muro.layer = 6;
            muro.transform.position = (cam.transform.position + m.personas[0].transform.position + Vector3.up) * .5f; muro.transform.localScale = new Vector3(.8f, 1.5f, .8f); Physics.SyncTransforms();
            Registrar(!m.interaccion.IntentarInteraccion() && m.personas[0].estado == RescatableModulo236.Situacion.EsperandoAyuda, "E no rescata a traves de un obstaculo");
            Destroy(muro); yield return null;
            foreach (var persona in m.personas)
            {
                bool cerca = CercaDe(persona); bool ayudada = cerca && m.interaccion.IntentarInteraccion();
                Registrar(ayudada && persona.estado == RescatableModulo236.Situacion.Siguiendo, "Interaccion real inicia seguimiento: " + persona.identificador);
                acciones = m.interaccion.accionesRealizadas;
                Registrar(!m.interaccion.IntentarInteraccion() && m.interaccion.accionesRealizadas == acciones, "Interaccion repetida no duplica seguidor: " + persona.identificador);
                yield return null;
            }
            Registrar(m.Rescatadas == 0 && !m.GuiaASalvo, "Ayudar no cuenta como rescate antes del encuentro");
            Colocar(new Vector3(0, 30, 0), new Vector3(0, 31, 2)); yield return new WaitForSeconds(9);
            bool controlado = true; foreach (var persona in m.personas) controlado &= persona.estado == RescatableModulo236.Situacion.EsperandoRuta && persona.reintentos == 3;
            Registrar(controlado, "Destino fuera de NavMesh: espera controlada tras tres reintentos, sin sacar seguidores del NavMesh");
            foreach (var persona in m.personas) Registrar(CercaDe(persona) && m.interaccion.IntentarInteraccion(), "E recupera seguimiento por ruta segura: " + persona.identificador);
            Registrar(m.Rescatadas == 0 && !m.GuiaASalvo, "Reintentar no duplica contadores");
            Colocar(new Vector3(-13.5f, 12.05f, 3.3f), new Vector3(-13.5f, 12, 5));
            var ruta = new List<Vector3>();
            for (int l = 3; l > 0; l--)
            {
                float y = l * Modulo236Dimensiones.AlturaPiso;
                ruta.Add(new Vector3(-13.5f, y - 2, 7.9f)); ruta.Add(new Vector3(-16.5f, y - 2, 7.9f)); ruta.Add(new Vector3(-16.5f, y - 4, 3.5f));
                if (l > 1) ruta.Add(new Vector3(-13.5f, y - 4, 3.5f));
            }
            ruta.Add(new Vector3(-16.5f, 0, 0)); ruta.Add(new Vector3(-18, 0, -12)); ruta.Add(new Vector3(0, 0, -23));
            yield return Recorrer(ruta);
            float limite = Time.time + 220;
            while (!m.Finalizado && Time.time < limite) yield return null;
            foreach (var persona in m.personas) Registrar(persona.A_Salvo && persona.distanciaRecorrida > 10 && persona.rutasSolicitadas > 0,
                persona.identificador + " al encuentro con NavMesh, recorrido=" + persona.distanciaRecorrida.ToString("F1") + "m, rutas=" + persona.rutasSolicitadas + ", estado=" + persona.estado);
            Registrar(m.emergencia.rutaBloqueada, "Seguidores evacuan con salida oeste bloqueada");
            Registrar(m.Finalizado && m.Exito && m.Rescatadas == 3 && m.GuiaASalvo && m.MisionesCumplidas == 4 && m.Tiempo > 0, "Resultados de exito: rescates3/3, guia1/1, misiones4/4 y tiempo positivo");
            m.EvaluarObjetivos(); Registrar(m.numeroFinalizaciones == 1 && !m.interaccion.IntentarInteraccion(), "Finalizacion unica y sin nuevas interacciones");
        }
        finally
        {
            if (!m.Finalizado) { motor.enabled = true; m.exposicion.enabled = true; m.extintor.enabled = true; m.interaccion.enabled = true; }
            recorrido.enabled = antesRecorrido; Application.runInBackground = fondo; Time.timeScale = escala;
            ejecutando = false; terminado = true; Debug.Log("[Etapa5/Pruebas] " + (aprobado ? "PASS" : "FAIL") + "\n" + informe);
        }
    }
    IEnumerator Recorrer(List<Vector3> ruta)
    {
        var cc = m.jugador.GetComponent<CharacterController>(); int index = 0; float limite = Time.time + 150;
        while (index < ruta.Count && Time.time < limite && !m.Finalizado)
        {
            float presupuesto = 3.2f * Time.deltaTime;
            for (int k = 0; k < 40 && presupuesto > 0 && index < ruta.Count; k++)
            {
                Vector3 d = ruta[index] - cc.transform.position; Vector3 h = new Vector3(d.x, 0, d.z);
                if (h.magnitude < .14f && Mathf.Abs(d.y) < .32f) { index++; continue; }
                float paso = Mathf.Min(.065f, presupuesto); cc.Move(Vector3.ClampMagnitude(h, paso) + Vector3.down * .10f); presupuesto -= paso;
            }
            yield return null;
        }
        Registrar(index == ruta.Count, "Jugador baja escalera y sale sin teletransportes entre puntos: " + index + "/" + ruta.Count);
    }
    public void ProbarDerrota()
    {
        m = GetComponent<Modulo236Misiones>(); m.emergencia.evacuacion.ActivarAlarmaPrueba(); m.salud.RecibirDano(200); m.EvaluarObjetivos();
        aprobado = m.Finalizado && !m.Exito && m.numeroFinalizaciones == 1 && !m.interaccion.IntentarInteraccion() && !m.extintor.Disparar(.1f);
        terminado = true; informe = (aprobado ? "PASS " : "FAIL ") + "Derrota centralizada, acciones bloqueadas y reinicio disponible\n";
    }
}
