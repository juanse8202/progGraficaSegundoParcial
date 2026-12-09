using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.ProBuilder;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

/// <summary>Reproducible architectural blockout. Dimensions and room counts are design assumptions.</summary>
public static class FICCT236Builder
{
    public const string ScenePath = "Assets/Scenes/FICCT_Modulo236.unity";
    static Material white, floor, stair, metal, glass, blue, green, dark, brick, wood, screen;
    static Font font;
    static Material fontMaterial;
    static int pieces;
    static Transform building;

    static void Folder(string path)
    {
        if(AssetDatabase.IsValidFolder(path)) return;
        string parent=path.Substring(0,path.LastIndexOf('/'));
        Folder(parent);
        AssetDatabase.CreateFolder(parent,path.Substring(path.LastIndexOf('/')+1));
    }

    static Material Mat(string name,Color color,float metallic=0,float smooth=.25f,bool emission=false)
    {
        string path="Assets/FICCT236/Materials/"+name+".mat";
        var m=AssetDatabase.LoadAssetAtPath<Material>(path);
        if(m==null)
        {
            m=new Material(Shader.Find("Universal Render Pipeline/Lit"));
            AssetDatabase.CreateAsset(m,path);
        }
        m.SetColor("_BaseColor",color);
        m.SetFloat("_Metallic",metallic);
        m.SetFloat("_Smoothness",smooth);
        if(emission){m.EnableKeyword("_EMISSION");m.SetColor("_EmissionColor",color*.8f);}
        EditorUtility.SetDirty(m);
        return m;
    }

    static Transform Group(string name,Transform parent=null)
    {
        var go=new GameObject(name);
        if(parent!=null)go.transform.SetParent(parent,false);
        return go.transform;
    }

    static GameObject Box(string name,Transform parent,Vector3 pos,Vector3 size,Material mat,bool collision=true)
    {
        var mesh=ShapeGenerator.GenerateCube(PivotLocation.Center,size);
        var go=mesh.gameObject;
        go.name=name; go.layer=6;
        go.transform.SetParent(parent,false);
        go.transform.position=pos;
        go.GetComponent<MeshRenderer>().sharedMaterial=mat;
        var old=go.GetComponent<Collider>();
        if(old!=null)UnityEngine.Object.DestroyImmediate(old);
        if(collision){var col=go.AddComponent<BoxCollider>();col.size=size;}
        pieces++;
        return go;
    }

    static void Beam(string name,Transform parent,Vector3 from,Vector3 to,float thickness,Material mat,bool collision=true)
    {
        var go=Box(name,parent,(from+to)*.5f,new Vector3(thickness,(to-from).magnitude,thickness),mat,collision);
        go.transform.up=(to-from).normalized;
    }

    static void Text(string name,Transform parent,string text,Vector3 pos,float size,Color color,Vector3 rotation)
    {
        var go=new GameObject(name);
        go.transform.SetParent(parent,false);go.transform.position=pos;
        go.transform.eulerAngles=rotation;
        var tm=go.AddComponent<TextMesh>();
        tm.text=text;tm.font=font;tm.fontSize=64;tm.characterSize=size*.25f;
        tm.anchor=TextAnchor.MiddleCenter;tm.alignment=TextAlignment.Center;tm.color=color;
        go.GetComponent<MeshRenderer>().sharedMaterial=fontMaterial;
        go.AddComponent<FICCTWorldText>();
    }

    static void Sign(string name,Transform parent,string text,Vector3 pos,float width,Material color,Vector3 rotation,float textSize=.13f)
    {
        var go=Box(name,parent,pos,new Vector3(width,.65f,.07f),color,false);
        go.transform.eulerAngles=rotation;
        Text(name+"_Texto",parent,text,pos-go.transform.forward*.045f,textSize,Color.white,rotation);
    }

