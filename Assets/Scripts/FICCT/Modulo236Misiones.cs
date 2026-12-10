using UnityEngine;
using UnityEngine.AI;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public sealed class Modulo236Misiones : MonoBehaviour
{
    public Modulo236Emergencia emergencia;
    public Transform jugador;
    public SaludJugador salud;
    public ExtintorModulo236 extintor;
    public ExposicionModulo236 exposicion;
    public InteraccionJugadorModulo236 interaccion;
    public Transform pulsador;
    public RescatableModulo236[] personas;
    public bool PulsadorUsado { get; private set; }
    public bool Finalizado { get; private set; }
    public bool Exito { get; private set; }
    public bool Iniciado { get; private set; }
    public string motivoFinal;
    public int numeroFinalizaciones;
    float inicio, tiempoFinal;
    bool reiniciando;
    int misionesFinales;
    public float Tiempo => Iniciado ? (Finalizado ? tiempoFinal : Time.time - inicio) : 0;
    public int Rescatadas { get { int n = 0; foreach (var p in personas) if (p && !p.esGuia && p.A_Salvo) n++; return n; } }
    public bool GuiaASalvo { get { foreach (var p in personas) if (p && p.esGuia) return p.A_Salvo; return false; } }
    public bool JugadorEnEncuentro => EnEncuentro(jugador.position);
    public int MisionesCumplidas => Finalizado ? misionesFinales : (PulsadorUsado ? 1 : 0) + (Rescatadas == 3 ? 1 : 0) + (GuiaASalvo ? 1 : 0) + (JugadorEnEncuentro && !salud.Derrotado ? 1 : 0);
    void OnEnable() { if (emergencia) emergencia.evacuacion.alActivarAlarma.AddListener(RegistrarInicio); }
    void OnDisable() { if (emergencia) emergencia.evacuacion.alActivarAlarma.RemoveListener(RegistrarInicio); }
    void RegistrarInicio() { if (Iniciado) return; Iniciado = true; inicio = Time.time; }
    public bool ActivarPulsador()
    {
        if (Finalizado || PulsadorUsado || salud.Derrotado) return false;
        PulsadorUsado = true; emergencia.evacuacion.ActivarAlarmaPrueba();
        if (emergencia.evacuacion.alarmaActiva) RegistrarInicio();
        return true;
    }
    public bool EnEncuentro(Vector3 posicion)
    {
        return Mathf.Abs(posicion.y) < 1 && posicion.x >= -6 && posicion.x <= 6 && posicion.z >= -26 && posicion.z <= -20;
    }
    public void EvaluarObjetivos()
    {
        if (Finalizado) return;
        if (salud.Derrotado) { Finalizar(false, "El jugador perdio toda su vida."); return; }
        if (Iniciado && PulsadorUsado && Rescatadas == 3 && GuiaASalvo && JugadorEnEncuentro)
            Finalizar(true, "Personas a salvo, pulsador activado y jugador en el punto de encuentro.");
    }
    void Finalizar(bool exito, string motivo)
    {
        if (Finalizado) return;
        misionesFinales = MisionesCumplidas; tiempoFinal = Tiempo; Finalizado = true; Exito = exito; motivoFinal = motivo; numeroFinalizaciones++;
        jugador.GetComponent<ControladorPrimeraPersona>().enabled = false; extintor.enabled = false; exposicion.enabled = false;
        if (extintor.descarga) extintor.descarga.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        emergencia.enabled = false;
        foreach (var audio in emergencia.GetComponentsInChildren<AudioSource>()) audio.Stop();
        foreach (var fuego in emergencia.GetComponentsInChildren<Fuego>()) fuego.enabled = false;
        foreach (var particula in emergencia.GetComponentsInChildren<ParticleSystem>()) particula.Pause(true);
        foreach (var npc in emergencia.evacuacion.personas) if (npc) npc.enabled = false;
        foreach (var agente in FindObjectsByType<NavMeshAgent>()) if (agente.isActiveAndEnabled && agente.isOnNavMesh) { agente.ResetPath(); agente.isStopped = true; }
        Cursor.lockState = CursorLockMode.None; Cursor.visible = true;
    }
    public void Reiniciar()
    {
        if (reiniciando) return; reiniciando = true;
        Time.timeScale = 1; SceneManager.LoadScene(SceneManager.GetActiveScene().path);
    }
    void Update()
    {
        if (Keyboard.current != null && Keyboard.current.rKey.wasPressedThisFrame) { Reiniciar(); return; }
        EvaluarObjetivos();
    }
    string ObjetivoActual()
    {
        if (!PulsadorUsado) return "Activa el pulsador de alarma junto a la entrada del Centro Interno.";
        if (Rescatadas < 3) return "Ayuda con E a las personas de los pisos 1, 2 y 3 y llevalas al encuentro.";
        if (!GuiaASalvo) return "Guia a la persona del descanso del piso 2 hasta el encuentro.";
        return "Llega con vida al punto de encuentro frente a la fachada.";
    }
    static string Reloj(float tiempo) { int s = Mathf.FloorToInt(tiempo); return (s / 60).ToString("D2") + ":" + (s % 60).ToString("D2"); }
    void OnGUI()
    {
        if (!Application.isPlaying) return;
        if (Event.current.type == EventType.KeyDown && Event.current.keyCode == KeyCode.R) { Event.current.Use(); Reiniciar(); return; }
        var matriz = GUI.matrix; GUI.matrix = Matrix4x4.TRS(Vector3.zero, Quaternion.identity, new Vector3(Screen.width / 1280f, Screen.height / 720f, 1));
        var normal = new GUIStyle(GUI.skin.label) { fontSize = 17, wordWrap = true };
        var titulo = new GUIStyle(normal) { fontSize = 22, fontStyle = FontStyle.Bold };
        if (exposicion.EnHumo && !Finalizado) { GUI.color = new Color(.12f, .10f, .08f, exposicion.Agachado ? .12f : .25f); GUI.DrawTexture(new Rect(0, 0, 1280, 720), Texture2D.whiteTexture); }
        GUI.color = Color.white;
        if (!Finalizado)
        {
        GUI.Box(new Rect(16, 16, 800, 98), "");
        GUI.Label(new Rect(30, 24, 775, 30), "FICCT / MODULO 236 - SIMULACRO", titulo);
        GUI.Label(new Rect(30, 58, 775, 48), "WASD / raton: recorrer | Shift: correr | Ctrl: agacharse\nE: interactuar | clic: extintor | R: reiniciar todo | F8: alarma de prueba", normal);
        GUI.Box(new Rect(832, 16, 432, 98), "");
        GUI.Label(new Rect(846, 25, 407, 78), "Vida: " + salud.Vida.ToString("F0") + "/100 | " + (exposicion.Agachado ? "Agachado" : "De pie") + "\nExtintor: " + (extintor.equipado ? extintor.carga.ToString("F1") + " s" : "sin recoger") + "\n" + (exposicion.EnHumo ? "HUMO: agachate y busca una salida" : "Sin exposicion al humo"), normal);
        GUI.Box(new Rect(16, 128, 680, 154), "");
        GUI.Label(new Rect(30, 137, 650, 26), "OBJETIVOS | Tiempo desde la alarma: " + Reloj(Tiempo), titulo);
        GUI.Label(new Rect(30, 172, 650, 42), "Pulsador: " + (PulsadorUsado ? "activado" : "pendiente") + " | Salvadas: " + Rescatadas + "/3\nPersona desorientada: " + (GuiaASalvo ? "a salvo" : "pendiente") + " | Misiones: " + MisionesCumplidas + "/4", normal);
        GUI.Label(new Rect(30, 222, 650, 51), ObjetivoActual(), normal);
        GUI.Box(new Rect(16, 626, 1248, 78), "");
        GUI.Label(new Rect(30, 634, 1220, 55), (interaccion.seleccionado ? interaccion.seleccionado.Descripcion(this) : "Mira un pulsador, un extintor o una persona cercana para interactuar.") + "\n" + (emergencia.rutaBloqueada ? "Salida oeste bloqueada: utiliza la salida frontal al patio." : "Fuegos grandes no apagables: evita el peligro y busca una ruta segura."), normal);
        GUI.Label(new Rect(635, 347, 25, 25), "+", titulo);
        }
        if (Finalizado)
        {
            GUI.color = new Color(0, 0, 0, .93f); GUI.DrawTexture(new Rect(0, 0, 1280, 720), Texture2D.whiteTexture); GUI.color = Color.white;
            GUI.color = new Color(.035f, .055f, .08f, 1); GUI.DrawTexture(new Rect(280, 150, 720, 420), Texture2D.whiteTexture); GUI.color = Color.white;
            GUI.Box(new Rect(280, 150, 720, 420), "");
            GUI.Label(new Rect(310, 178, 660, 40), Exito ? "SIMULACRO COMPLETADO - EXITO" : "SIMULACRO FINALIZADO - FRACASO", titulo);
            GUI.Label(new Rect(310, 235, 660, 205), "Tiempo de evacuacion: " + Reloj(tiempoFinal) + " (desde la alarma)\nPersonas salvadas: " + Rescatadas + "/3\nPersona desorientada: " + (GuiaASalvo ? "guiada a salvo" : "no llego al encuentro") + "\nMisiones cumplidas: " + MisionesCumplidas + "/4\n\n" + motivoFinal, normal);
            if (GUI.Button(new Rect(450, 477, 380, 55), "REINICIAR SIMULACRO (R)")) Reiniciar();
        }
        GUI.matrix = matriz;
    }
}
