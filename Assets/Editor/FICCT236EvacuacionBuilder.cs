using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using Unity.AI.Navigation;

public static class FICCT236EvacuacionBuilder
{
    const string DataPath="Assets/FICCT236/Navigation/Modulo236_NavMesh.asset";
    static GameObject Raiz()
    {
        if(SceneManager.GetActiveScene().path!="Assets/Scenes/FICCT_Modulo236.unity")
            throw new InvalidOperationException("Abrir FICCT_Modulo236 antes de usar estas herramientas.");
        var root=GameObject.Find("Etapa3_Evacuacion");
        if(!root)root=new GameObject("Etapa3_Evacuacion");
        return root;
    }
    [MenuItem("FICCT/Etapa 3/1 Construir NavMesh actual")]
    public static void ConstruirNavMesh()
    {
        if(Application.isPlaying)throw new InvalidOperationException("Salir de Play para hornear.");
        var root=Raiz();var surface=root.GetComponent<NavMeshSurface>()??root.AddComponent<NavMeshSurface>();
        surface.layerMask=1<<6;surface.useGeometry=NavMeshCollectGeometry.PhysicsColliders;
        surface.collectObjects=CollectObjects.All;surface.overrideVoxelSize=true;surface.voxelSize=.05f;surface.minRegionArea=.5f;
        var bounds=new Bounds(new Vector3(0,9,0),new Vector3(96,24,76));
        var sources=new List<NavMeshBuildSource>();
        NavMeshBuilder.CollectSources(bounds,1<<6,NavMeshCollectGeometry.PhysicsColliders,0,new List<NavMeshBuildMarkup>(),sources);
        var settings=surface.GetBuildSettings();
        settings.agentRadius=.28f;settings.agentHeight=1.8f;settings.agentClimb=.23f;settings.agentSlope=40;
        settings.overrideVoxelSize=true;settings.voxelSize=.05f;
        if(!AssetDatabase.IsValidFolder("Assets/FICCT236/Navigation"))AssetDatabase.CreateFolder("Assets/FICCT236","Navigation");
        surface.RemoveData();
        var data=AssetDatabase.LoadAssetAtPath<NavMeshData>(DataPath);
        if(data){if(!NavMeshBuilder.UpdateNavMeshData(data,settings,sources,bounds))throw new InvalidOperationException("Fallo al actualizar NavMesh.");}
        else
        {
            data=NavMeshBuilder.BuildNavMeshData(settings,sources,bounds,Vector3.zero,Quaternion.identity);
            if(!data)throw new InvalidOperationException("Fallo al construir NavMesh.");
            AssetDatabase.CreateAsset(data,DataPath);
        }
        surface.navMeshData=data;surface.AddData();EditorUtility.SetDirty(data);
        if(!root.GetComponent<Modulo236Verificacion>())root.AddComponent<Modulo236Verificacion>();
        EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());AssetDatabase.SaveAssets();
        Debug.Log("[Etapa3] NavMesh guardado; "+sources.Count+" fuentes fisicas; radio .28, altura 1.8, escalon .23, voxel .05. Sin cambios de geometria.");
    }
    public static bool PuntoSeguro(Vector3 candidato,out Vector3 punto)
    {
        NavMeshHit hit;punto=candidato;
        if(!NavMesh.SamplePosition(candidato,out hit,.7f,NavMesh.AllAreas)||Mathf.Abs(hit.position.y-candidato.y)>.22f)return false;
        punto=hit.position;
        if(Physics.CheckCapsule(punto+Vector3.up*.38f,punto+Vector3.up*1.5f,.29f,1<<6,QueryTriggerInteraction.Ignore))return false;
        return true;
    }
    static Vector3 Resolver(Vector3 candidato,List<Vector3> usados)
    {
        for(int r=0;r<=4;r++)for(int d=0;d<(r==0?1:12);d++)
        {
            float a=d*Mathf.PI/6;var delta=new Vector3(Mathf.Cos(a),0,Mathf.Sin(a))*(r*.35f);
            Vector3 p;if(!PuntoSeguro(candidato+delta,out p))continue;
            bool cerca=false;foreach(var u in usados)if(Vector3.Distance(u,p)<1)cerca=true;
            if(!cerca){usados.Add(p);return p;}
        }
        throw new InvalidOperationException("No hay aparicion libre cerca de "+candidato);
    }
    static Material MaterialNPC(string nombre,Color color)
    {
        string path="Assets/FICCT236/Materials/"+nombre+".mat";
        var material=AssetDatabase.LoadAssetAtPath<Material>(path);
        if(!material){material=new Material(AssetDatabase.LoadAssetAtPath<Material>("Assets/FICCT236/Materials/Azul_FICCT.mat"));AssetDatabase.CreateAsset(material,path);}
        material.SetColor("_BaseColor",color);EditorUtility.SetDirty(material);return material;
    }
    [MenuItem("FICCT/Etapa 3/3 Crear poblacion (despues de probar rutas)")]
    public static void Poblar()
    {
        if(Application.isPlaying)throw new InvalidOperationException("Salir de Play.");
        var root=Raiz();if(root.transform.Find("Poblacion"))throw new InvalidOperationException("La poblacion ya existe; no se reemplaza.");
        NavMeshHit encuentro;
        if(!NavMesh.SamplePosition(new Vector3(0,0,-23),out encuentro,.5f,NavMesh.AllAreas))throw new InvalidOperationException("Hornear NavMesh primero.");
        for(int l=0;l<5;l++)
        {
            NavMeshHit inicio;var ruta=new NavMeshPath();var p=new Vector3(l==4?7:0,l*Modulo236Dimensiones.AlturaPiso,l==0?0:-4);
            if(!NavMesh.SamplePosition(p,out inicio,.8f,NavMesh.AllAreas)||!NavMesh.CalculatePath(inicio.position,encuentro.position,NavMesh.AllAreas,ruta)||ruta.status!=NavMeshPathStatus.PathComplete)
                throw new InvalidOperationException("Falta ruta desde piso "+l);
        }
        var candidatos=new List<Vector3>{
            new Vector3(0,0,0),new Vector3(-4,0,0),new Vector3(5,0,0),new Vector3(8,0,3),
            new Vector3(-21,0,4),new Vector3(-11.2f,0,5),
            new Vector3(0,Modulo236Dimensiones.AlturaPiso,-5),new Vector3(8,Modulo236Dimensiones.AlturaPiso,-5),new Vector3(-18,Modulo236Dimensiones.AlturaPiso,-5),new Vector3(12,Modulo236Dimensiones.AlturaPiso,4),new Vector3(14.5f,Modulo236Dimensiones.AlturaPiso,7),
            new Vector3(0,(2*Modulo236Dimensiones.AlturaPiso),-5),new Vector3(8,(2*Modulo236Dimensiones.AlturaPiso),-5),new Vector3(-18,(2*Modulo236Dimensiones.AlturaPiso),-5),new Vector3(12,(2*Modulo236Dimensiones.AlturaPiso),4),new Vector3(14.5f,(2*Modulo236Dimensiones.AlturaPiso),7),
            new Vector3(0,(3*Modulo236Dimensiones.AlturaPiso),-5),new Vector3(9,(3*Modulo236Dimensiones.AlturaPiso),-5),new Vector3(-18,(3*Modulo236Dimensiones.AlturaPiso),-5),new Vector3(1,(3*Modulo236Dimensiones.AlturaPiso),6),
            new Vector3(-5,(4*Modulo236Dimensiones.AlturaPiso),4),new Vector3(-5,(4*Modulo236Dimensiones.AlturaPiso),-4),new Vector3(7,(4*Modulo236Dimensiones.AlturaPiso),-4),new Vector3(7,(4*Modulo236Dimensiones.AlturaPiso),4)};
        var usados=new List<Vector3>();var puntos=new List<Vector3>();foreach(var p in candidatos)puntos.Add(Resolver(p,usados));
        var poblacion=new GameObject("Poblacion");poblacion.transform.SetParent(root.transform,false);Undo.RegisterCreatedObjectUndo(poblacion,"Crear poblacion");
        var controller=root.GetComponent<Modulo236Evacuacion>()??root.AddComponent<Modulo236Evacuacion>();
        controller.puntoEncuentro=GameObject.Find("PuntoEncuentro").transform;
        var normal=MaterialNPC("NPC_Azul",new Color(.10f,.30f,.65f));
        var alterno=MaterialNPC("NPC_Verde",new Color(.12f,.48f,.32f));
        var amarillo=MaterialNPC("NPC_Desorientado",new Color(.98f,.66f,.06f));
        var prefab=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Persona.prefab");
        var personas=new List<NPCModulo236>();
        for(int i=0;i<puntos.Count;i++)
        {
            var go=(GameObject)PrefabUtility.InstantiatePrefab(prefab,poblacion.transform);
            go.name="NPC_"+(i+1).ToString("D2");go.transform.position=puntos[i];
            foreach(var collider in go.GetComponentsInChildren<Collider>())collider.isTrigger=true;
            var agent=go.GetComponent<NavMeshAgent>();agent.radius=.28f;agent.height=1.8f;agent.baseOffset=0;
            agent.speed=1;agent.acceleration=6;agent.angularSpeed=360;agent.stoppingDistance=.22f;
            agent.obstacleAvoidanceType=ObstacleAvoidanceType.HighQualityObstacleAvoidance;agent.avoidancePriority=30+i;
            var npc=go.AddComponent<NPCModulo236>();npc.caminarAntes=i%2==0;npc.desorientado=i==15;
            npc.zona=i<4?"Biblioteca":i==4?"Sala docente":i==5?"Centro Interno":i>=20?"Laboratorio":"Aula o descanso piso "+Mathf.RoundToInt(puntos[i].y/Modulo236Dimensiones.AlturaPiso);
            npc.velocidadNormal=.8f+(i%4)*.16f;npc.velocidadEvacuacion=1.4f+(i%5)*.2f;npc.demoraAlarma=i*.10f;
            npc.salidaIntermedia=i%2==0?new Vector3(-26,0,0):new Vector3(-18,0,-11);
            Vector3 target=new Vector3(-2.75f+(i%6)*1.1f,.01f,-25+(i/6)*1.2f);NavMeshHit mh;
            if(!NavMesh.SamplePosition(target,out mh,.4f,NavMesh.AllAreas))throw new InvalidOperationException("Destino encuentro no valido");
            npc.destinoEncuentro=mh.position;
            Vector3 paseo;var desired=i>=6?new Vector3(puntos[i].x,puntos[i].y,0):puntos[i]+Vector3.right*1.3f;
            var path=new NavMeshPath();
            if(PuntoSeguro(desired,out paseo)&&NavMesh.CalculatePath(puntos[i],paseo,NavMesh.AllAreas,path)&&path.status==NavMeshPathStatus.PathComplete)
                npc.recorridoNormal=new[]{paseo,puntos[i]};
            else{npc.recorridoNormal=new[]{puntos[i]};npc.caminarAntes=false;}
            var body=go.transform.Find("Cuerpo");
            go.GetComponent<PersonaEvacuando>().Configurar(controller.puntoEncuentro,body);
            body.GetComponent<Renderer>().sharedMaterial=npc.desorientado?amarillo:i%2==0?normal:alterno;
            if(npc.desorientado)
            {
                var label=new GameObject("Espera_Guia");label.transform.SetParent(go.transform,false);label.transform.localPosition=Vector3.up*2.1f;
                var tm=label.AddComponent<TextMesh>();tm.font=Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");tm.fontSize=48;
                tm.text="ESPERA GUIA";tm.characterSize=.035f;tm.anchor=TextAnchor.MiddleCenter;tm.color=Color.yellow;
                label.GetComponent<Renderer>().sharedMaterial=AssetDatabase.LoadAssetAtPath<Material>("Assets/FICCT236/Materials/WorldText.mat");
                label.AddComponent<FICCTWorldText>();
            }
            personas.Add(npc);
        }
        controller.personas=personas.ToArray();controller.alarmaActiva=false;
        if(!root.GetComponent<Modulo236PruebasPoblacion>())root.AddComponent<Modulo236PruebasPoblacion>();
        EditorUtility.SetDirty(controller);EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());AssetDatabase.SaveAssets();
        Debug.Log("[Etapa3] "+personas.Count+" NPC creados; apariencia y rebote reutilizados de Persona.prefab.");
    }
    [MenuItem("FICCT/Etapa 3/2 Probar agente desde cada piso (Play)")]
    public static void ProbarNavegacion(){Raiz().GetComponent<Modulo236Verificacion>().ProbarNavegacion();}
    [MenuItem("FICCT/Etapa 3/4 Probar poblacion y alarma (Play)")]
    public static void ProbarPoblacion(){Raiz().GetComponent<Modulo236PruebasPoblacion>().Probar();}
    [MenuItem("FICCT/Etapa 3/5 Probar recorrido jugador (Play)")]
    public static void ProbarJugador(){Raiz().GetComponent<Modulo236Verificacion>().ProbarJugador();}
}