    static void LightAt(string name,Transform parent,Vector3 pos,float range,float intensity)
    {
        Box(name+"_Panel",parent,pos,new Vector3(1.0f,.06f,.6f),white,false);
        var go=new GameObject(name);go.transform.SetParent(parent,false);go.transform.position=pos+Vector3.down*.12f;
        var light=go.AddComponent<Light>();light.type=LightType.Point;light.range=range;light.intensity=intensity;
        light.color=new Color(1,.94f,.85f);light.shadows=LightShadows.None;
    }

    static void Room(Transform parent,string name,float x0,float x1,float zSign,float y)
    {
        float center=(x0+x1)*.5f, width=x1-x0, z=zSign*2;
        var room=Group(name,parent);
        float half=(width-2.4f)*.5f;
        Box("Tabique_Izquierdo",room,new Vector3(x0+half*.5f,y+1.65f,z),new Vector3(half,3.3f,.20f),white);
        Box("Tabique_Derecho",room,new Vector3(x1-half*.5f,y+1.65f,z),new Vector3(half,3.3f,.20f),white);
        Box("Dintel_Puerta",room,new Vector3(center,y+2.98f,z),new Vector3(2.4f,.64f,.20f),white);
        var rot=zSign<0?new Vector3(0,180,0):Vector3.zero;
        Sign("Identificacion",room,name.Replace('_',' '),new Vector3(center,y+2.9f,z-zSign*.15f),3.4f,blue,rot,.10f);
        // Door jambs leave a 2.2 metre clear passage.
        Box("Marco_A",room,new Vector3(center-1.15f,y+1.3f,z),new Vector3(.10f,2.6f,.27f),metal);
        Box("Marco_B",room,new Vector3(center+1.15f,y+1.3f,z),new Vector3(.10f,2.6f,.27f),metal);
        // Whiteboard, with no clutter obstructing the passage.
        Box("Pizarra_Marco",room,new Vector3(center,y+1.8f,zSign*9.72f),new Vector3(4,1.25f,.08f),metal,false);
        Box("Pizarra",room,new Vector3(center,y+1.8f,zSign*9.66f),new Vector3(3.85f,1.1f,.05f),white,false);
        LightAt("Luminaria",room,new Vector3(center,y+3.12f,zSign*6),11,2.2f);
        if(name.StartsWith("Laboratorio"))
        {
            for(int row=0;row<3;row++)
            {
                float x=center-6+row*6;
                Box("Mesa_"+row,room,new Vector3(x,y+.76f,zSign*6.9f),new Vector3(3,.12f,1.1f),wood);
                for(int p=0;p<2;p++)
                {
                    float xx=x-.75f+p*1.5f;
                    Box("Monitor_"+row+"_"+p,room,new Vector3(xx,y+1.14f,zSign*7.05f),new Vector3(.75f,.48f,.07f),dark,false);
                    Box("Pantalla_"+row+"_"+p,room,new Vector3(xx,y+1.14f,zSign*6.99f),new Vector3(.66f,.39f,.02f),screen,false);
                    Box("Silla_"+row+"_"+p,room,new Vector3(xx,y+.48f,zSign*5.95f),new Vector3(.48f,.12f,.48f),blue);
                    Box("Respaldo_"+row+"_"+p,room,new Vector3(xx,y+.83f,zSign*5.75f),new Vector3(.48f,.62f,.08f),blue);
                }
                for(int leg=0;leg<2;leg++)Box("Soporte_Mesa",room,new Vector3(x-1.25f+leg*2.5f,y+.36f,zSign*6.9f),new Vector3(.10f,.72f,.85f),metal);
            }
        }
        if(name=="Biblioteca")
        {
            for(int i=0;i<3;i++)Box("Estanteria_"+i,room,new Vector3(center-4+i*4,y+1.1f,-8.8f),new Vector3(2.8f,2.2f,.5f),wood);
        }
        if(name=="Caja")Box("Mostrador",room,new Vector3(center,y+.55f,-7),new Vector3(6,1.1f,1),wood);
    }

