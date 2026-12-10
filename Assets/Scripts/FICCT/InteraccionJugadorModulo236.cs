using UnityEngine;
using UnityEngine.InputSystem;

public sealed class InteraccionJugadorModulo236 : MonoBehaviour
{
    public Camera vista;
    public Modulo236Misiones misiones;
    public float alcance = 2.6f;
    public ObjetivoInteraccionModulo236 seleccionado;
    public int accionesRealizadas;
    public ObjetivoInteraccionModulo236 Buscar()
    {
        if (misiones.Finalizado || misiones.salud.Derrotado) return null;
        RaycastHit hit;
        return Physics.Raycast(vista.transform.position, vista.transform.forward, out hit, alcance, (1 << 6) | (1 << 8), QueryTriggerInteraction.Collide)
            ? hit.collider.GetComponentInParent<ObjetivoInteraccionModulo236>() : null;
    }
    public bool IntentarInteraccion()
    {
        seleccionado = Buscar();
        if (!seleccionado || !seleccionado.Usar(misiones)) return false;
        accionesRealizadas++; return true;
    }
    void Update()
    {
        seleccionado = Buscar();
        if (Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame) IntentarInteraccion();
    }
}
