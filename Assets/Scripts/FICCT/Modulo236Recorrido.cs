using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>Orientation and recovery for the architectural prototype. No emergency gameplay.</summary>
public sealed class Modulo236Recorrido : MonoBehaviour
{
    public Vector3 puntoInicio = new Vector3(0, .05f, 0);
    public bool verificando;
    public bool verificacionTerminada;
    [TextArea] public string resultadoVerificacion;
    readonly List<string> evidencias = new List<string>();
    CharacterController cc;
    ControladorPrimeraPersona movimiento;

    void Awake()
    {
        cc = GetComponent<CharacterController>();
        movimiento = GetComponent<ControladorPrimeraPersona>();
    }

    void Update()
    {
        if (verificando) return;
        if (transform.position.y < -3 || Mathf.Abs(transform.position.x) > 49 || Mathf.Abs(transform.position.z) > 39 ||
            (Keyboard.current != null && Keyboard.current.rKey.wasPressedThisFrame))
            Reubicar(puntoInicio);
    }

    void OnGUI()
    {
        if (!Application.isPlaying) return;
        GUI.color = new Color(.035f, .10f, .15f, .91f);
        GUI.DrawTexture(new Rect(18, 18, 530, 102), Texture2D.whiteTexture);
        GUI.color = Color.white;
        var title = new GUIStyle(GUI.skin.label) { fontSize = 21, fontStyle = FontStyle.Bold };
        var text = new GUIStyle(GUI.skin.label) { fontSize = 14 };
        int piso = Mathf.Clamp(Mathf.RoundToInt(transform.position.y / 3.6f), 0, 4);
        GUI.Label(new Rect(32, 26, 510, 30), "FICCT / MODULO 236  ·  " + (piso == 0 ? "PLANTA BAJA" : "PISO " + piso), title);
        GUI.Label(new Rect(32, 61, 510, 23), "WASD: caminar  |  Raton: mirar  |  Shift: correr  |  R: volver al inicio", text);
        GUI.Label(new Rect(32, 85, 510, 23), verificando ? "Comprobacion automatica de recorridos en curso..." : "Prototipo arquitectonico · distribucion y medidas aproximadas", text);
    }

    void Reubicar(Vector3 p)
    {
        cc.enabled = false;
        transform.position = p;
        cc.enabled = true;
        Physics.SyncTransforms();
    }

    public void IniciarVerificacion()
    {
        if (!Application.isPlaying || verificando) return;
        StartCoroutine(Verificar());
    }