    static void Floor(int level)
    {
        float y=level*3.6f;
        var parent=Group(level==0?"00_PlantaBaja":"0"+level+"_Piso",building);
        Box("Losa",parent,new Vector3(0,y-.12f,0),new Vector3(48,.24f,20),floor);
        // Side walls terminate at the corridor; both stair connections remain open.
        foreach(int side in new[]{-1,1})
        foreach(int row in new[]{-1,1})
            Box("Muro_Lateral",parent,new Vector3(side*24,y+1.65f,row*6),new Vector3(.24f,3.3f,8),white);
        // Both facades have the repeated window bays visible in the reference photographs.
        foreach(int side in new[]{-1,1})
        {
            float z=side*10;
            Box("Antepecho",parent,new Vector3(0,y+.48f,z),new Vector3(48,.96f,.22f),white);
            Box("Franja_Superior",parent,new Vector3(0,y+3.32f,z),new Vector3(48,.56f,.28f),white);
            for(int bay=0;bay<6;bay++)
            {
                float x=-20+bay*8;
                Box("Ventanal_"+side+"_"+bay,parent,new Vector3(x,y+1.98f,z),new Vector3(7.55f,2.04f,.10f),glass);
                Box("Marco_Vertical",parent,new Vector3(x,y+1.98f,z-side*.07f),new Vector3(.055f,2.04f,.05f),metal,false);
                Box("Marco_Horizontal",parent,new Vector3(x,y+2.56f,z-side*.07f),new Vector3(7.55f,.055f,.05f),metal,false);
                if(level>0)
                {
                    Box("Equipo_Aire",parent,new Vector3(x+2.4f,y+.62f,z+side*.52f),new Vector3(1.25f,.7f,.55f),white,false);
                    Box("Rejilla_Aire",parent,new Vector3(x+2.4f,y+.62f,z+side*.81f),new Vector3(.9f,.5f,.025f),metal,false);
                }
            }
        }
        if(level<4)
        {
            for(int row=-1;row<=1;row+=2)
            {
                for(int r=0;r<3;r++)
                {
                    string name=level==0?(row<0?new[]{"Reserva_PB","Caja","Biblioteca"}[r]:"Reserva_PB_"+(r+1)):
                        "Aula_"+(level*10+1+r+(row>0?3:0));
                    Room(parent,name,-24+r*16,-8+r*16,row,y);
                }
                foreach(float x in new[]{-8f,8f})Box("Division_Aulas",parent,new Vector3(x,y+1.65f,row*6),new Vector3(.20f,3.3f,8),white);
            }
        }
        else
        {
            int number=1;
            foreach(int row in new[]{-1,1})
            {
                for(int r=0;r<2;r++)Room(parent,"Laboratorio_"+number++,-24+r*24,r*24,row,y);
                Box("Division_Laboratorios",parent,new Vector3(0,y+1.65f,row*6),new Vector3(.20f,3.3f,8),white);
            }
        }
        for(int i=0;i<5;i++)LightAt("Pasillo_"+i,parent,new Vector3(-20+i*10,y+3.15f,0),9,1.7f);
        Text("Nivel",parent,level==0?"PLANTA BAJA":("PISO "+level+(level==4?" / LABORATORIOS":" / AULAS")),
            new Vector3(0,y+2.8f,1.82f),.18f,new Color(.05f,.17f,.23f),Vector3.zero);
        // Plaques facing down both halves of the central corridor.
        Sign("Hacia_Oeste",parent,"SALIDA 01  /  ESCALERA OESTE",new Vector3(-21,y+2.65f,0),3.8f,green,new Vector3(0,-90,0),.10f);
        Sign("Hacia_Este",parent,"SALIDA 02  /  ESCALERA ESTE",new Vector3(21,y+2.65f,0),3.8f,green,new Vector3(0,90,0),.10f);
    }

