using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class FICCT236IluminacionBuilder
{
    static GameObject Box(string nombre,Transform padre,Vector3 posicion,Vector3 tamano,Material material)
    {
        var go=(GameObject)typeof(FICCT236Builder).GetMethod("Box",BindingFlags.Static|BindingFlags.NonPublic).Invoke(null,new object[]{nombre,padre,posicion,tamano,material,false});
        go.layer=2;foreach(var c in go.GetComponents<Collider>())UnityEngine.Object.DestroyImmediate(c);return go;
    }
    static SenalEmergenciaModulo236 Senal(Transform padre,string nombre,Vector3 pos,float giro,string normal,string alarma,string bloqueo,bool oeste,Material material)
    {
        var root=new GameObject(nombre);root.transform.SetParent(padre,false);root.transform.position=pos;root.layer=2;
        var panel=Box("Panel_ShaderGraph",root.transform,pos,new Vector3(2.9f,.72f,.06f),material);
        var text=new GameObject("Texto_Senal");text.layer=2;text.transform.SetParent(root.transform,false);text.transform.localPosition=new Vector3(0,0,-.038f);
        var tm=text.AddComponent<TextMesh>();tm.font=Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");tm.fontSize=48;tm.characterSize=.024f;tm.anchor=TextAnchor.MiddleCenter;tm.alignment=TextAlignment.Center;tm.color=Color.white;tm.text=normal;
        text.GetComponent<Renderer>().sharedMaterial=AssetDatabase.LoadAssetAtPath<Material>("Assets/FICCT236/Materials/WorldText.mat");text.AddComponent<FICCTWorldText>();
        root.transform.rotation=Quaternion.Euler(0,giro,0);
        var s=root.AddComponent<SenalEmergenciaModulo236>();s.panel=panel.GetComponent<Renderer>();s.texto=tm;s.normal=normal;s.emergencia=alarma;s.bloqueada=bloqueo;s.dependeSalidaOeste=oeste;return s;
    }
    [MenuItem("FICCT/Etapa 6/Instalar senales y luminarias")]
    public static void Construir()
    {
        var scene=SceneManager.GetActiveScene();if(Application.isPlaying||scene.path!="Assets/Scenes/FICCT_Modulo236.unity")throw new InvalidOperationException("Abrir escena principal fuera de Play");
        if(GameObject.Find("Etapa6_Senalizacion_Luces"))throw new InvalidOperationException("Etapa 6 ya instalada");
        var material=AssetDatabase.LoadAssetAtPath<Material>("Assets/FICCT236/Materials/SenalEmergencia.mat");if(!material)throw new Exception("Crear Shader Graph primero");
        var root=new GameObject("Etapa6_Senalizacion_Luces");Undo.RegisterCreatedObjectUndo(root,"Instalar etapa 6");
        var manager=root.AddComponent<IluminacionEmergenciaModulo236>();manager.emergencia=UnityEngine.Object.FindAnyObjectByType<Modulo236Emergencia>();
        var all=UnityEngine.Object.FindObjectsByType<Light>();manager.fuego=all.Where(l=>l.GetComponentInParent<Fuego>()).ToArray();manager.independientes=all.Where(l=>!l.GetComponentInParent<Fuego>()&&l.type==LightType.Directional).ToArray();
        manager.normales=all.Except(manager.fuego).Except(manager.independientes).ToArray();
        manager.panelesNormales=GameObject.Find("FICCT_Modulo236").GetComponentsInChildren<Renderer>().Where(r=>r.name.Contains("Luminaria")||r.name.EndsWith("_Panel")&&(r.name.StartsWith("Luz_")||r.name.StartsWith("Pasillo_"))).ToArray();
        var signs=new List<SenalEmergenciaModulo236>();var lights=new List<Light>();
        var metal=AssetDatabase.LoadAssetAtPath<Material>("Assets/FICCT236/Materials/Aluminio.mat");
        for(int piso=0;piso<5;piso++){
            float y=piso*Modulo236Dimensiones.AlturaPiso;
            foreach(float x in (piso==0?new float[0]:new[]{-8f,8f,20f})){
                signs.Add(Senal(root.transform,"P"+piso+"_Pasillo_Hacia_Escalera_"+x,new Vector3(x,y+2.8f,0),270,"^ ESCALERA / BAJAR","EVACUAR\n^ ESCALERA / BAJAR","",false,material));
                signs.Add(Senal(root.transform,"P"+piso+"_Pasillo_Regreso_"+x,new Vector3(x-.08f,y+2.8f,0),90,"ESCALERA: REGRESE","EVACUAR\nESCALERA: REGRESE","",false,material));
            }
            signs.Add(Senal(root.transform,"P"+piso+"_Acceso_Escalera",new Vector3(-15,y+2.65f,2.05f),0,piso==0?"SALIDA: HACIA EL PATIO":"ESCALERA - PISO "+piso,piso==0?"EVACUAR HACIA EL PATIO":"EVACUAR: BAJAR", "",false,material));
            if(piso>0)signs.Add(Senal(root.transform,"P"+piso+"_Descanso_Escalera",new Vector3(-15,y+.45f,8.85f),0,"ESCALERA\nCONTINUE BAJANDO","EVACUAR\nCONTINUE BAJANDO","",false,material));
            // Five corridor lights, two stair lights, and two room wings per level.
            var puntos=new List<Vector3>();foreach(float x in new[]{-20f,-10f,0f,10f,20f})puntos.Add(new Vector3(x,y+2.9f,0));
            puntos.Add(new Vector3(-16.5f,y+2.5f,4));puntos.Add(new Vector3(-13.5f,y+2.5f,7.8f));
            puntos.Add(new Vector3(0,y+2.9f,-6));puntos.Add(new Vector3(8,y+2.9f,6));
            for(int i=0;i<puntos.Count;i++){
                var fixture=new GameObject("P"+piso+"_Luminaria_Emergencia_"+i);fixture.transform.SetParent(root.transform,false);fixture.transform.position=puntos[i];fixture.layer=2;
                Box("Carcasa_Emergencia",fixture.transform,puntos[i]+Vector3.up*.11f,new Vector3(.38f,.12f,.20f),metal);
                var led=Box("LED_Reserva",fixture.transform,puntos[i],new Vector3(.28f,.055f,.14f),material);
                var l=fixture.AddComponent<Light>();l.type=LightType.Point;l.color=new Color(.72f,.84f,1);l.intensity=2.1f;l.range=7;l.shadows=LightShadows.None;l.enabled=false;lights.Add(l);
            }
        }
        signs.Add(Senal(root.transform,"Salida_Oeste",new Vector3(-23.5f,2.6f,0),270,"SALIDA OESTE","SALIDA OESTE\nEVACUACION","X  SALIDA BLOQUEADA\nUSE SALIDA FRONTAL",true,material));
        signs.Add(Senal(root.transform,"Biblioteca_Unica_Salida",new Vector3(4,2.7f,-6.38f),180,"SALIDA BIBLIOTECA\nPUERTA FRONTAL","EVACUAR\nPUERTA FRONTAL","",false,material));
        signs.Add(Senal(root.transform,"Alternativa_Oeste",new Vector3(-20.5f,2.7f,1.7f),0,"SALIDA FRONTAL / PATIO","EVACUAR: SALIDA FRONTAL","X OESTE BLOQUEADA\nSALIDA FRONTAL / PATIO",true,material));
        signs.Add(Senal(root.transform,"Salida_Frontal",new Vector3(-18,2.65f,-6.5f),180,"SALIDA FRONTAL\nSIGA AL PATIO","EVACUAR\nSIGA AL PATIO","",false,material));
        signs.Add(Senal(root.transform,"Patio_Rumbo_Encuentro",new Vector3(-12,1.8f,-18),180,"< PUNTO DE ENCUENTRO","EVACUAR\n< PUNTO DE ENCUENTRO","",false,material));
        signs.Add(Senal(root.transform,"Punto_Encuentro",new Vector3(0,1.9f,-26),180,"PUNTO DE ENCUENTRO","ZONA SEGURA\nPUNTO DE ENCUENTRO","",false,material));
        manager.reserva=lights.ToArray();manager.senales=signs.ToArray();root.AddComponent<PruebasIluminacionModulo236>();
        EditorUtility.SetDirty(manager);EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);AssetDatabase.SaveAssets();
    }
}
