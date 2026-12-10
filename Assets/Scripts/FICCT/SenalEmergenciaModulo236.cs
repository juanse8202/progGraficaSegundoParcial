using UnityEngine;

public sealed class SenalEmergenciaModulo236 : MonoBehaviour
{
    public enum Estado { Normal, Emergencia, Bloqueada }
    public Renderer panel;
    public TextMesh texto;
    [TextArea] public string normal, emergencia, bloqueada;
    public bool dependeSalidaOeste;
    public Estado Actual { get; private set; }
    MaterialPropertyBlock propiedades;
    public void Mostrar(bool alarma, bool oesteBloqueado)
    {
        Actual = dependeSalidaOeste && oesteBloqueado ? Estado.Bloqueada : alarma ? Estado.Emergencia : Estado.Normal;
        if (texto) texto.text = Actual == Estado.Bloqueada ? bloqueada : Actual == Estado.Emergencia ? emergencia : normal;
        if (!panel) return;
        if (propiedades == null) propiedades = new MaterialPropertyBlock();
        panel.GetPropertyBlock(propiedades);
        propiedades.SetFloat("_Emergencia", alarma ? 1 : 0);
        propiedades.SetFloat("_Bloqueada", Actual == Estado.Bloqueada ? 1 : 0);
        // One smooth cycle per second, never black; text remains stable.
        propiedades.SetFloat("_Pulso", alarma ? .9f + .1f * Mathf.Sin(Time.unscaledTime * Mathf.PI * 2) : 1);
        panel.SetPropertyBlock(propiedades);
    }
    public void Restaurar() { Actual = Estado.Normal; if (texto) texto.text = normal; if (panel) panel.SetPropertyBlock(null); }
}
