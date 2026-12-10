using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;

public static class FICCT236RescatesBuilder
{
    static readonly BindingFlags Flags = BindingFlags.Static | BindingFlags.NonPublic;
    static GameObject Box(string nombre, Transform padre, Vector3 posicion, Vector3 tamano, Material material)
    {
        return (GameObject)typeof(FICCT236Builder).GetMethod("Box", Flags).Invoke(null, new object[] { nombre, padre, posicion, tamano, material, false });
    }
    static TextMesh Aviso(Transform padre, string nombre, string texto, Vector3 local, Color color)
    {
        var go = new GameObject(nombre); go.transform.SetParent(padre, false); go.transform.localPosition = local; go.layer = 2;
        var tm = go.AddComponent<TextMesh>(); tm.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf"); tm.fontSize = 48;
        tm.text = texto; tm.characterSize = .025f; tm.anchor = TextAnchor.MiddleCenter; tm.color = color;
        go.GetComponent<Renderer>().sharedMaterial = AssetDatabase.LoadAssetAtPath<Material>("Assets/FICCT236/Materials/WorldText.mat");
        go.AddComponent<FICCTWorldText>(); return tm;
    }
    static Vector3 Aparicion(int piso)
    {
        float y = piso * Modulo236Dimensiones.AlturaPiso;
        foreach (float x in new[] { -3f, 3f, -9f, 9f, -5f, 5f }) foreach (float z in new[] { -4.5f, -5.7f, -3.5f })
        {
            NavMeshHit hit;
            if (!NavMesh.SamplePosition(new Vector3(x, y, z), out hit, .35f, NavMesh.AllAreas) || Mathf.Abs(hit.position.y - y) > .15f) continue;
            if (Physics.CheckCapsule(hit.position + Vector3.up * .4f, hit.position + Vector3.up * 1.45f, .32f, 1 << 6, QueryTriggerInteraction.Ignore)) continue;
            bool ocupado = false; foreach (var npc in UnityEngine.Object.FindObjectsByType<NPCModulo236>()) if (Vector3.Distance(npc.transform.position, hit.position) < 1.2f) ocupado = true;
            var ruta = new NavMeshPath();
            if (!ocupado && NavMesh.CalculatePath(hit.position, new Vector3(0, 0, -23), NavMesh.AllAreas, ruta) && ruta.status == NavMeshPathStatus.PathComplete) return hit.position;
        }
        throw new InvalidOperationException("No se encontro aparicion segura en piso " + piso);
    }
    static void InteraccionPersona(RescatableModulo236 persona)
    {
        var target = persona.gameObject.AddComponent<ObjetivoInteraccionModulo236>(); target.tipo = ObjetivoInteraccionModulo236.Tipo.Persona; target.persona = persona;
        var zona = new GameObject("Zona_Interaccion_E"); zona.transform.SetParent(persona.transform, false); zona.layer = 8;
        var col = zona.AddComponent<SphereCollider>(); col.isTrigger = true; col.center = Vector3.up; col.radius = .40f;
    }
    [MenuItem("FICCT/Etapa 5/1 Instalar rescates y misiones")]
    public static void Construir()
    {
        var scene = SceneManager.GetActiveScene();
        if (Application.isPlaying || scene.path != "Assets/Scenes/FICCT_Modulo236.unity") throw new InvalidOperationException("Abrir escena principal fuera de Play.");
        if (GameObject.Find("Etapa5_Rescates_Misiones")) throw new InvalidOperationException("Etapa 5 ya instalada.");
        var em = GameObject.Find("Etapa4_Emergencia").GetComponent<Modulo236Emergencia>();
        Undo.IncrementCurrentGroup(); Undo.SetCurrentGroupName("Instalar rescates y misiones");
        var root = new GameObject("Etapa5_Rescates_Misiones"); Undo.RegisterCreatedObjectUndo(root, "Etapa 5");
        var manager = root.AddComponent<Modulo236Misiones>(); manager.emergencia = em;
        manager.jugador = GameObject.Find("Jugador").transform; manager.salud = manager.jugador.GetComponent<SaludJugador>();
        manager.extintor = manager.jugador.GetComponent<ExtintorModulo236>(); manager.exposicion = manager.jugador.GetComponent<ExposicionModulo236>();
        manager.interaccion = manager.jugador.gameObject.AddComponent<InteraccionJugadorModulo236>(); manager.interaccion.vista = Camera.main; manager.interaccion.misiones = manager;
        Undo.RecordObject(manager.extintor, "Centralizar interaccion"); manager.extintor.interaccionCentralizada = true; manager.extintor.interfazCentralizada = true; manager.extintor.misiones = manager;
        manager.exposicion.interfazCentralizada = true; manager.salud.misiones = manager;
        var recorrido = manager.jugador.GetComponent<Modulo236Recorrido>(); recorrido.interfazCentralizada = true; recorrido.misiones = manager;
        em.interfazCentralizada = true; em.evacuacion.interfazCentralizada = true;
        var rojo = AssetDatabase.LoadAssetAtPath<Material>("Assets/FICCT236/Materials/Emergencia_Rojo.mat");
        var metal = AssetDatabase.LoadAssetAtPath<Material>("Assets/FICCT236/Materials/Aluminio.mat");
        var pulsador = new GameObject("Pulsador_Alarma_E"); pulsador.transform.SetParent(root.transform, false); pulsador.transform.position = new Vector3(-12.24f, 1.4f, .35f); pulsador.layer = 8;
        Box("Caja_Pulsador", pulsador.transform, pulsador.transform.position, new Vector3(.12f, .48f, .36f), rojo);
        Box("Boton_Blanco", pulsador.transform, pulsador.transform.position + Vector3.left * .075f, new Vector3(.04f, .19f, .19f), metal);
        var collider = pulsador.AddComponent<BoxCollider>(); collider.isTrigger = true; collider.size = new Vector3(.2f, .5f, .4f);
        var target = pulsador.AddComponent<ObjetivoInteraccionModulo236>(); target.tipo = ObjetivoInteraccionModulo236.Tipo.Pulsador;
        target.aviso = Aviso(pulsador.transform, "Aviso_Pulsador", "ALARMA - E", Vector3.up * .48f, Color.white); manager.pulsador = pulsador.transform;
        var extPickup = manager.extintor.recogida.gameObject; extPickup.layer = 8;
        var extTarget = extPickup.AddComponent<ObjetivoInteraccionModulo236>(); extTarget.tipo = ObjetivoInteraccionModulo236.Tipo.Extintor;
        var extCollider = extPickup.AddComponent<BoxCollider>(); extCollider.isTrigger = true; extCollider.size = new Vector3(.5f, 1, .5f);
        extTarget.aviso = Aviso(extPickup.transform, "Aviso_Extintor", "EXTINTOR - E", Vector3.up * .75f, Color.white);
        var herido = new Material(AssetDatabase.LoadAssetAtPath<Material>("Assets/FICCT236/Materials/NPC_Azul.mat")); herido.SetColor("_BaseColor", new Color(.92f, .26f, .06f));
        string materialPath = "Assets/FICCT236/Materials/NPC_Rescatable.mat";
        var existing = AssetDatabase.LoadAssetAtPath<Material>(materialPath); if (existing) { UnityEngine.Object.DestroyImmediate(herido); herido = existing; } else AssetDatabase.CreateAsset(herido, materialPath);
        var prefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Persona.prefab"); var personas = new List<RescatableModulo236>();
        Vector3[] puestos = { new Vector3(-4.5f, 0, -25), new Vector3(4.5f, 0, -25), new Vector3(-4.5f, 0, -21.5f), new Vector3(4.5f, 0, -21.5f) };
        for (int i = 0; i < 3; i++)
        {
            var go = (GameObject)PrefabUtility.InstantiatePrefab(prefab, root.transform); go.name = "Persona_Rescatable_" + (i + 1); go.transform.position = Aparicion(i + 1);
            foreach (var col in go.GetComponentsInChildren<Collider>()) col.isTrigger = true;
            var agent = go.GetComponent<NavMeshAgent>(); agent.radius = .28f; agent.height = 1.8f; agent.baseOffset = 0; agent.avoidancePriority = 15 + i; agent.obstacleAvoidanceType = ObstacleAvoidanceType.HighQualityObstacleAvoidance;
            var body = go.transform.Find("Cuerpo"); body.GetComponent<Renderer>().sharedMaterial = herido;
            go.GetComponent<PersonaEvacuando>().Configurar(em.evacuacion.puntoEncuentro, body);
            var persona = go.AddComponent<RescatableModulo236>(); persona.identificador = "Persona " + (i + 1); persona.ubicacion = "Aula, piso " + (i + 1); persona.orden = i; persona.misiones = manager; persona.puestoEncuentro = puestos[i];
            persona.aviso = Aviso(go.transform, "Aviso_Rescate", "NECESITA AYUDA - E", Vector3.up * 2.15f, new Color(1, .7f, .3f));
            InteraccionPersona(persona); personas.Add(persona);
        }
        NPCModulo236 guia = null; foreach (var npc in em.evacuacion.personas) if (npc.desorientado) guia = npc;
        if (!guia) throw new InvalidOperationException("No se encontro NPC desorientado original");
        var oldLabel = guia.transform.Find("Espera_Guia"); if (oldLabel) Undo.DestroyObjectImmediate(oldLabel.gameObject);
        var guiado = guia.gameObject.AddComponent<RescatableModulo236>(); guiado.esGuia = true; guiado.identificador = "Persona desorientada"; guiado.ubicacion = "Descanso, piso 2"; guiado.orden = 3; guiado.misiones = manager; guiado.npcOriginal = guia; guiado.puestoEncuentro = puestos[3];
        guiado.aviso = Aviso(guia.transform, "Aviso_Guia", "ESPERA GUIA - E", Vector3.up * 2.15f, Color.yellow); InteraccionPersona(guiado); personas.Add(guiado);
        manager.personas = personas.ToArray(); root.AddComponent<PruebasRescatesModulo236>();
        AssetDatabase.SaveAssets(); EditorSceneManager.MarkSceneDirty(scene); EditorSceneManager.SaveScene(scene);
        Debug.Log("[Etapa5] 24 NPC originales +3 rescatables, guia original, pulsador, E centralizada y resultados.");
    }
}