    IEnumerator Verificar()
    {
        verificando = true;
        verificacionTerminada = false;
        resultadoVerificacion = "";
        evidencias.Clear();
        movimiento.enabled = false;
        bool ok = true;
        // Both tests move the actual CharacterController. Teleportation is only used for test setup.
        Reubicar(puntoInicio);
        var ruta = new List<Vector3>();
        ruta.Add(new Vector3(0, 0, -6));
        ruta.Add(new Vector3(0, 0, -1));
        ruta.Add(new Vector3(25.5f, 0, -1));
        for (int piso = 0; piso < 4; piso++)
        {
            float y = piso * 3.6f;
            ruta.Add(new Vector3(25.5f, y + 1.8f, 3.9f));
            ruta.Add(new Vector3(28.5f, y + 1.8f, 3.9f));
            ruta.Add(new Vector3(28.5f, y + 3.6f, -1));
            float puerta = piso == 3 ? 12 : 0;
            ruta.Add(new Vector3(puerta, y + 3.6f, -1));
            ruta.Add(new Vector3(puerta, y + 3.6f, -6));
            ruta.Add(new Vector3(puerta, y + 3.6f, -1));
            if (piso < 3) ruta.Add(new Vector3(25.5f, y + 3.6f, -1));
        }
        ruta.Add(new Vector3(-28.5f, 14.4f, -1));
        AgregarBajada(ruta, -1);
        ruta.Add(new Vector3(-34, 0, -1));
        ruta.Add(new Vector3(-34, 0, -23));
        ruta.Add(new Vector3(0, 0, -23));
        yield return Seguir(ruta, "A: PB, aulas, cuatro pisos, escalera oeste y salida principal", success => ok &= success);

        Reubicar(new Vector3(12, 14.45f, -6));
        ruta = new List<Vector3> { new Vector3(12,14.4f,-1), new Vector3(28.5f,14.4f,-1) };
        AgregarBajada(ruta, 1);
        ruta.Add(new Vector3(34, 0, -1));
        ruta.Add(new Vector3(34, 0, -23));
        ruta.Add(new Vector3(0, 0, -23));
        yield return Seguir(ruta, "B: laboratorio, escalera este y salida de emergencia", success => ok &= success);

        // Probe a solid corridor wall away from the doorway.
        Reubicar(new Vector3(4, .05f, -1));
        for (int i = 0; i < 45; i++) cc.Move(new Vector3(0,-.12f,-.10f));
        bool pared = transform.position.z > -2;
        ok &= pared;
        evidencias.Add("Colision contra pared: " + pared + "; z=" + transform.position.z.ToString("F2"));

        // Verify standing surfaces at all floor levels.
        int soportes = 0;
        for (int piso = 0; piso < 5; piso++)
        {
            RaycastHit hit;
            if (Physics.Raycast(new Vector3(0,piso*3.6f+1,0),Vector3.down,out hit,1.5f,1<<6) &&
                Mathf.Abs(hit.point.y-piso*3.6f)<.05f) soportes++;
        }
        ok &= soportes == 5;
        evidencias.Add("Losas transitables: " + soportes + "/5");
        resultadoVerificacion = (ok ? "PASS" : "FAIL") + "\n" + string.Join("\n", evidencias);
        Reubicar(puntoInicio);
        movimiento.enabled = true;
        verificando = false;
        verificacionTerminada = true;
        Debug.Log("[FICCT236] " + resultadoVerificacion);
    }

    static void AgregarBajada(List<Vector3> ruta, int lado)
    {
        for (int piso = 4; piso > 0; piso--)
        {
            float y = piso * 3.6f;
            ruta.Add(new Vector3(lado*28.5f,y-1.8f,3.9f));
            ruta.Add(new Vector3(lado*25.5f,y-1.8f,3.9f));
            ruta.Add(new Vector3(lado*25.5f,y-3.6f,-1));
            if(piso>1) ruta.Add(new Vector3(lado*28.5f,y-3.6f,-1));
        }
    }

    IEnumerator Seguir(List<Vector3> ruta, string nombre, System.Action<bool> terminar)
    {
        int index=0, pasos=0;
        Vector3 anterior=transform.position;
        int atascado=0;
        while(index<ruta.Count && pasos<16000)
        {
            // Thirty-two short motor steps per rendered frame, avoiding a single large collision-skipping move.
            for(int sub=0; sub<32 && index<ruta.Count; sub++)
            {
                Vector3 target=ruta[index];
                Vector3 delta=target-transform.position;
                Vector3 horizontal=new Vector3(delta.x,0,delta.z);
                if(horizontal.magnitude<.12f && Mathf.Abs(delta.y)<.30f)
                {
                    index++; atascado=0; continue;
                }
                cc.Move(Vector3.ClampMagnitude(horizontal,.08f)+Vector3.down*.12f);
                pasos++;
                if(Vector3.Distance(anterior,transform.position)<.002f) atascado++;else atascado=0;
                anterior=transform.position;
                if(atascado>100)
                {
                    evidencias.Add(nombre+": FAIL punto "+index+" destino "+target+" posicion "+transform.position);
                    terminar(false);
                    yield break;
                }
            }
            yield return null;
        }
        bool success=index==ruta.Count;
        evidencias.Add(nombre+": "+(success?"PASS":"FAIL")+"; puntos "+index+"/"+ruta.Count+"; pasos "+pasos);
        terminar(success);
    }
}
