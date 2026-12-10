using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(Fuego), typeof(NavMeshObstacle))]
public sealed class FocoIncendioModulo236 : MonoBehaviour
{
    public bool grande;
    public bool inicial;
    public float retraso;
    public float resistencia = 80;
    public float radioHumo = 2.8f;
    public Fuego efecto;
    public NavMeshObstacle obstaculo;
    public bool Encendido => efecto && efecto.Encendido;
    public bool FueEncendido { get; private set; }
    public bool Extinguido { get; private set; }
    public float Crecimiento { get; private set; }
    public float Restante { get; private set; }
    Vector3 escalaInicial;

    void Awake()
    {
        efecto = GetComponent<Fuego>(); obstaculo = GetComponent<NavMeshObstacle>();
        efecto.danoExterno = true; escalaInicial = transform.localScale;
        Restante = resistencia; obstaculo.enabled = false;
        efecto.Apagar();
    }
    public void Encender()
    {
        if (FueEncendido) return;
        FueEncendido = true; efecto.Encender(); obstaculo.enabled = true;
    }
    void Update()
    {
        if (!Encendido) return;
        Crecimiento = Mathf.Min(1, Crecimiento + Time.deltaTime / 35);
        transform.localScale = escalaInicial * (1 + .25f * Crecimiento);
    }
    public bool AplicarExtintor(float cantidad)
    {
        if (!Encendido || grande || !float.IsFinite(cantidad) || cantidad <= 0) return false;
        Restante = Mathf.Max(0, Restante - cantidad);
        if (Restante <= 0)
        {
            efecto.Apagar(); obstaculo.enabled = false; Extinguido = true;
        }
        return true;
    }
    public float DanoEn(Vector3 posicion, bool agachado, out bool enHumo)
    {
        enHumo = false;
        if (!Encendido || posicion.y < transform.position.y - .2f || posicion.y > transform.position.y + 3.8f) return 0;
        if (Physics.Linecast(transform.position + Vector3.up * 1.2f, posicion + Vector3.up * 1.2f, 1 << 6, QueryTriggerInteraction.Ignore)) return 0;
        float distancia = Vector2.Distance(new Vector2(posicion.x, posicion.z), new Vector2(transform.position.x, transform.position.z));
        enHumo = distancia < radioHumo + Crecimiento;
        float humo = enHumo ? (agachado ? 3 : 10) : 0;
        return distancia < (grande ? 1.2f : .75f) ? Mathf.Max(20, humo) : humo;
    }
}