    static void Stairwell(int side)
    {
        var parent=Group(side<0?"Escalera_Oeste_Principal":"Escalera_Este_Emergencia",building);
        float a=side*25.5f,b=side*28.5f;
        for(int level=0;level<5;level++)
        {
            float y=level*3.6f;
            Box("Vestibulo_"+level,parent,new Vector3(side*27,y-.12f,-1),new Vector3(6,.24f,2),floor);
            // Outer wall: ground-floor doorway, closed upper floors.
            if(level==0)
            {
                Box("Dintel_Salida",parent,new Vector3(side*30,2.95f,-1),new Vector3(.24f,.7f,2),white);
                Sign("Salida",parent,side<0?"SALIDA 01":"SALIDA 02",new Vector3(side*30,2.95f,-1),2,green,new Vector3(0,side<0?-90:90,0),.10f);
            }
            else Box("Proteccion_Vestibulo",parent,new Vector3(side*30,y+.6f,-1),new Vector3(.20f,1.2f,2),metal);
            // Front facade with glazed infill and no obstruction of the stair opening.
            Box("Frente_Bajo",parent,new Vector3(side*27,y+.5f,-2.12f),new Vector3(6,1,.2f),white);
            Box("Frente_Vidrio",parent,new Vector3(side*27,y+2.05f,-2.12f),new Vector3(5.7f,2.1f,.1f),glass);
            if(level==4){Box("Proteccion_Final_Escalera",parent,new Vector3(side*25.5f,y+.6f,.04f),new Vector3(3.2f,1.2f,.12f),metal);continue;}
            Box("Descanso_"+level,parent,new Vector3(side*27,y+1.68f,4),new Vector3(6,.24f,2),stair);
            for(int j=0;j<10;j++)
            {
                float h=(j+1)*.18f;
                Box("Peldaño_Ida_"+level+"_"+j,parent,new Vector3(a,y+h-.10f,(j+.5f)*.3f),new Vector3(2.1f,.20f,.3f),stair);
                Box("Peldaño_Vuelta_"+level+"_"+j,parent,new Vector3(b,y+1.8f+h-.10f,3-(j+.5f)*.3f),new Vector3(2.1f,.20f,.3f),stair);
            }
            // Safety barriers run beside the treads, keeping full-width landings free.
            foreach(float dx in new[]{-1.1f,1.1f})
            {
                Beam("Pasamanos_Ida",parent,new Vector3(a+dx,y+.98f,0),new Vector3(a+dx,y+2.78f,3),.075f,wood);
                Beam("Pasamanos_Vuelta",parent,new Vector3(b+dx,y+2.78f,3),new Vector3(b+dx,y+4.58f,0),.075f,wood);
                Beam("Baranda_Ida",parent,new Vector3(a+dx,y+.5f,0),new Vector3(a+dx,y+2.3f,3),.12f,metal);
                Beam("Baranda_Vuelta",parent,new Vector3(b+dx,y+2.3f,3),new Vector3(b+dx,y+4.1f,0),.12f,metal);
                for(int p=0;p<4;p++)
                {
                    float z=p;
                    Beam("Poste",parent,new Vector3(a+dx,y+z*.6f,z),new Vector3(a+dx,y+z*.6f+.98f,z),.06f,metal);
                    Beam("Poste",parent,new Vector3(b+dx,y+3.6f-z*.6f,z),new Vector3(b+dx,y+4.58f-z*.6f,z),.06f,metal);
                }
            }
            // Close the one-metre gap between the two flights with a railing at the hub.
            Box("Proteccion_Hueco",parent,new Vector3(side*27,y+.6f,.07f),new Vector3(.85f,1.2f,.10f),metal);
            Box("Proteccion_Descanso",parent,new Vector3(side*27,y+2.4f,4.95f),new Vector3(6,1.2f,.12f),metal);
            Box("Proteccion_Lateral",parent,new Vector3(side*30,y+1.75f,2.5f),new Vector3(.12f,3.5f,5),white);
        }
        Box("Cubierta",parent,new Vector3(side*27,17.88f,1.5f),new Vector3(6,.24f,7),white);
        Box("Placa_236",parent,new Vector3(side*27,15,-2.22f),new Vector3(5.6f,5,.08f),blue,false);
        Text("Identificacion_Exterior",parent,side<0?"236\nFICCT":"236\nSALIDA 02",
            new Vector3(side*27,15,-2.29f),.7f,Color.white,Vector3.zero);
    }

