using System.Collections;
using UnityEngine;
using UnityEngine.AI;

public sealed class PruebasEmergenciaModulo236 : MonoBehaviour
{
    public bool ejecutando, terminado, aprobado;
    [TextArea(12, 45)] public string informe;
    void Registrar(bool ok, string texto) { aprobado &= ok; informe += (ok ? "PASS " : "FAIL ") + texto + "\n"; }
    public void Probar() { if (Application.isPlaying && !ejecutando) StartCoroutine(Pruebas()); }
    IEnumerator Pruebas()
    {
        ejecutando = true; terminado = false; aprobado = true; informe = "";
        bool fondo = Application.runInBackground; float escala = Time.timeScale;
        Application.runInBackground = true; Time.timeScale = 6;
        var em = GetComponent<Modulo236Emergencia>(); var player = GameObject.Find("Jugador");
        var motor = player.GetComponent<ControladorPrimeraPersona>(); bool motorAntes = motor.enabled;
        var exposure = player.GetComponent<ExposicionModulo236>(); bool exposicionAntes = exposure.enabled;
        var ext = player.GetComponent<ExtintorModulo236>(); bool extAntes = ext.enabled;
        var salud = player.GetComponent<SaludJugador>(); var cam = Camera.main;
        var original = player.transform.position; var giro = player.transform.rotation; var giroCam = cam.transform.localRotation;
        motor.enabled = false; exposure.enabled = false; ext.enabled = false;
        try
        {
            yield return null;
            bool humo;
            Registrar(em.estado == Modulo236Emergencia.Estado.Normal && em.Activos == 0 && !em.alarma.isPlaying && !em.rutaBloqueada, "Estado normal sin fuego/alarma/bloqueo");
            Registrar(em.DanoEn(new Vector3(6, 0, -4), false, out humo) == 0 && salud.Vida == 100, "Sin dano antes de emergencia");
            motor.Teletransportar(new Vector3(0, .05f, -15)); Physics.SyncTransforms();
            Registrar(!ext.Recoger(), "Extintor no se recoge a distancia");
            motor.Teletransportar(new Vector3(-17.8f, .05f, 0)); Physics.SyncTransforms();
            Registrar(ext.Recoger() && ext.equipado && !ext.recogida.gameObject.activeSelf, "Recogida E por proximidad y linea libre");
            em.evacuacion.ActivarAlarmaPrueba(); em.evacuacion.ActivarAlarmaPrueba(); em.IniciarEmergencia();
            yield return null;
            Registrar(em.activaciones == 1 && em.Activos == 2 && em.alarma.isPlaying && em.evacuacion.alarmaActiva, "Alarma unica, dos focos iniciales y evacuacion");
            var small = em.focos[0]; float antes = small.Restante;
            motor.Teletransportar(new Vector3(6, .05f, 3)); cam.transform.LookAt(small.transform.position + Vector3.up * .85f); Physics.SyncTransforms();
            ext.Disparar(.1f); Registrar(small.Restante == antes, "Extintor sin efecto fuera de alcance");
            motor.Teletransportar(new Vector3(6, .05f, -1)); cam.transform.LookAt(small.transform.position + Vector3.up * .85f); Physics.SyncTransforms();
            var probe = GameObject.CreatePrimitive(PrimitiveType.Cube); probe.name = "Sonda_Temporal_Oclusion_Extintor"; probe.layer = 6;
            probe.transform.position = cam.transform.position + cam.transform.forward * 1.1f; probe.transform.localScale = Vector3.one * .5f; Physics.SyncTransforms();
            ext.Disparar(.1f); Registrar(small.Restante == antes, "Raycast respeta obstaculo entre jugador y fuego");
            Destroy(probe); yield return null; Physics.SyncTransforms();
            float pie = em.DanoEn(small.transform.position + Vector3.right * 1.8f, false, out humo);
            float bajo = em.DanoEn(small.transform.position + Vector3.right * 1.8f, true, out humo);
            Registrar(pie == 10 && bajo == 3 && bajo < pie, "Dano humo: de pie10/s, agachado3/s");
            motor.Teletransportar(small.transform.position + new Vector3(1.8f, .05f, 0)); exposure.enabled = true;
            float vidaAntes = salud.Vida; yield return new WaitForSeconds(.25f); exposure.enabled = false;
            Registrar(salud.Vida < vidaAntes && exposure.EnHumo && salud.Vida > 0, "Exposicion real al humo reduce SaludJugador");
            Registrar(exposure.CambiarPostura(true) && player.GetComponent<CharacterController>().height < 1.2f && cam.transform.localPosition.y < 1, "Postura agachada ajusta collider y camara");
            Registrar(exposure.CambiarPostura(false), "Recuperacion de postura en espacio libre");
            motor.Teletransportar(new Vector3(6, .05f, -1)); cam.transform.LookAt(small.transform.position + Vector3.up * .85f); Physics.SyncTransforms();
            int aciertos = 0; for (int i = 0; i < 30 && small.Encendido; i++) if (ext.Disparar(.1f)) aciertos++;
            Registrar(aciertos > 0 && small.Extinguido && !small.Encendido && !small.obstaculo.enabled && small.GetComponentInChildren<Light>().enabled == false,
                "Fuego pequeno apagado por raycast; retira luz, dano y carving. Aciertos=" + aciertos);
            Registrar(em.DanoEn(small.transform.position, false, out humo) == 0 && !humo, "Foco apagado no produce dano ni humo");
            var large = em.focos[1]; antes = large.Restante;
            motor.Teletransportar(large.transform.position + new Vector3(0, .05f, 3)); cam.transform.LookAt(large.transform.position + Vector3.up * .85f); Physics.SyncTransforms();
            Registrar(!ext.Disparar(.1f) && ext.mensaje.Contains("Fuego grande") && large.Encendido && large.Restante == antes, "Fuego grande no apagable con extintor");
            Registrar(em.estado == Modulo236Emergencia.Estado.EmergenciaActiva, "Apagar un foco no declara toda emergencia controlada");
            cam.transform.rotation = Quaternion.Euler(-80, 0, 0);
            for (int i = 0; i < 170 && ext.carga > 0; i++) ext.Disparar(.1f);
            int solicitudes = ext.solicitudes; Registrar(ext.carga <= 0 && !ext.Disparar(.1f) && ext.solicitudes == solicitudes, "Agotamiento de carga sin descargas adicionales");
            motor.Teletransportar(new Vector3(-18, .05f, -12));
            NavMeshHit muestraBloqueo; bool antesCarve = NavMesh.SamplePosition(new Vector3(-24, 0, 0), out muestraBloqueo, .15f, NavMesh.AllAreas);
            em.BloquearRuta(); yield return new WaitForSeconds(1);
            bool despuesCarve = NavMesh.SamplePosition(new Vector3(-24, 0, 0), out muestraBloqueo, .15f, NavMesh.AllAreas);
            Registrar(antesCarve && !despuesCarve, "Carving retira del NavMesh el centro de la salida bloqueada");
            Registrar(em.rutaBloqueada && em.bloqueoOeste.activeSelf && em.bloqueoOeste.GetComponent<NavMeshObstacle>().carving && em.replanificados > 0,
                "Bloqueo carve activo y NPC redirigidos=" + em.replanificados);
            var path = new NavMeshPath();
            Registrar(NavMesh.CalculatePath(new Vector3(-18, 0, 0), new Vector3(-18, 0, -12), NavMesh.AllAreas, path) && path.status == NavMeshPathStatus.PathComplete, "Salida frontal alternativa mantiene ruta completa");
            float limite = Time.time + 190;
            while (Time.time < limite && em.evacuacion.Llegaron < 23) yield return null;
            Registrar(em.evacuacion.Llegaron == 23 && em.evacuacion.EsperanGuia == 1 && em.evacuacion.SinRuta == 0,
                "Evacuacion con incendio/bloqueo: llegaron=" + em.evacuacion.Llegaron + "/23; espera guia=" + em.evacuacion.EsperanGuia + "; SinRuta=" + em.evacuacion.SinRuta);
            int creados = 0; foreach (var foco in em.focos) if (foco.FueEncendido) creados++;
            Registrar(creados == 5 && em.focos.Length == 5 && large.Crecimiento <= 1, "Propagacion temporizada acotada a cinco focos; crecimiento limitado");
            salud.RecibirDano(float.NaN); Registrar(!salud.Derrotado, "Dano no finito rechazado");
            salud.RecibirDano(200); Registrar(salud.Derrotado && !motor.enabled && salud.Vida == 0, "Sin vida desactiva movimiento y muestra reinicio");
        }
        finally
        {
            motor.Teletransportar(original); player.transform.rotation = giro; cam.transform.localRotation = giroCam;
            if (!salud.Derrotado) motor.enabled = motorAntes;
            exposure.enabled = exposicionAntes; ext.enabled = extAntes;
            Application.runInBackground = fondo; Time.timeScale = escala;
            ejecutando = false; terminado = true;
            Debug.Log("[Etapa4/Pruebas] " + (aprobado ? "PASS" : "FAIL") + "\n" + informe);
        }
    }
}
