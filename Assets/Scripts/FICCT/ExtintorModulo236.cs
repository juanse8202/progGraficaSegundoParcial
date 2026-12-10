using System;
using UnityEngine;
using UnityEngine.InputSystem;

public sealed class ExtintorModulo236 : MonoBehaviour
{
    public bool interaccionCentralizada;
    public bool interfazCentralizada;
    public Modulo236Misiones misiones;
    public Camera vista;
    public Transform recogida;
    public GameObject modeloMano;
    public ParticleSystem descarga;
    public AudioSource sonido;
    public SaludJugador salud;
    public float capacidad = 15;
    public float alcance = 4;
    public float eficacia = 32;
    public float carga;
    public bool equipado;
    public string mensaje = "Extintor disponible junto a la escalera, planta baja";
    public int solicitudes;
    void Awake() { carga = capacidad; equipado = false; modeloMano.SetActive(false); }
    public bool Recoger()
    {
        if (equipado || !recogida || Vector3.Distance(vista.transform.position, recogida.position) > 2.3f) return false;
        RaycastHit pared;
        if (Physics.Linecast(vista.transform.position, recogida.position, out pared, 1 << 6, QueryTriggerInteraction.Ignore)) return false;
        equipado = true; recogida.gameObject.SetActive(false); modeloMano.SetActive(true); mensaje = "Extintor listo"; return true;
    }
    public bool Disparar(float segundos)
    {
        if ((misiones && misiones.Finalizado) || !equipado || carga <= 0 || salud.Derrotado || !float.IsFinite(segundos) || segundos <= 0) return false;
        segundos = Mathf.Min(segundos, .1f, carga); carga -= segundos; solicitudes++;
        var impactos = Physics.RaycastAll(vista.transform.position, vista.transform.forward, alcance, (1 << 6) | (1 << 8), QueryTriggerInteraction.Collide);
        Array.Sort(impactos, (a, b) => a.distance.CompareTo(b.distance));
        foreach (var impacto in impactos)
        {
            var foco = impacto.collider.GetComponentInParent<FocoIncendioModulo236>();
            if (!foco) { mensaje = "La descarga choca contra un obstaculo"; return false; }
            bool valido = foco.AplicarExtintor(eficacia * segundos);
            mensaje = foco.grande ? "Fuego grande: no se puede apagar. Evacua." : valido ? (foco.Extinguido ? "Foco apagado" : "Apagando foco pequeno") : "Foco inactivo";
            return valido;
        }
        mensaje = "Apunta a un fuego pequeno a menos de " + alcance + " m"; return false;
    }
    void Update()
    {
        if (misiones && misiones.Finalizado) { if(descarga && descarga.isPlaying)descarga.Stop(); return; }
        if (!interaccionCentralizada && Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame) Recoger();
        bool emitiendo = equipado && carga > 0 && !salud.Derrotado && Mouse.current != null && Mouse.current.leftButton.isPressed;
        if (emitiendo) { Disparar(Time.deltaTime); if (!descarga.isPlaying) descarga.Play(); if (sonido && !sonido.isPlaying) sonido.Play(); }
        else { if (descarga && descarga.isPlaying) descarga.Stop(); if (sonido && sonido.isPlaying) sonido.Stop(); }
    }
    void OnGUI()
    {
        if(interfazCentralizada)return;
        GUI.Label(new Rect(30, 238, 650, 30), (equipado ? "Extintor: " + carga.ToString("F1") + " s | " : "E cerca del extintor | ") + (carga <= 0 ? "Sin carga: evacua" : mensaje));
        if (equipado) GUI.Label(new Rect(Screen.width / 2 - 5, Screen.height / 2 - 12, 20, 25), "+");
    }
}
