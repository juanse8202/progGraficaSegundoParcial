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
        float boardX=zSign<0?x1-.22f:x0+.22f;
        var frame=Box("Pizarra_Marco",room,new Vector3(boardX,y+1.8f,zSign*7.3f),new Vector3(4,1.25f,.08f),metal,false);
        frame.transform.rotation=Quaternion.Euler(0,90,0);
        var board=Box("Pizarra",room,new Vector3(boardX+zSign*.06f,y+1.8f,zSign*7.3f),new Vector3(3.85f,1.1f,.05f),white,false);
        board.transform.rotation=Quaternion.Euler(0,90,0);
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
        if(name.StartsWith("Laboratorio"))
        {
            var turn=Quaternion.Euler(0,-90,0);
            for(int row=0;row<3;row++)
            {
                var table=room.Find("Mesa_"+row);var pivot=table.position;
                var items=new List<Transform>();
                foreach(Transform child in room)
                    if(child.name=="Mesa_"+row||child.name.StartsWith("Monitor_"+row+"_")||
                       child.name.StartsWith("Pantalla_"+row+"_")||child.name.StartsWith("Silla_"+row+"_")||
                       child.name.StartsWith("Respaldo_"+row+"_")||(child.name=="Soporte_Mesa"&&Mathf.Abs(child.position.x-pivot.x)<1.4f))
                       items.Add(child);
                foreach(var item in items){item.position=pivot+turn*(item.position-pivot);item.rotation=turn*item.rotation;}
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
        Stairwell(-1);Stairwell(1);Outside();ApplyConfirmedFacultyLayout();ApplyCentralLibraryAndRestAreas();ApplyOpenStairsAndPerimeterBenches();ApplySquareLibraryTablesAndBlueChairs();ApplyOpenGroundFloorRestCorner();ApplyFrontPorticoAndRecessedStairs();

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
        player.AddComponent<Modulo236Recorrido>().puntoInicio=new Vector3(-18,.05f,0);player.transform.position=new Vector3(-18,.05f,0);GameObject.Find("PuntoInicio").transform.position=player.transform.position;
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
        Debug.Log("[FICCT236] Built five levels; 18 provisional classrooms; 4 laboratories; 1 stair; bathrooms on every level; "+pieces+" ProBuilder pieces.");
    }

    public static void ApplyConfirmedFacultyLayout()
    {
        if(Application.isPlaying)throw new InvalidOperationException("Exit Play first");
        building=GameObject.Find("FICCT_Modulo236").transform;
        if(building.Find("Distribucion_Confirmada")!=null)throw new InvalidOperationException("Layout correction already applied");
        font=Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        fontMaterial=AssetDatabase.LoadAssetAtPath<Material>("Assets/FICCT236/Materials/WorldText.mat");
        white=AssetDatabase.LoadAssetAtPath<Material>("Assets/FICCT236/Materials/Hormigon_Claro.mat");
        floor=AssetDatabase.LoadAssetAtPath<Material>("Assets/FICCT236/Materials/Loseta_Clara.mat");
        metal=AssetDatabase.LoadAssetAtPath<Material>("Assets/FICCT236/Materials/Aluminio.mat");
        blue=AssetDatabase.LoadAssetAtPath<Material>("Assets/FICCT236/Materials/Azul_FICCT.mat");
        green=AssetDatabase.LoadAssetAtPath<Material>("Assets/FICCT236/Materials/Verde_Salida.mat");
        wood=AssetDatabase.LoadAssetAtPath<Material>("Assets/FICCT236/Materials/Madera.mat");
        dark=AssetDatabase.LoadAssetAtPath<Material>("Assets/FICCT236/Materials/Equipo_Oscuro.mat");
        screen=AssetDatabase.LoadAssetAtPath<Material>("Assets/FICCT236/Materials/Pantalla.mat");
        UnityEngine.Object.DestroyImmediate(building.Find("Escalera_Este_Emergencia").gameObject);
        var stairCore=building.Find("Escalera_Oeste_Principal");
        var discard=new List<GameObject>();
        foreach(Transform t in stairCore)
            if(t.name=="Frente_Bajo"||t.name=="Frente_Vidrio"||t.name=="Proteccion_Lateral"||
               t.name=="Proteccion_Vestibulo"||t.name=="Cubierta"||t.name=="Dintel_Salida"||
               t.name=="Salida"||t.name=="Salida_Texto"||t.name=="Placa_236"||t.name=="Identificacion_Exterior")
                discard.Add(t.gameObject);
        foreach(var go in discard)UnityEngine.Object.DestroyImmediate(go);
        stairCore.rotation=Quaternion.Euler(0,180,0);
        stairCore.position=new Vector3(-48,0,-4);
        stairCore.name="Escalera_Unica_Izquierda";
        for(int level=0;level<5;level++)
        {
            float y=level*3.6f;
            var p=building.Find(level==0?"00_PlantaBaja":"0"+level+"_Piso");
            UnityEngine.Object.DestroyImmediate(p.Find("Losa").gameObject);
            if(level==0)Box("Losa",p,new Vector3(0,y-.12f,0),new Vector3(48,.24f,20),floor);
            else
            {
                Box("Losa_Principal",p,new Vector3(3,y-.12f,0),new Vector3(42,.24f,20),floor);
                Box("Losa_Oeste_Pasillo",p,new Vector3(-21,y-.12f,3),new Vector3(6,.24f,14),floor);
                Box("Losa_Oeste_Fachada",p,new Vector3(-21,y-.12f,-9.5f),new Vector3(6,.24f,1),floor);
            }
            string left=level==0?"Reserva_PB":level==4?"Laboratorio_1":"Aula_"+(level*10+1);
            string right=level==0?"Biblioteca":level==4?"Laboratorio_2":"Aula_"+(level*10+3);
            string rear=level==0?"Reserva_PB_3":level==4?"Laboratorio_4":"Aula_"+(level*10+6);
            UnityEngine.Object.DestroyImmediate(p.Find(left).gameObject);
            UnityEngine.Object.DestroyImmediate(p.Find(right).gameObject);
            UnityEngine.Object.DestroyImmediate(p.Find(rear).gameObject);
            Room(p,left,-18,level==4?0:-8,-1,y);
            Room(p,right,level==4?0:8,18,-1,y);
            Room(p,rear,level==4?0:8,18,1,y);
            Box("Division_Escalera_Aula",p,new Vector3(-18,y+1.65f,-6),new Vector3(.20f,3.3f,8),white);
            Box("Acceso_Escalera_Izquierdo",p,new Vector3(-23.1f,y+1.65f,-2),new Vector3(1.8f,3.3f,.20f),white);
            Box("Acceso_Escalera_Derecho",p,new Vector3(-18.9f,y+1.65f,-2),new Vector3(1.8f,3.3f,.20f),white);
            Box("Dintel_Escalera",p,new Vector3(-21,y+2.98f,-2),new Vector3(2.4f,.64f,.20f),white);
            Sign("Acceso_Escalera",p,"ESCALERA",new Vector3(-21,y+2.9f,-1.84f),2.4f,blue,new Vector3(0,180,0),.12f);
            if(level==0)
            {
                Box("Salida01_Jamba",p,new Vector3(-24,y+1.65f,-1.6f),new Vector3(.24f,3.3f,.8f),white);
                Box("Salida01_Jamba",p,new Vector3(-24,y+1.65f,1.6f),new Vector3(.24f,3.3f,.8f),white);
                Box("Salida01_Dintel",p,new Vector3(-24,y+2.98f,0),new Vector3(.24f,.64f,2.4f),white);
            }
            else Box("Cierre_Oeste_Pasillo",p,new Vector3(-24,y+1.65f,0),new Vector3(.24f,3.3f,4),white);

            var oldSign=p.Find("Hacia_Este");if(oldSign!=null)UnityEngine.Object.DestroyImmediate(oldSign.gameObject);
            var oldText=p.Find("Hacia_Este_Texto");if(oldText!=null)UnityEngine.Object.DestroyImmediate(oldText.gameObject);
            Sign("Hacia_Banos",p,"BANOS AL FONDO",new Vector3(15.5f,y+2.65f,0),3.5f,blue,new Vector3(0,90,0),.12f);
            Box("Banos_Cierre_Extremo",p,new Vector3(24,y+1.65f,0),new Vector3(.24f,3.3f,4),white);
            Box("Banos_Separacion",p,new Vector3(21,y+1.65f,0),new Vector3(6,3.3f,.20f),white);
            // Two entrance openings on the end wall, in the order seen while advancing down the corridor.
            foreach(int side in new[]{-1,1})
            {
                var bath=Group(side>0?"Bano_Hombres":"Bano_Mujeres",p);
                Box("Muro_Acceso",bath,new Vector3(18,y+1.65f,side*5.9f),new Vector3(.20f,3.3f,8.2f),white);
                Box("Dintel",bath,new Vector3(18,y+2.98f,side*1.05f),new Vector3(.20f,.64f,1.5f),white);
                Sign("Identificacion",bath,side>0?"HOMBRES":"MUJERES",new Vector3(17.84f,y+2.85f,side*1.05f),1.45f,blue,new Vector3(0,90,0),.11f);
                LightAt("Luminaria_Bano",bath,new Vector3(21,y+3.1f,side*5),7,1.5f);
                Box("Lavamanos",bath,new Vector3(22.9f,y+.8f,side*3.5f),new Vector3(1.2f,.2f,1),white);
                for(int i=0;i<2;i++)Box("Sanitario_"+i,bath,new Vector3(21+i*1.5f,y+.4f,side*8.5f),new Vector3(.65f,.8f,.9f),white);
            }
            Box("Banos_Jamba_Central",p,new Vector3(18,y+1.65f,0),new Vector3(.20f,3.3f,.6f),white);
        }
        var pb=building.Find("00_PlantaBaja");
        discard.Clear();
        foreach(Transform t in pb)
            if((t.name=="Antepecho"&&t.position.z>0)||
              ((t.name.StartsWith("Ventanal")||t.name.StartsWith("Marco_"))&&Mathf.Abs(t.position.x-4)<.1f&&t.position.z>9))
                discard.Add(t.gameObject);
        foreach(var go in discard)UnityEngine.Object.DestroyImmediate(go);
        var glassMat=AssetDatabase.LoadAssetAtPath<Material>("Assets/FICCT236/Materials/Vidrio_Azulado.mat");
        Box("Antepecho_Salida02_A",pb,new Vector3(-10.6f,.48f,10),new Vector3(26.8f,.96f,.22f),white);
        Box("Antepecho_Salida02_B",pb,new Vector3(14.6f,.48f,10),new Vector3(18.8f,.96f,.22f),white);
        Box("Ventana_Salida02_A",pb,new Vector3(1.5125f,1.98f,10),new Vector3(2.575f,2.04f,.1f),glassMat);
        Box("Ventana_Salida02_B",pb,new Vector3(6.4875f,1.98f,10),new Vector3(2.575f,2.04f,.1f),glassMat);
        Box("Dintel_Salida02",pb,new Vector3(4,2.98f,10),new Vector3(2.4f,.64f,.22f),white);
        Sign("Salida02",pb,"SALIDA 02 / PATIO",new Vector3(4,2.9f,9.8f),3.5f,green,Vector3.zero,.12f);
        Sign("Salida02_Acceso",pb,"SALIDA 02: PLANTA BAJA",new Vector3(0,2.65f,1.82f),4,green,Vector3.zero,.10f);
        Box("Placa_236_Frontal",building,new Vector3(-23.5f,15,-10.3f),new Vector3(.8f,5,.15f),blue,false);
        Text("Numero_236",building,"2\n3\n6",new Vector3(-23.5f,15,-10.4f),.4f,Color.white,Vector3.zero);
        var outside=GameObject.Find("Exterior").transform;
        foreach(var unused in new[]{"Acceso_Oeste","Acceso_Este"}){var obj=outside.Find(unused);if(obj!=null)UnityEngine.Object.DestroyImmediate(obj.gameObject);}
        outside.Find("Salida01_Principal").position=new Vector3(-26,0,0);
        outside.Find("Salida02_Emergencia").position=new Vector3(4,0,12);
        Box("Acera_Principal",outside,new Vector3(-27,-.06f,-6),new Vector3(6,.12f,18),floor);
        Box("Acera_Posterior",outside,new Vector3(4,-.06f,12),new Vector3(10,.12f,4),floor);
        Group("Distribucion_Confirmada",building);
        EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
    }

    static void Bench(Transform parent,string name,Vector3 pos,float width=3)
    {
        Box(name+"_Asiento",parent,pos+Vector3.up*.45f,new Vector3(width,.12f,.55f),wood);
        Box(name+"_Respaldo",parent,pos+new Vector3(0,.8f,.25f),new Vector3(width,.7f,.10f),wood);
        foreach(int side in new[]{-1,1})Box(name+"_Pata",parent,pos+new Vector3(side*(width*.5f-.25f),.20f,0),new Vector3(.12f,.4f,.5f),metal);
    }

    static void StudyTable(Transform parent,Vector3 pos)
    {
        Box("Mesa_Estudio",parent,pos+Vector3.up*.76f,new Vector3(3,.12f,1.2f),wood);
        foreach(int side in new[]{-1,1})Box("Mesa_Pata",parent,pos+new Vector3(side*1.25f,.36f,0),new Vector3(.12f,.72f,.9f),metal);
        Bench(parent,"Banco_Mesa_A",pos+new Vector3(0,0,-1.1f),2.8f);
        Bench(parent,"Banco_Mesa_B",pos+new Vector3(0,0,1.1f),2.8f);
    }

    public static void ApplyCentralLibraryAndRestAreas()
    {
        if(Application.isPlaying)throw new InvalidOperationException("Exit Play first");
        building=GameObject.Find("FICCT_Modulo236").transform;
        if(building.Find("Biblioteca_Central_Confirmada")!=null)throw new InvalidOperationException("Correction already applied");
        font=Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        fontMaterial=AssetDatabase.LoadAssetAtPath<Material>("Assets/FICCT236/Materials/WorldText.mat");
        white=AssetDatabase.LoadAssetAtPath<Material>("Assets/FICCT236/Materials/Hormigon_Claro.mat");
        floor=AssetDatabase.LoadAssetAtPath<Material>("Assets/FICCT236/Materials/Loseta_Clara.mat");
        metal=AssetDatabase.LoadAssetAtPath<Material>("Assets/FICCT236/Materials/Aluminio.mat");
        blue=AssetDatabase.LoadAssetAtPath<Material>("Assets/FICCT236/Materials/Azul_FICCT.mat");
        green=AssetDatabase.LoadAssetAtPath<Material>("Assets/FICCT236/Materials/Verde_Salida.mat");
        wood=AssetDatabase.LoadAssetAtPath<Material>("Assets/FICCT236/Materials/Madera.mat");
        for(int level=0;level<5;level++)
        {
            float y=level*3.6f;
            var p=building.Find(level==0?"00_PlantaBaja":"0"+level+"_Piso");
            if(level>0)
            {
                foreach(Transform room in p)
                    if(room.name.StartsWith("Aula_")||room.name.StartsWith("Laboratorio_"))
                        foreach(Transform item in room)
                            if(item.name.StartsWith("Tabique_")||item.name=="Dintel_Puerta"||item.name=="Marco_A"||item.name=="Marco_B"||item.name.StartsWith("Identificacion"))
                                item.position+=Vector3.forward*(item.position.z>0?1:-1);
                foreach(Transform t in p)
                {
                    if(t.name=="Nivel")t.position=new Vector3(t.position.x,t.position.y,2.82f);
                    if(t.name=="Division_Aulas"||t.name=="Division_Laboratorios"||t.name=="Division_Escalera_Aula")
                    {t.position=new Vector3(t.position.x,t.position.y,Mathf.Sign(t.position.z)*6.5f);t.localScale=new Vector3(1,1,7f/8f);}
                }
                if(level==1||level==2)
                {
                    var room=p.Find("Aula_"+(level*10+6));UnityEngine.Object.DestroyImmediate(room.gameObject);
                    var rest=Group("Descanso_Estudio",p);
                    Bench(rest,"Banco_Posterior",new Vector3(13,y,9.1f),6);
                    StudyTable(rest,new Vector3(10.5f,y,6));
                    StudyTable(rest,new Vector3(15.7f,y,6));
                    Sign("Zona_Descanso",rest,"DESCANSO / ESTUDIO",new Vector3(13,y+2.6f,9.8f),5,blue,Vector3.zero,.15f);
                    LightAt("Luz_Descanso",rest,new Vector3(13,y+3.1f,6),9,2);
                }
            }
            // Align stair access with the wider circulation line, leaving the stair itself unchanged.
            foreach(Transform t in p)
            {
                if(t.name.StartsWith("Acceso_Escalera")||t.name=="Dintel_Escalera")t.position+=Vector3.back;
                if(level==0&&t.name=="Division_Escalera_Aula"){t.position+=Vector3.back*.5f;t.localScale=new Vector3(1,1,7f/8f);}
            }
            var old=p.Find("Banos_Separacion");if(old!=null)UnityEngine.Object.DestroyImmediate(old.gameObject);
            old=p.Find("Banos_Jamba_Central");if(old!=null)UnityEngine.Object.DestroyImmediate(old.gameObject);
            foreach(int side in new[]{-1,1})
            {
                var bath=p.Find(side>0?"Bano_Hombres":"Bano_Mujeres");
                var remove=new List<GameObject>();
                foreach(Transform t in bath)if(t.name=="Muro_Acceso"||t.name=="Dintel"||t.name.StartsWith("Identificacion"))remove.Add(t.gameObject);
                foreach(var go in remove)UnityEngine.Object.DestroyImmediate(go);
                Box("Muro_Acceso",bath,new Vector3(18,y+1.65f,side*6.425f),new Vector3(.20f,3.3f,7.15f),white);
                Box("Dintel",bath,new Vector3(18,y+2.98f,side*2.1f),new Vector3(.20f,.64f,1.5f),white);
                Sign("Identificacion",bath,side>0?"HOMBRES":"MUJERES",new Vector3(17.84f,y+2.85f,side*2.1f),1.45f,blue,new Vector3(0,90,0),.11f);
                Box("Jamba_Interior",bath,new Vector3(18,y+1.65f,side*.975f),new Vector3(.20f,3.3f,.75f),white);
                Box("Separacion_Limpieza",bath,new Vector3(21,y+1.65f,side*.9f),new Vector3(6,3.3f,.18f),white);
            }
            var clean=Group("Deposito_Limpieza",p);
            Box("Dintel_Deposito",clean,new Vector3(18,y+2.8f,0),new Vector3(.2f,1,1.2f),white);
            Sign("Cartel_Limpieza",clean,"LIMPIEZA",new Vector3(17.84f,y+2.75f,0),1.2f,blue,new Vector3(0,90,0),.10f);
            Box("Estanteria",clean,new Vector3(23,y+1,0),new Vector3(.5f,2,1.3f),metal);
            for(int i=0;i<3;i++)Box("Suministros_"+i,clean,new Vector3(22.5f,y+.25f+i*.55f,.25f),new Vector3(.4f,.35f,.4f),blue);
        }

        var pb=building.Find("00_PlantaBaja");
        var discard=new List<GameObject>();
        foreach(Transform t in pb)
            if(t.name.StartsWith("Reserva_PB")||t.name=="Biblioteca"||t.name=="Caja"||t.name=="Division_Aulas"||
               t.name.StartsWith("Pasillo_")||t.name=="Nivel"||t.name.StartsWith("Salida02_Acceso"))
                discard.Add(t.gameObject);
        foreach(var go in discard)UnityEngine.Object.DestroyImmediate(go);

        var library=Group("Biblioteca",pb);
        foreach(int side in new[]{-1,1})
        {
            foreach(int zside in new[]{-1,1})Box("Cerramiento_Biblioteca",library,new Vector3(side*12,1.65f,zside*5.75f),new Vector3(.20f,3.3f,8.5f),white);
            Box("Dintel_Biblioteca",library,new Vector3(side*12,2.98f,0),new Vector3(.20f,.64f,3),white);
            Sign("Acceso_Biblioteca",library,"BIBLIOTECA",new Vector3(side*12-side*.16f,2.85f,0),3,blue,new Vector3(0,side>0?90:-90,0),.15f);
            Sign("Biblioteca_Acceso_Exterior",library,"BIBLIOTECA",new Vector3(side*12+side*.16f,2.85f,0),3,blue,new Vector3(0,side>0?-90:90,0),.15f);
            for(int shelf=0;shelf<3;shelf++)Box("Estanteria",library,new Vector3(side*10.8f,1.1f,shelf==1?3.3f:-6+shelf*6),new Vector3(.7f,2.2f,2.5f),wood);
        }
        foreach(int zside in new[]{-1,1})
        foreach(float x in new[]{-6f,0f,6f})
        {StudyTable(library,new Vector3(x,0,zside*6));LightAt("Luz_Biblioteca",library,new Vector3(x,3.1f,zside*5),10,1.5f);}
        var restPB=Group("Descanso_PlantaBaja",pb);
        Bench(restPB,"Banco_1",new Vector3(-15,0,8.7f),4);
        Bench(restPB,"Banco_2",new Vector3(-21,0,8.7f),4);
        Bench(restPB,"Banco_3",new Vector3(-15,0,4.8f),4);
        LightAt("Luz_Descanso_PB",restPB,new Vector3(-18,3.1f,5),12,2);
        Sign("Descanso_PB",restPB,"DESCANSO / ACCESO ESCALERA",new Vector3(-18,2.6f,9.8f),7,blue,Vector3.zero,.14f);
        var cash=Group("Caja",pb);
        Box("Mostrador",cash,new Vector3(15,.55f,-6.5f),new Vector3(4,1.1f,1),wood);
        Sign("Caja_Identificacion",cash,"CAJA",new Vector3(15,2.5f,-9.7f),3,blue,new Vector3(0,180,0),.17f);
        LightAt("Luz_Caja",cash,new Vector3(15,3.1f,-5),8,1.5f);
        // Library entrance on the photographed front facade; clear passage, no opaque window across it.
        discard.Clear();
        foreach(Transform t in pb)
            if((t.name=="Antepecho"&&t.position.z<0)||((t.name.StartsWith("Ventanal")||t.name.StartsWith("Marco_"))&&Mathf.Abs(t.position.x-4)<.1f&&t.position.z< -9))
                discard.Add(t.gameObject);
        foreach(var go in discard)UnityEngine.Object.DestroyImmediate(go);
        var glassMat=AssetDatabase.LoadAssetAtPath<Material>("Assets/FICCT236/Materials/Vidrio_Azulado.mat");
        Box("Antepecho_Biblioteca_A",pb,new Vector3(-10.6f,.48f,-10),new Vector3(26.8f,.96f,.22f),white);
        Box("Antepecho_Biblioteca_B",pb,new Vector3(14.6f,.48f,-10),new Vector3(18.8f,.96f,.22f),white);
        Box("Ventana_Biblioteca_A",pb,new Vector3(1.5125f,1.98f,-10),new Vector3(2.575f,2.04f,.1f),glassMat);
        Box("Ventana_Biblioteca_B",pb,new Vector3(6.4875f,1.98f,-10),new Vector3(2.575f,2.04f,.1f),glassMat);
        Box("Dintel_Entrada_Biblioteca",pb,new Vector3(4,2.98f,-10),new Vector3(2.4f,.64f,.22f),white);
        Sign("Biblioteca_Fachada",pb,"BIBLIOTECA FICCT",new Vector3(4,2.95f,-10.20f),5,blue,Vector3.zero,.18f);
        Group("Biblioteca_Central_Confirmada",building);
        EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
    }

    public static void ApplyOpenStairsAndPerimeterBenches()
    {
        if(Application.isPlaying)throw new InvalidOperationException("Exit Play first");
        building=GameObject.Find("FICCT_Modulo236").transform;
        if(building.Find("Escalera_Abierta_Bancas")!=null)throw new InvalidOperationException("Correction already applied");
        font=Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        fontMaterial=AssetDatabase.LoadAssetAtPath<Material>("Assets/FICCT236/Materials/WorldText.mat");
        white=AssetDatabase.LoadAssetAtPath<Material>("Assets/FICCT236/Materials/Hormigon_Claro.mat");
        metal=AssetDatabase.LoadAssetAtPath<Material>("Assets/FICCT236/Materials/Aluminio.mat");
        blue=AssetDatabase.LoadAssetAtPath<Material>("Assets/FICCT236/Materials/Azul_FICCT.mat");
        wood=AssetDatabase.LoadAssetAtPath<Material>("Assets/FICCT236/Materials/Madera.mat");
        for(int level=0;level<5;level++)
        {
            float y=level*3.6f;
            var floorRoot=building.Find(level==0?"00_PlantaBaja":"0"+level+"_Piso");
            var discard=new List<GameObject>();
            foreach(Transform t in floorRoot)
                if(t.name.StartsWith("Acceso_Escalera")||t.name=="Dintel_Escalera"||t.name=="Hacia_Oeste"||t.name=="Hacia_Oeste_Texto")
                    discard.Add(t.gameObject);
            foreach(var go in discard)UnityEngine.Object.DestroyImmediate(go);
            if(level>0)Sign("Escalera_Senal_Lateral",floorRoot,"ESCALERA",new Vector3(-16,y+2.65f,-2.84f),3.5f,blue,new Vector3(0,180,0),.13f);
            if(level==1||level==2)
            {
                var rest=floorRoot.Find("Descanso_Estudio");
                for(int child=rest.childCount-1;child>=0;child--)UnityEngine.Object.DestroyImmediate(rest.GetChild(child).gameObject);
                foreach(int side in new[]{-1,1})
                {
                    float x=side<0?8.35f:17.65f;
                    string name=side<0?"Banca_Lateral_Izquierda":"Banca_Lateral_Derecha";
                    Box(name+"_Asiento",rest,new Vector3(x,y+.45f,6.4f),new Vector3(.55f,.12f,6),wood);
                    for(int leg=0;leg<4;leg++)Box(name+"_Pata",rest,new Vector3(x,y+.20f,3.8f+leg*1.7f),new Vector3(.45f,.4f,.10f),metal);
                }
                foreach(float x in new[]{11.2f,14.8f})
                {
                    Box("Mesa_Independiente",rest,new Vector3(x,y+.76f,6.2f),new Vector3(2.4f,.12f,1.2f),wood);
                    foreach(int side in new[]{-1,1})Box("Mesa_Soporte",rest,new Vector3(x+side,y+.36f,6.2f),new Vector3(.10f,.72f,.85f),metal);
                }
                Sign("Descanso_Cartel_Lateral",rest,"DESCANSO",new Vector3(8.16f,y+2.3f,6),2.5f,blue,new Vector3(0,-90,0),.13f);
                LightAt("Luz_Descanso",rest,new Vector3(13,y+3.1f,6),9,2);
            }
        }
        // Replace opaque panels by open rails while retaining collision protection at every exposed edge.
        var stairs=building.Find("Escalera_Unica_Izquierda");
        var guards=new List<Transform>();
        foreach(Transform t in stairs)
            if(t.name=="Proteccion_Hueco"||t.name=="Proteccion_Descanso"||t.name=="Proteccion_Final_Escalera")guards.Add(t);
        foreach(var t in guards)
        {
            var pos=t.position;float width=t.GetComponent<BoxCollider>().size.x;
            float baseY=pos.y-.6f;
            string name=t.name+"_Baranda";
            UnityEngine.Object.DestroyImmediate(t.gameObject);
            Box(name+"_Pasamanos",stairs,new Vector3(pos.x,baseY+1.1f,pos.z),new Vector3(width,.07f,.07f),metal);
            Box(name+"_Travesano",stairs,new Vector3(pos.x,baseY+.55f,pos.z),new Vector3(width,.06f,.06f),metal);
            int sections=Mathf.Max(1,Mathf.CeilToInt(width/1.4f));
            for(int i=0;i<=sections;i++)Box(name+"_Poste",stairs,new Vector3(pos.x-width*.5f+width*i/sections,baseY+.55f,pos.z),new Vector3(.06f,1.1f,.06f),metal);
        }
        Group("Escalera_Abierta_Bancas",building);
        EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
    }

    public static void ApplySquareLibraryTablesAndBlueChairs()
    {
        if(Application.isPlaying)throw new InvalidOperationException("Exit Play first");
        var library=GameObject.Find("Biblioteca").transform;
        if(library.Find("Mobiliario_Biblioteca_Confirmado")!=null)throw new InvalidOperationException("Furniture already corrected");
        var remove=new List<GameObject>();
        foreach(Transform t in library)
            if(t.name=="Mesa_Estudio"||t.name=="Mesa_Pata"||t.name.StartsWith("Banco_Mesa"))remove.Add(t.gameObject);
        foreach(var go in remove)UnityEngine.Object.DestroyImmediate(go);
        var tabletop=Mat("Biblioteca_Mesa_Clara",new Color(.87f,.87f,.84f),0,.35f);
        var chairBlue=Mat("Biblioteca_Silla_Azul",new Color(.025f,.24f,.70f),0,.4f);
        var support=Mat("Biblioteca_Estructura_Clara",new Color(.72f,.75f,.76f),.25f,.35f);
        int index=0;
        foreach(int row in new[]{-1,1})
        foreach(float x in new[]{-6f,0f,6f})
        {
            var table=Group("Mesa_Biblioteca_"+(++index),library);
            var center=new Vector3(x,0,row*6);
            Box("Tablero_Cuadrado",table,center+Vector3.up*.76f,new Vector3(1.8f,.12f,1.8f),tabletop);
            foreach(int sx in new[]{-1,1})
            foreach(int sz in new[]{-1,1})
                Box("Pata_Mesa",table,center+new Vector3(sx*.72f,.35f,sz*.72f),new Vector3(.08f,.7f,.08f),support);
            int seat=0;
            foreach(var offset in new[]{Vector3.forward,Vector3.back,Vector3.left,Vector3.right})
            {
                var chair=Group("Silla_Azul_"+(++seat),table);
                var pos=center+offset*1.25f;chair.position=pos;
                Box("Asiento_Azul",chair,pos+Vector3.up*.46f,new Vector3(.48f,.10f,.48f),chairBlue);
                Box("Respaldo_Azul",chair,pos+new Vector3(0,.84f,-.22f),new Vector3(.48f,.62f,.06f),chairBlue);
                foreach(int sx in new[]{-1,1})
                foreach(int sz in new[]{-1,1})
                    Box("Pata_Silla",chair,pos+new Vector3(sx*.19f,.21f,sz*.18f),new Vector3(.045f,.42f,.045f),support);
                chair.rotation=Quaternion.LookRotation(-offset);
            }
        }
        Group("Mobiliario_Biblioteca_Confirmado",library);
        EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
    }

    public static void ApplyOpenGroundFloorRestCorner()
    {
        if(Application.isPlaying)throw new InvalidOperationException("Exit Play first.");
        var p=GameObject.Find("00_PlantaBaja").transform;
        if(p.Find("Descanso_PB_Esquina_Abierta")!=null)return;
        white=AssetDatabase.LoadAssetAtPath<Material>("Assets/FICCT236/Materials/Hormigon_Claro.mat");
        glass=AssetDatabase.LoadAssetAtPath<Material>("Assets/FICCT236/Materials/Vidrio_Azulado.mat");
        metal=AssetDatabase.LoadAssetAtPath<Material>("Assets/FICCT236/Materials/Aluminio.mat");
        foreach(var r in p.GetComponentsInChildren<MeshRenderer>())
        {
            if(r.transform.parent!=p)continue;
            var b=r.bounds;
            if((r.name=="Muro_Lateral" && b.center.x < -23) ||
               (b.center.z < -9.8f && b.center.x < -11.9f && (r.name.StartsWith("Ventanal")||r.name.StartsWith("Marco_"))) ||
               r.name=="Antepecho_Biblioteca_A")
                UnityEngine.Object.DestroyImmediate(r.gameObject);
        }
        // Keep the library facade from x=-12 onward; the corner to its left is open.
        Box("Antepecho_Biblioteca_A",p,new Vector3(-4.6f,.48f,-10),new Vector3(14.8f,.96f,.22f),white);
        Box("Ventanal_Borde_Biblioteca",p,new Vector3(-10.1125f,1.98f,-10),new Vector3(3.775f,2.04f,.1f),glass);
        Box("Marco_Borde_Biblioteca",p,new Vector3(-10.1125f,2.56f,-9.93f),new Vector3(3.775f,.055f,.05f),metal,false);
        Box("Marco_Borde_Vertical",p,new Vector3(-11.97f,1.98f,-9.93f),new Vector3(.055f,2.04f,.05f),metal,false);
        Group("Descanso_PB_Esquina_Abierta",p);
        EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
    }

    static void ReflectDepth(Transform root)
    {
        var ts=root.GetComponentsInChildren<Transform>(true);
        var ps=new Vector3[ts.Length];var qs=new Quaternion[ts.Length];
        for(int i=0;i<ts.Length;i++){
            var t=ts[i];var v=t.position;ps[i]=new Vector3(v.x,v.y,-v.z);
            var f=t.forward;var u=t.up;f.z=-f.z;u.z=-u.z;qs[i]=Quaternion.LookRotation(f,u);
        }
        for(int i=0;i<ts.Length;i++){ts[i].position=ps[i];ts[i].rotation=qs[i];}
    }

    public static void ApplyFrontPorticoAndRecessedStairs()
    {
        if(Application.isPlaying)throw new InvalidOperationException("Exit Play first.");
        building=GameObject.Find("FICCT_Modulo236").transform;
        if(building.Find("Portico_Frontal_Escalera_Retranqueada")!=null)return;
        white=AssetDatabase.LoadAssetAtPath<Material>("Assets/FICCT236/Materials/Hormigon_Claro.mat");
        glass=AssetDatabase.LoadAssetAtPath<Material>("Assets/FICCT236/Materials/Vidrio_Azulado.mat");
        metal=AssetDatabase.LoadAssetAtPath<Material>("Assets/FICCT236/Materials/Aluminio.mat");
        blue=AssetDatabase.LoadAssetAtPath<Material>("Assets/FICCT236/Materials/Azul_FICCT.mat");
        green=AssetDatabase.LoadAssetAtPath<Material>("Assets/FICCT236/Materials/Verde_Salida.mat");
        font=Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        fontMaterial=AssetDatabase.LoadAssetAtPath<Material>("Assets/FICCT236/Materials/WorldText.mat");
        ReflectDepth(building.Find("Escalera_Unica_Izquierda"));
        for(int level=0;level<5;level++){
            var p=building.Find(level==0?"00_PlantaBaja":"0"+level+"_Piso");
            if(level==0){
                var wall=p.Find("Division_Escalera_Aula");if(wall!=null)UnityEngine.Object.DestroyImmediate(wall.gameObject);
                ReflectDepth(p.Find("Descanso_PlantaBaja"));
                var rest=p.Find("Descanso_PlantaBaja");
                var bench=Group("Banca_Lateral_Biblioteca",rest);bench.position=new Vector3(-15,0,-4.8f);
                var items=new List<Transform>();foreach(Transform t in rest)if(t.name.StartsWith("Banco_3"))items.Add(t);
                foreach(var t in items)t.SetParent(bench,true);
                bench.rotation=Quaternion.Euler(0,90,0);bench.position+=new Vector3(2.5f,0,2.3f);
            }else{
                // Swap the west classroom bays with the stair cutout; keep the other rooms intact.
                var a=p.Find(level==4?"Laboratorio_1":"Aula_"+(level*10+1));
                var b=p.Find(level==4?"Laboratorio_3":"Aula_"+(level*10+4));
                ReflectDepth(a);ReflectDepth(b);PreserveLeftBoardAfterDepthSwap(a);PreserveLeftBoardAfterDepthSwap(b);
                var selected=new List<Transform>();
                foreach(Transform t in p)if(t.name.StartsWith("Losa_Oeste")||t.name=="Division_Escalera_Aula"||t.name.StartsWith("Escalera_Senal_Lateral"))selected.Add(t);
                foreach(var t in selected)ReflectDepth(t);
            }
        }
        var pb=building.Find("00_PlantaBaja");var library=pb.Find("Biblioteca");
        var discard=new List<GameObject>();
        foreach(Transform t in library)
            if(t.name=="Cerramiento_Biblioteca"||t.name=="Dintel_Biblioteca"||t.name.StartsWith("Acceso_Biblioteca")||t.name.StartsWith("Biblioteca_Acceso_Exterior"))discard.Add(t.gameObject);
        foreach(var go in discard)UnityEngine.Object.DestroyImmediate(go);
        foreach(int side in new[]{-1,1})
            Box("Biblioteca_Lateral_Cerrado",library,new Vector3(side*12,1.65f,1.75f),new Vector3(.20f,3.3f,16.5f),white);
        // A covered exterior passage runs in front of the recessed library wall.
        discard.Clear();
        foreach(Transform t in pb){
            var r=t.GetComponent<MeshRenderer>();
            if(r!=null && r.bounds.center.z< -9.7f && t.name!="Franja_Superior" &&
                !t.name.StartsWith("Salida01") && !t.name.StartsWith("Losa"))discard.Add(t.gameObject);
            else if(t.name.StartsWith("Salida02"))discard.Add(t.gameObject);
        }
        foreach(var go in discard)UnityEngine.Object.DestroyImmediate(go);
        // Library has one front opening only, centered at x=4.
        Box("Biblioteca_Frente_Izquierdo",library,new Vector3(-4.6f,1.65f,-6.5f),new Vector3(14.8f,3.3f,.22f),white);
        Box("Biblioteca_Frente_Derecho",library,new Vector3(8.6f,1.65f,-6.5f),new Vector3(6.8f,3.3f,.22f),white);
        Box("Biblioteca_Dintel_Frontal",library,new Vector3(4,2.98f,-6.5f),new Vector3(2.4f,.64f,.22f),white);
        foreach(float x in new[]{2.75f,5.25f})
            Box("Marco_Entrada_Biblioteca",library,new Vector3(x,1.3f,-6.5f),new Vector3(.07f,2.6f,.12f),metal);
        Sign("Biblioteca_Entrada_Frontal",library,"BIBLIOTECA FICCT",new Vector3(4,2.95f,-6.66f),5,blue,Vector3.zero,.18f);
        Box("Biblioteca_Cierre_Puerta_Posterior_Bajo",library,new Vector3(4,.48f,10),new Vector3(2.4f,.96f,.22f),white);
        Box("Biblioteca_Cierre_Puerta_Posterior_Vidrio",library,new Vector3(4,1.98f,10),new Vector3(2.4f,2.04f,.10f),glass);
        // Move the front row of furniture behind the recessed wall, preserving individual chairs.
        foreach(Transform t in library){
            if(t.name.StartsWith("Mesa_Biblioteca_")){
                var rs=t.GetComponentsInChildren<MeshRenderer>();float z=0;
                foreach(var r in rs)if(r.name=="Tablero_Cuadrado")z=r.bounds.center.z;
                if(z<0)t.position+=Vector3.forward*2.2f;
            }
            if(t.name=="Estanteria"&&t.position.z < -5)t.position+=Vector3.forward*2;
        }
        // The alternative opening belongs to the open rest area, not to the library.
        var outside=GameObject.Find("Exterior").transform;
        outside.Find("Salida02_Emergencia").position=new Vector3(-18,0,-11);
        Sign("Salida02_Frontal_Descanso",pb,"SALIDA / PATIO",new Vector3(-18,2.8f,-6.6f),3.5f,green,new Vector3(0,180,0),.14f);
        Group("Portico_Frontal_Escalera_Retranqueada",building);
        EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
    }

    static void PreserveLeftBoardAfterDepthSwap(Transform room)
    {
        float center=room.Find("Dintel_Puerta").position.x;
        foreach(Transform t in room){
            if(!(t.name.StartsWith("Pizarra")||t.name.StartsWith("Mesa_")||t.name.StartsWith("Monitor_")||
                t.name.StartsWith("Pantalla_")||t.name.StartsWith("Silla_")||t.name.StartsWith("Respaldo_")||t.name=="Soporte_Mesa"))continue;
            var p=t.position;p.x=2*center-p.x;t.position=p;
            var f=t.forward;var u=t.up;f.x=-f.x;u.x=-u.x;t.rotation=Quaternion.LookRotation(f,u);
        }
    }
}