    static void Outside()
    {
        var outside=Group("Exterior");
        Box("Terreno",outside,new Vector3(0,-.27f,0),new Vector3(96,.3f,76),brick);
        // Ground top aligned to building floor for step-free evacuation.
        Box("Patio",outside,new Vector3(0,-.06f,-22),new Vector3(84,.12f,20),brick);
        Box("Acceso_Oeste",outside,new Vector3(-34,-.06f,-3),new Vector3(8,.12f,22),floor);
        Box("Acceso_Este",outside,new Vector3(34,-.06f,-3),new Vector3(8,.12f,22),floor);
        Box("PuntoEncuentro_Plataforma",outside,new Vector3(0,.005f,-23),new Vector3(10,.01f,8),green);
        Text("PuntoEncuentro_Suelo",outside,"PUNTO DE\nENCUENTRO",new Vector3(0,.025f,-23),.45f,Color.white,new Vector3(90,0,0));
        Beam("Poste_PuntoEncuentro",outside,new Vector3(0,0,-28),new Vector3(0,3,-28),.12f,metal);
        Sign("PuntoEncuentro_Cartel",outside,"PUNTO DE ENCUENTRO",new Vector3(0,2.7f,-28),6,green,new Vector3(0,180,0),.20f);
        foreach(int side in new[]{-1,1})
        {
            Box("Limite_Lateral",outside,new Vector3(side*47,1.4f,0),new Vector3(.3f,2.8f,76),metal);
            Box("Limite_Frontal",outside,new Vector3(0,1.4f,side*37),new Vector3(94,2.8f,.3f),metal);
            // Exit zones have useful, named transforms for subsequent evacuation gameplay.
            var exit=Group(side<0?"Salida01_Principal":"Salida02_Emergencia",outside);
            exit.position=new Vector3(side*32,0,-1);
        }
        var meet=Group("PuntoEncuentro",outside);meet.position=new Vector3(0,0,-23);
        var marker=Group("PuntoInicio",outside);marker.position=new Vector3(0,.05f,0);
    }

    [MenuItem("FICCT/Construir prototipo modulo 236")]
    public static void Build()
    {
        if(Application.isPlaying)throw new InvalidOperationException("Exit Play before building.");
        if(AssetDatabase.LoadAssetAtPath<SceneAsset>(ScenePath)!=null)throw new InvalidOperationException("Scene already exists; do not overwrite it.");
        var original=SceneManager.GetActiveScene();
        if(original.isDirty)throw new InvalidOperationException("Save existing scene before building.");
        var sourcePlayer=GameObject.Find("Jugador");
        if(sourcePlayer==null || sourcePlayer.GetComponent<ControladorPrimeraPersona>()==null)
            throw new InvalidOperationException("Open Escenario to reuse its player configuration.");
        var sourceCamera=sourcePlayer.GetComponentInChildren<Camera>(true);
        Folder("Assets/FICCT236/Materials");
        font=Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        fontMaterial=AssetDatabase.LoadAssetAtPath<Material>("Assets/FICCT236/Materials/WorldText.mat");
        if(fontMaterial==null){fontMaterial=new Material(Shader.Find("FICCT/WorldText"));AssetDatabase.CreateAsset(fontMaterial,"Assets/FICCT236/Materials/WorldText.mat");}
        white=Mat("Hormigon_Claro",new Color(.88f,.87f,.81f));
        floor=Mat("Loseta_Clara",new Color(.68f,.70f,.68f),0,.40f);
        stair=Mat("Grada_Gris",new Color(.43f,.46f,.46f),0,.35f);
        metal=Mat("Aluminio",new Color(.37f,.43f,.45f),.6f,.6f);
        glass=Mat("Vidrio_Azulado",new Color(.20f,.39f,.49f),.25f,.8f);
        blue=Mat("Azul_FICCT",new Color(.035f,.19f,.38f));
        green=Mat("Verde_Salida",new Color(.025f,.38f,.20f),0,.25f,true);
        dark=Mat("Equipo_Oscuro",new Color(.035f,.045f,.055f));
        brick=Mat("Pavimento_Rojo",new Color(.39f,.21f,.17f),0,.2f);
        wood=Mat("Madera",new Color(.48f,.29f,.12f));
        screen=Mat("Pantalla",new Color(.06f,.26f,.42f),0,.4f,true);
        pieces=0;
        var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Additive);
        SceneManager.SetActiveScene(scene);
        building=Group("FICCT_Modulo236");
        for(int level=0;level<5;level++)Floor(level);
        Box("Cubierta_Edificio",building,new Vector3(0,17.88f,0),new Vector3(48,.24f,20),white);
        for(int i=0;i<7;i++)
        foreach(int side in new[]{-1,1})
            Box("Columna_Fachada",building,new Vector3(-24+i*8,9,side*10.17f),new Vector3(.40f,18,.40f),white);
        Stairwell(-1);Stairwell(1);Outside();

