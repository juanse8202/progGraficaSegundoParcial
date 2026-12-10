using System;
using System.Reflection;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.ProBuilder;
using UnityEngine.SceneManagement;

public static class FICCT236EmergenciaBuilder
{
    static readonly BindingFlags Flags = BindingFlags.Static | BindingFlags.NonPublic;
    static GameObject Box(string n, Transform p, Vector3 pos, Vector3 size, Material m, bool collider = false)
    {
        return (GameObject)typeof(FICCT236Builder).GetMethod("Box", Flags).Invoke(null, new object[] { n, p, pos, size, m, collider });
    }
    static Material Mat(string n, Color color)
    {
        string path = "Assets/FICCT236/Materials/" + n + ".mat";
        var m = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (!m) { m = new Material(AssetDatabase.LoadAssetAtPath<Material>("Assets/FICCT236/Materials/Hormigon_Claro.mat")); AssetDatabase.CreateAsset(m, path); }
        m.SetColor("_BaseColor", color); EditorUtility.SetDirty(m); return m;
    }
    static GameObject Cilindro(string nombre, Transform padre, Vector3 pos, Vector3 tamano, Material material)
    {
        var pb = ShapeGenerator.CreateShape(ShapeType.Cylinder, PivotLocation.Center);
        var go = pb.gameObject; go.name = nombre; go.transform.SetParent(padre, false);
        var size = go.GetComponent<Renderer>().bounds.size;
        go.transform.localScale = new Vector3(tamano.x / size.x, tamano.y / size.y, tamano.z / size.z);
        go.transform.localPosition = pos; go.GetComponent<Renderer>().sharedMaterial = material;
        foreach (var c in go.GetComponents<Collider>()) UnityEngine.Object.DestroyImmediate(c);
        return go;
    }
    static void Botella(Transform p, Material rojo, Material negro, Material metal)
    {
        Cilindro("Cilindro_Rojo", p, Vector3.zero, new Vector3(.22f, .62f, .22f), rojo);
        Box("Etiqueta_Extintor", p, p.position + new Vector3(0, .02f, -.116f), new Vector3(.13f, .20f, .01f), metal);
        Box("Valvula", p, p.position + new Vector3(0, .36f, 0), new Vector3(.08f, .12f, .07f), metal);
        Box("Palanca", p, p.position + new Vector3(.04f, .43f, 0), new Vector3(.22f, .035f, .045f), negro);
        Box("Manguera", p, p.position + new Vector3(.15f, .12f, 0), new Vector3(.035f, .45f, .035f), negro);
        var nozzle = Box("Boquilla", p, p.position + new Vector3(.15f, -.04f, .06f), new Vector3(.06f, .07f, .16f), negro);
    }

