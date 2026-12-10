using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.ProBuilder;
using UnityEngine.SceneManagement;

public static class FICCT236AlturasYBanos
{
    static readonly BindingFlags Flags=BindingFlags.Static|BindingFlags.NonPublic;
    static Material blanco,metal,azul,meson,interior,espejo;
    static Transform edificio;
    static GameObject Caja(string nombre,Transform padre,Vector3 pos,Vector3 size,Material mat,bool col=true)
    {
        var go=(GameObject)typeof(FICCT236Builder).GetMethod("Box",Flags).Invoke(null,new object[]{nombre,padre,pos,size,mat,col});
        Undo.RegisterCreatedObjectUndo(go,"Actualizar modulo");return go;
    }
    static Transform Grupo(string nombre,Transform padre)
    {
        var go=new GameObject(nombre);go.transform.SetParent(padre,false);Undo.RegisterCreatedObjectUndo(go,"Actualizar modulo");return go.transform;
    }
    static Material Mat(string nombre,Color color,float smooth=.3f,float metallic=0)
    {
        var path="Assets/FICCT236/Materials/"+nombre+".mat";
        var m=AssetDatabase.LoadAssetAtPath<Material>(path);
        if(!m){m=new Material(blanco);AssetDatabase.CreateAsset(m,path);}
        m.SetColor("_BaseColor",color);m.SetFloat("_Smoothness",smooth);m.SetFloat("_Metallic",metallic);EditorUtility.SetDirty(m);return m;
    }
    static void Preparar()
    {
        if(Application.isPlaying)throw new InvalidOperationException("Salir de Play.");
        if(SceneManager.GetActiveScene().path!="Assets/Scenes/FICCT_Modulo236.unity")throw new InvalidOperationException("Escena incorrecta.");
        edificio=GameObject.Find("FICCT_Modulo236").transform;
        blanco=AssetDatabase.LoadAssetAtPath<Material>("Assets/FICCT236/Materials/Hormigon_Claro.mat");
        metal=AssetDatabase.LoadAssetAtPath<Material>("Assets/FICCT236/Materials/Aluminio.mat");
        azul=AssetDatabase.LoadAssetAtPath<Material>("Assets/FICCT236/Materials/Azul_FICCT.mat");
    }
    static void Alto(Transform t,float extra)
    {
        var r=t.GetComponent<Renderer>();float h=r.bounds.size.y;
        Undo.RecordObject(t,"Aumentar altura");var s=t.localScale;s.y*=(h+extra)/h;t.localScale=s;t.position+=Vector3.up*(extra*.5f);
    }
    [MenuItem("FICCT/Arquitectura/Elevar pisos 40cm y ajustar camara")]
    public static void Elevar()
    {
        Preparar();if(edificio.Find("Altura_4m_Confirmada"))throw new InvalidOperationException("Altura ya aplicada.");
        var scene=SceneManager.GetActiveScene();
        AssetDatabase.CopyAsset(scene.path,AssetDatabase.GenerateUniqueAssetPath("Assets/FICCT236/Backups/FICCT_Antes_Altura4m.unity"));
        var nav=AssetDatabase.LoadAssetAtPath<UnityEngine.AI.NavMeshData>("Assets/FICCT236/Navigation/Modulo236_NavMesh.asset");
        if(nav)AssetDatabase.CopyAsset(AssetDatabase.GetAssetPath(nav),AssetDatabase.GenerateUniqueAssetPath("Assets/FICCT236/Backups/NavMesh_Antes_Altura4m.asset"));
        Undo.IncrementCurrentGroup();Undo.SetCurrentGroupName("Elevar modulo 40cm por piso");
        int paredes=0;
        for(int l=0;l<5;l++)
        {
            var p=edificio.Find(l==0?"00_PlantaBaja":"0"+l+"_Piso");
            float baseAnterior=l*3.6f;
            foreach(var t in p.GetComponentsInChildren<Transform>())
            {
                string n=t.name.ToLowerInvariant();var r=t.GetComponent<Renderer>();
                if((t.GetComponent<Light>()||n.Contains("luminaria"))&&t.position.y-baseAnterior>2.8f&&t.position.y-baseAnterior<3.4f)
                {Undo.RecordObject(t,"Elevar luz");t.position+=Vector3.up*.4f;continue;}
                if(!r||t.GetComponent<TextMesh>())continue;
                var b=r.bounds;float top=b.max.y-baseAnterior;
                if(n.Contains("techo")&&Mathf.Abs(top-3.6f)<.08f){Undo.RecordObject(t,"Elevar techo");t.position+=Vector3.up*.4f;continue;}
                bool estructura=n.Contains("muro")||n.Contains("pared")||n.Contains("division")||n.Contains("separacion")||n.Contains("dintel")||n.Contains("franja")||n.Contains("cierre")||n.Contains("cerramiento")||n.Contains("tabique")||n.Contains("pilar")||n.Contains("jamba")||n.Contains("esquina");
                bool ventana=n.Contains("ventana")||n=="marco_vertical";
                if((estructura&&(Mathf.Abs(top-3.3f)<.1f||Mathf.Abs(top-3.6f)<.1f))||(ventana&&Mathf.Abs(top-3)<.1f))
                {Alto(t,.4f);paredes++;}
            }
            Undo.RecordObject(p,"Elevar nivel");p.position+=Vector3.up*(l*.4f);
        }
        foreach(Transform t in edificio)
        {
            if(t.name=="Cubierta_Edificio"){Undo.RecordObject(t,"Elevar cubierta");t.position+=Vector3.up*2;}
            if(t.name=="Columna_Fachada")Alto(t,2);
            if(t.name.StartsWith("Placa_236")||t.name=="Numero_236"){Undo.RecordObject(t,"Elevar identificacion");t.position+=Vector3.up*1.6f;}
        }
        ReconstruirEscalera();
        foreach(var npc in UnityEngine.Object.FindObjectsByType<NPCModulo236>())
        {
            int level=Mathf.Clamp(Mathf.RoundToInt(npc.transform.position.y/3.6f),0,4);
            Undo.RecordObject(npc.transform,"Elevar NPC");npc.transform.position+=Vector3.up*(level*.4f);Undo.RecordObject(npc,"Elevar patrulla");
            if(npc.recorridoNormal!=null)for(int i=0;i<npc.recorridoNormal.Length;i++){var q=npc.recorridoNormal[i];q.y+=level*.4f;npc.recorridoNormal[i]=q;}
        }
        var cam=Camera.main;if(cam){Undo.RecordObject(cam,"Ampliar vista");cam.fieldOfView=72;}
        Grupo("Altura_4m_Confirmada",edificio);
        EditorSceneManager.MarkSceneDirty(scene);
        Debug.Log("[Arquitectura] Altura entre pisos 4m, altura libre 3.76m; "+paredes+" elementos altos adaptados. Camara FOV72.");
    }
    static void Viga(string n,Transform p,Vector3 a,Vector3 b,float grosor,Material mat)
    {var g=Caja(n,p,(a+b)*.5f,new Vector3(grosor,Vector3.Distance(a,b),grosor),mat);g.transform.up=(b-a).normalized;}
    static void ReconstruirEscalera()
    {
        var p=edificio.Find("Escalera_Unica_Izquierda");
        var old=new List<GameObject>();foreach(Transform t in p)old.Add(t.gameObject);foreach(var g in old)Undo.DestroyObjectImmediate(g);
        Undo.RecordObject(p,"Normalizar nucleo");p.position=Vector3.zero;p.rotation=Quaternion.identity;p.localScale=Vector3.one;
        var piedra=AssetDatabase.LoadAssetAtPath<Material>("Assets/FICCT236/Materials/Grada_Gris.mat");
        var madera=AssetDatabase.LoadAssetAtPath<Material>("Assets/FICCT236/Materials/Madera.mat");
        var suelo=AssetDatabase.LoadAssetAtPath<Material>("Assets/FICCT236/Materials/Loseta_Clara.mat");
        for(int l=0;l<5;l++)
        {
            float y=l*4;
            Caja("Vestibulo_"+l,p,new Vector3(-15,y-.12f,3),new Vector3(6,.24f,2),suelo);
            Caja("Proteccion_Central_"+l,p,new Vector3(-15,y+.55f,4.03f),new Vector3(.8f,1.1f,.065f),metal);
            if(l==4)continue;
            var run=Grupo("Giro_Izquierda_Derecha_"+l,p);
            Caja("Descanso_"+l,run,new Vector3(-15,y+1.88f,8),new Vector3(6,.24f,2),piedra);
            for(int j=0;j<10;j++)
            {
                Caja("Peldano_Ida_"+l+"_"+j,run,new Vector3(-16.5f,y+(j+1)*.2f-.1f,4+(j+.5f)*.3f),new Vector3(2.1f,.2f,.3f),piedra);
                Caja("Peldano_Vuelta_"+l+"_"+j,run,new Vector3(-13.5f,y+2+(j+1)*.2f-.1f,7-(j+.5f)*.3f),new Vector3(2.1f,.2f,.3f),piedra);
            }
            foreach(float s in new[]{-1.1f,1.1f})
            {
                float a=-16.5f+s,b=-13.5f+s;
                Viga("Pasamanos_Ida",run,new Vector3(a,y+1,4),new Vector3(a,y+3,7),.075f,madera);
                Viga("Travesano_Ida",run,new Vector3(a,y+.5f,4),new Vector3(a,y+2.5f,7),.06f,metal);
                Viga("Pasamanos_Vuelta",run,new Vector3(b,y+3,7),new Vector3(b,y+5,4),.075f,madera);
                Viga("Travesano_Vuelta",run,new Vector3(b,y+2.5f,7),new Vector3(b,y+4.5f,4),.06f,metal);
                for(int k=0;k<=6;k++)
                {
                    float z=4+k*.5f,h=k/3f;
                    Viga("Poste_Ida",run,new Vector3(a,y+h,z),new Vector3(a,y+h+1,z),.05f,metal);
                    Viga("Poste_Vuelta",run,new Vector3(b,y+4-h,z),new Vector3(b,y+5-h,z),.05f,metal);
                }
            }
            Viga("Pasamanos_Descanso",run,new Vector3(-17.9f,y+3.1f,8.96f),new Vector3(-12.1f,y+3.1f,8.96f),.075f,madera);
            Viga("Travesano_Descanso",run,new Vector3(-17.9f,y+2.55f,8.96f),new Vector3(-12.1f,y+2.55f,8.96f),.06f,metal);
            for(int k=0;k<=6;k++)Viga("Poste_Descanso",run,new Vector3(-17.9f+k*5.8f/6,y+2,8.96f),new Vector3(-17.9f+k*5.8f/6,y+3.1f,8.96f),.05f,metal);
        }
    }
    static GameObject Cubeta(string nombre,Transform padre,Vector3 pos,float rx,float rz,float alto)
    {
        const int n=24;var vs=new List<Vector3>();var fs=new List<Face>();
        for(int ring=0;ring<3;ring++)for(int i=0;i<n;i++)
        {
            float a=i*Mathf.PI*2/n;float factor=ring==0?1:ring==1?.78f:.35f;
            vs.Add(new Vector3(Mathf.Cos(a)*rx*factor,ring<2?0:-alto,Mathf.Sin(a)*rz*factor));
        }
        for(int ring=0;ring<2;ring++)for(int i=0;i<n;i++)
        {int j=(i+1)%n;fs.Add(new Face(new[]{ring*n+i,(ring+1)*n+i,ring*n+j,ring*n+j,(ring+1)*n+i,(ring+1)*n+j}));}
        var mesh=ProBuilderMesh.Create(vs,fs);mesh.ToMesh();mesh.Refresh();
        var go=mesh.gameObject;go.name=nombre;go.layer=6;go.transform.SetParent(padre,false);go.transform.position=pos;go.GetComponent<Renderer>().sharedMaterial=blanco;
        Undo.RegisterCreatedObjectUndo(go,"Crear sanitario");return go;
    }
    [MenuItem("FICCT/Arquitectura/Equipar banos con tres cabinas")]
    public static void Banos()
    {
        Preparar();meson=Mat("Banos_Meson_Gris",new Color(.43f,.47f,.48f),.65f);
        interior=Mat("Banos_Interior_Cubeta",new Color(.50f,.65f,.68f),.7f);
        var puerta=Mat("Banos_Cabina_Arena",new Color(.68f,.72f,.73f),.25f);
        string mirrorPath="Assets/FICCT236/Materials/Banos_Espejo.mat";
        espejo=AssetDatabase.LoadAssetAtPath<Material>(mirrorPath);
        if(!espejo){espejo=new Material(Shader.Find("FICCT/EspejoPlanar"));AssetDatabase.CreateAsset(espejo,mirrorPath);}
        for(int l=0;l<5;l++)foreach(int side in new[]{-1,1})
        {
            var p=edificio.Find((l==0?"00_PlantaBaja":"0"+l+"_Piso")+"/"+(side>0?"Bano_Hombres":"Bano_Mujeres"));
            if(p.Find("Mobiliario_Tres_Cabinas"))throw new InvalidOperationException("Banos ya equipados.");
            var old=new List<GameObject>();foreach(Transform t in p)if(t.name=="Lavamanos"||t.name.StartsWith("Sanitario_"))old.Add(t.gameObject);
            foreach(var g in old)Undo.DestroyObjectImmediate(g);
            var m=Grupo("Mobiliario_Tres_Cabinas",p);float y=l*4;
            Caja("Mueble_Lavamanos",m,new Vector3(23.53f,y+.40f,side*4.1f),new Vector3(.62f,.74f,5.6f),puerta);
            Caja("Meson_Frente",m,new Vector3(23.12f,y+.86f,side*4.1f),new Vector3(.16f,.09f,5.7f),meson);
            Caja("Meson_Fondo",m,new Vector3(23.80f,y+.86f,side*4.1f),new Vector3(.12f,.09f,5.7f),meson);
            foreach(float center in new[]{2.1f,4f,5.9f})
            {
                float z=side*center;
                Cubeta("Lavamanos_Ceramico",m,new Vector3(23.45f,y+.91f,z),.29f,.39f,.16f);
                Caja("Fondo_Lavamanos",m,new Vector3(23.45f,y+.755f,z),new Vector3(.22f,.015f,.30f),interior,false);
                Caja("Desague",m,new Vector3(23.45f,y+.766f,z),new Vector3(.05f,.012f,.05f),metal,false);
                Caja("Grifo_Base",m,new Vector3(23.72f,y+1.02f,z),new Vector3(.045f,.26f,.045f),metal);
                Caja("Grifo_Cano",m,new Vector3(23.63f,y+1.14f,z),new Vector3(.20f,.045f,.045f),metal);
            }
            foreach(float center in new[]{1.43f,3.05f,4.95f,6.77f})
                Caja("Meson_Entre_Cubetas",m,new Vector3(23.46f,y+.86f,side*center),new Vector3(.55f,.09f,center<2||center>6?.24f:1.10f),meson);
            var mirror=Caja("Espejo_Lavamanos",m,new Vector3(23.88f,y+1.72f,side*4.1f),new Vector3(.025f,1.12f,5.6f),espejo,false);
            mirror.layer=2;var reflection=mirror.AddComponent<FICCTEspejoPlano>();reflection.alturaBase=y;reflection.lado=side;
            foreach(float v in new[]{-.58f,.58f})Caja("Marco_Espejo_Horizontal",m,new Vector3(23.84f,y+1.72f+v,side*4.1f),new Vector3(.055f,.04f,5.7f),metal,false);
            foreach(float z in new[]{1.27f,6.93f})Caja("Marco_Espejo_Vertical",m,new Vector3(23.84f,y+1.72f,side*z),new Vector3(.055f,1.20f,.045f),metal,false);
            for(int i=0;i<4;i++)Caja("Tabique_Cabina_"+i,m,new Vector3(19.1f,y+1.15f,side*(3.65f+i*2)),new Vector3(2,.065f+2.1f,.07f),puerta);
            for(int i=0;i<3;i++)
            {
                float z=side*(4.65f+i*2);var cabina=Grupo("Cabina_"+(i+1),m);
                Caja("Frente_Cabina_A",cabina,new Vector3(20.1f,y+1.15f,z-side*.73f),new Vector3(.075f,2.1f,.48f),puerta);
                Caja("Frente_Cabina_B",cabina,new Vector3(20.1f,y+1.15f,z+side*.73f),new Vector3(.075f,2.1f,.48f),puerta);
                var hoja=Caja("Puerta_Cabina",cabina,new Vector3(19.66f,y+1.12f,z-side*.38f),new Vector3(.055f,1.94f,.90f),puerta);
                hoja.transform.rotation=Quaternion.Euler(0,-side*75,0);
                Caja("Manija_Cabina",cabina,new Vector3(20,y+1.10f,z+side*.28f),new Vector3(.08f,.04f,.10f),metal,false);
                Caja("Inodoro_Base",cabina,new Vector3(18.85f,y+.20f,z),new Vector3(.48f,.40f,.46f),blanco);
                Cubeta("Inodoro_Asiento",cabina,new Vector3(18.94f,y+.44f,z),.43f,.30f,.13f);
                Caja("Inodoro_Agua",cabina,new Vector3(18.94f,y+.31f,z),new Vector3(.30f,.015f,.24f),interior,false);
                Caja("Inodoro_Cisterna",cabina,new Vector3(18.4f,y+.62f,z),new Vector3(.24f,.55f,.57f),blanco);
                Caja("Inodoro_Pulsador",cabina,new Vector3(18.4f,y+.91f,z),new Vector3(.08f,.025f,.10f),metal,false);
            }
        }
        AssetDatabase.SaveAssets();EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
        Debug.Log("[Banos] Diez banos, 3 lavamanos y espejo frente al acceso, 3 cabinas individuales enfrente.");
    }

    [MenuItem("FICCT/Arquitectura/Verificar banos en Play")]
    public static void ProbarBanos(){GameObject.Find("Etapa3_Evacuacion").GetComponent<Modulo236Verificacion>().ProbarBanos();}
}
