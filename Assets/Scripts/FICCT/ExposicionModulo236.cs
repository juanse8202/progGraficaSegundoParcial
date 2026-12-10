using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(SaludJugador), typeof(CharacterController))]
public sealed class ExposicionModulo236 : MonoBehaviour
{
    public bool interfazCentralizada;
    public Modulo236Emergencia emergencia;
    public Transform vista;
    public bool Agachado { get; private set; }
    public bool EnHumo { get; private set; }
    public float DanoActual { get; private set; }
    CharacterController cc;
    SaludJugador salud;
    float altura, ojo;
    Vector3 centro;
    void Awake() { cc = GetComponent<CharacterController>(); salud = GetComponent<SaludJugador>(); altura = cc.height; centro = cc.center; ojo = vista.localPosition.y; }
    public bool CambiarPostura(bool bajar)
    {
        if (Agachado == bajar) return true;
        if (!bajar)
        {
            var a = transform.position + Vector3.up * (cc.radius + .02f);
            var b = transform.position + Vector3.up * (altura - cc.radius);
            if (Physics.CheckCapsule(a, b, cc.radius * .95f, 1 << 6, QueryTriggerInteraction.Ignore)) return false;
        }
        Agachado = bajar; cc.height = bajar ? 1.1f : altura;
        cc.center = bajar ? new Vector3(centro.x, centro.y - (altura - 1.1f) / 2, centro.z) : centro;
        var p = vista.localPosition; p.y = bajar ? .92f : ojo; vista.localPosition = p;
        return true;
    }
    void Update()
    {
        if (salud.Derrotado) return;
        CambiarPostura(Keyboard.current != null && Keyboard.current.leftCtrlKey.isPressed);
        bool humo; DanoActual = emergencia.DanoEn(transform.position, Agachado, out humo); EnHumo = humo;
        salud.RecibirDano(DanoActual * Time.deltaTime);
    }
    void OnGUI()
    {
        if(interfazCentralizada)return;
        GUI.color = EnHumo ? new Color(.14f, .12f, .10f, Agachado ? .12f : .25f) : Color.clear;
        GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), Texture2D.whiteTexture); GUI.color = Color.white;
        GUI.Box(new Rect(Screen.width - 300, 18, 280, 75), "Vida: " + salud.Vida.ToString("F0") + "/100 | " + (Agachado ? "Agachado" : "De pie") + "\n" + (EnHumo ? "HUMO: agachate y busca una salida" : "Sin exposicion al humo"));
        if (salud.Derrotado) GUI.Box(new Rect(Screen.width / 2 - 200, Screen.height / 2 - 40, 400, 80), "Sin vida. Pulsa R para reiniciar la simulacion.");
    }
}