    [MenuItem("FICCT/Etapa 4/1 Instalar emergencia sin regenerar edificio")]
    public static void Construir()
    {
        if (Application.isPlaying) throw new InvalidOperationException("Salir de Play.");
        var scene = SceneManager.GetActiveScene();
        if (scene.path != "Assets/Scenes/FICCT_Modulo236.unity") throw new InvalidOperationException("Escena incorrecta.");
        if (GameObject.Find("Etapa4_Emergencia")) throw new InvalidOperationException("Etapa 4 ya instalada.");
        Undo.IncrementCurrentGroup(); Undo.SetCurrentGroupName("Instalar emergencia etapa 4");
        var root = new GameObject("Etapa4_Emergencia"); Undo.RegisterCreatedObjectUndo(root, "Etapa 4");
        var em = root.AddComponent<Modulo236Emergencia>();
        em.evacuacion = GameObject.Find("Etapa3_Evacuacion").GetComponent<Modulo236Evacuacion>();
        var alarm = new GameObject("Sirena_Alarma_Sintetizada"); alarm.transform.SetParent(root.transform, false);
        em.alarma = alarm.AddComponent<AudioSource>(); em.alarma.clip = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/FICCT236/Audio/AlarmaSimulacro.wav");
        em.alarma.playOnAwake = false; em.alarma.loop = true; em.alarma.spatialBlend = 0; em.alarma.volume = .28f;
        if (!em.alarma.clip) throw new InvalidOperationException("Falta audio alarma");
        var prefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Fuego.prefab");
        Vector3[] posiciones = { new Vector3(6, 0, -4), new Vector3(9, 8, -8), new Vector3(4, 4, -7.5f), new Vector3(-7, 12, -7), new Vector3(14, 16, 7) };
        float[] retrasos = { 0, 0, 12, 28, 40 };
        em.focos = new FocoIncendioModulo236[posiciones.Length];
        for (int i = 0; i < posiciones.Length; i++)
        {
            var go = (GameObject)PrefabUtility.InstantiatePrefab(prefab, root.transform);
            PrefabUtility.UnpackPrefabInstance(go, PrefabUnpackMode.Completely, InteractionMode.AutomatedAction);
            go.name = "Foco_" + i + (i == 1 || i == 4 ? "_GRANDE_NO_APAGABLE" : "_Pequeno");
            go.transform.position = posiciones[i]; go.layer = 8;
            foreach (var c in go.GetComponentsInChildren<Collider>()) UnityEngine.Object.DestroyImmediate(c);
            var hit = go.AddComponent<SphereCollider>(); hit.isTrigger = true; hit.radius = .85f; hit.center = Vector3.up * .85f;
            var obstacle = go.GetComponent<NavMeshObstacle>(); if (!obstacle) obstacle = go.AddComponent<NavMeshObstacle>(); obstacle.shape = NavMeshObstacleShape.Capsule;
            obstacle.radius = i == 1 || i == 4 ? .9f : .5f; obstacle.height = 2; obstacle.center = Vector3.up;
            obstacle.carving = true; obstacle.carveOnlyStationary = false; obstacle.enabled = false;
            var foco = go.AddComponent<FocoIncendioModulo236>(); foco.grande = i == 1 || i == 4;
            foco.inicial = i < 2; foco.retraso = retrasos[i]; foco.efecto = go.GetComponent<Fuego>(); foco.obstaculo = obstacle;
            foco.efecto.danoExterno = true; foco.efecto.Apagar();
            foreach (var ps in go.GetComponentsInChildren<ParticleSystem>()) { var main = ps.main; main.playOnAwake = false; main.maxParticles = 160; }
            foreach (var source in go.GetComponentsInChildren<AudioSource>()) { source.playOnAwake = false; source.spatialBlend = 1; source.maxDistance = 12; source.volume = .18f; }
            if (foco.grande) go.transform.localScale *= 1.35f;
            em.focos[i] = foco;
        }
        var rojo = Mat("Emergencia_Rojo", new Color(.68f, .045f, .025f));
        var negro = Mat("Emergencia_Negro", new Color(.035f, .04f, .04f));
        var metal = AssetDatabase.LoadAssetAtPath<Material>("Assets/FICCT236/Materials/Aluminio.mat");
        var block = new GameObject("Bloqueo_Salida_Oeste_Temporal"); block.transform.SetParent(root.transform, false); block.transform.position = new Vector3(-24, 0, 0);
        Box("Barrera_Derrumbe", block.transform, new Vector3(-24, 1.2f, 0), new Vector3(1.2f, 2.4f, 3.8f), rojo, true);
        var nav = block.AddComponent<NavMeshObstacle>(); nav.shape = NavMeshObstacleShape.Box; nav.center = new Vector3(0, 1.3f, 0); nav.size = new Vector3(1.4f, 2.6f, 4.2f); nav.carving = true; nav.carveOnlyStationary = false;
        em.bloqueoOeste = block; block.SetActive(false);
        var pickup = new GameObject("Extintor_Recoger_E"); pickup.transform.SetParent(root.transform, false); pickup.transform.position = new Vector3(-17.8f, 1, 1.4f);
        Botella(pickup.transform, rojo, negro, metal);
        var player = GameObject.Find("Jugador"); var camera = Camera.main;
        var health = player.GetComponent<SaludJugador>(); if (!health) health = player.AddComponent<SaludJugador>();
        var so = new SerializedObject(health); so.FindProperty("controlador").objectReferenceValue = player.GetComponent<ControladorPrimeraPersona>(); so.ApplyModifiedProperties();
        var exposure = player.AddComponent<ExposicionModulo236>(); exposure.emergencia = em; exposure.vista = camera.transform;
        var ext = player.AddComponent<ExtintorModulo236>(); ext.vista = camera; ext.recogida = pickup.transform; ext.salud = health;
        var hand = new GameObject("Extintor_En_Mano"); hand.transform.SetParent(camera.transform, false);
        // Construir en el origen evita mezclar posiciones globales y locales.

        hand.transform.SetParent(root.transform, false); hand.transform.position = Vector3.zero; Botella(hand.transform, rojo, negro, metal);
        hand.transform.SetParent(camera.transform, false); hand.transform.localPosition = new Vector3(.32f, -.40f, .55f); hand.transform.localRotation = Quaternion.Euler(15, 0, -12); hand.transform.localScale = Vector3.one * .75f;
        ext.modeloMano = hand;
        var spray = new GameObject("Descarga_Polvo"); spray.transform.SetParent(camera.transform, false); spray.transform.localPosition = new Vector3(.20f, -.15f, .65f);
        var particle = spray.AddComponent<ParticleSystem>(); var mainSpray = particle.main;
        mainSpray.playOnAwake = false; mainSpray.startLifetime = .28f; mainSpray.startSpeed = 11; mainSpray.startSize = .14f; mainSpray.maxParticles = 250;
        mainSpray.startColor = new Color(.85f, .88f, .84f, .65f); mainSpray.simulationSpace = ParticleSystemSimulationSpace.World;
        var emission = particle.emission; emission.rateOverTime = 140;
        var shape = particle.shape; shape.shapeType = ParticleSystemShapeType.Cone; shape.angle = 8; shape.radius = .025f;
        var smokeRenderer = em.focos[0].transform.Find("Humo").GetComponent<ParticleSystemRenderer>();
        var powderPath = "Assets/FICCT236/Materials/Emergencia_Polvo.mat";
        var powder = AssetDatabase.LoadAssetAtPath<Material>(powderPath);
        if (!powder) { powder = new Material(smokeRenderer.sharedMaterial); AssetDatabase.CreateAsset(powder, powderPath); }
        powder.SetColor("_BaseColor", Color.white); if (powder.HasProperty("_Color")) powder.SetColor("_Color", Color.white);
        spray.GetComponent<ParticleSystemRenderer>().sharedMaterial = powder;
        particle.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear); ext.descarga = particle; hand.SetActive(false);
        root.AddComponent<PruebasEmergenciaModulo236>();
        AssetDatabase.SaveAssets(); EditorSceneManager.MarkSceneDirty(scene); EditorSceneManager.SaveScene(scene);
        Debug.Log("[Etapa4] Cinco focos acotados, alarma, extintor, postura y bloqueo oeste instalados.");
    }
}
