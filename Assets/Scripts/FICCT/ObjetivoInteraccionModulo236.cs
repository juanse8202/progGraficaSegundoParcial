using UnityEngine;

public sealed class ObjetivoInteraccionModulo236 : MonoBehaviour
{
    public enum Tipo { Extintor, Pulsador, Persona }
    public Tipo tipo;
    public RescatableModulo236 persona;
    public TextMesh aviso;
    void LateUpdate() { if (aviso && Camera.main && tipo != Tipo.Persona) aviso.transform.rotation = Camera.main.transform.rotation; }
    public string Descripcion(Modulo236Misiones misiones)
    {
        if (tipo == Tipo.Persona) return persona ? persona.Descripcion : "";
        if (tipo == Tipo.Pulsador) return misiones.PulsadorUsado ? "Pulsador ya activado" : "E: activar pulsador de alarma";
        return misiones.extintor.equipado ? "Extintor recogido" : "E: recoger extintor";
    }
    public bool Usar(Modulo236Misiones misiones)
    {
        if (misiones.Finalizado) return false;
        if (tipo == Tipo.Pulsador) return misiones.ActivarPulsador();
        if (tipo == Tipo.Extintor) return misiones.extintor.Recoger();
        return persona && persona.Ayudar();
    }
}