        var player=new GameObject("Jugador");
        player.layer=7;player.transform.position=new Vector3(0,.05f,0);player.transform.rotation=Quaternion.Euler(0,90,0);
        var cc=player.AddComponent<CharacterController>();
        EditorUtility.CopySerialized(sourcePlayer.GetComponent<CharacterController>(),cc);
        cc.stepOffset=.32f;cc.skinWidth=.03f;cc.minMoveDistance=0;
        var camera=UnityEngine.Object.Instantiate(sourceCamera.gameObject,player.transform);
        camera.name="Main Camera";
        for(int i=camera.transform.childCount-1;i>=0;i--)UnityEngine.Object.DestroyImmediate(camera.transform.GetChild(i).gameObject);
        camera.transform.localPosition=new Vector3(0,1.62f,0);camera.transform.localRotation=Quaternion.identity;
        camera.GetComponent<Camera>().nearClipPlane=.08f;camera.GetComponent<Camera>().farClipPlane=150;
        var controller=player.AddComponent<ControladorPrimeraPersona>();
        EditorUtility.CopySerialized(sourcePlayer.GetComponent<ControladorPrimeraPersona>(),controller);
        var config=new SerializedObject(controller);
        config.FindProperty("camara").objectReferenceValue=camera.transform;config.ApplyModifiedPropertiesWithoutUndo();
        player.AddComponent<Modulo236Recorrido>();
        var lightGo=new GameObject("Sol");
        var sun=lightGo.AddComponent<Light>();sun.type=LightType.Directional;sun.intensity=1.4f;sun.shadows=LightShadows.Soft;
        lightGo.transform.rotation=Quaternion.Euler(45,-30,0);
        RenderSettings.sun=sun;RenderSettings.ambientMode=AmbientMode.Flat;
        RenderSettings.ambientLight=new Color(.65f,.70f,.78f);RenderSettings.fog=false;
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene,ScenePath);
        AssetDatabase.SaveAssets();
        // Existing scenes remain available in Build Settings.
        var scenes=new List<EditorBuildSettingsScene>{new EditorBuildSettingsScene(ScenePath,true)};
        foreach(var s in EditorBuildSettings.scenes)if(s.path!=ScenePath)scenes.Add(s);
        EditorBuildSettings.scenes=scenes.ToArray();
        EditorSceneManager.CloseScene(original,true);
        Selection.activeGameObject=building.gameObject;
        if(SceneView.lastActiveSceneView!=null)SceneView.lastActiveSceneView.Frame(new Bounds(new Vector3(0,8,0),new Vector3(70,24,44)),false);
        Debug.Log("[FICCT236] Built five levels; 18 provisional classrooms; 4 laboratories; 2 stairs; "+pieces+" ProBuilder pieces.");
    }
}
