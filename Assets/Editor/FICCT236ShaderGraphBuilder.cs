using System;
using System.Collections;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEngine;

// Uses the installed Shader Graph editor API. No generated hand-written shader.
public static class FICCT236ShaderGraphBuilder
{
    const BindingFlags F = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static;
    static Type T(string name) { return UnityEngine.Assemblies.CurrentAssemblies.GetLoadedAssemblies().Select(a=>a.GetType(name)).First(t=>t!=null); }
    static object New(string name) { return Activator.CreateInstance(T(name),true); }
    static object Call(object o,string name,params object[] args)
    {
        var methods=o.GetType().GetMethods(F).Where(m=>m.Name==name&&!m.ContainsGenericParameters);
        foreach(var m in methods) {
            var p=m.GetParameters(); if(p.Length<args.Length||p.Skip(args.Length).Any(x=>!x.IsOptional))continue;
            if(args.Where((v,i)=>v!=null&&!p[i].ParameterType.IsInstanceOfType(v)).Any())continue;
            return m.Invoke(o,args.Concat(p.Skip(args.Length).Select(x=>x.DefaultValue)).ToArray());
        }
        throw new MissingMethodException(o.GetType().Name,name);
    }
    static void Set(object o,string n,object v) { o.GetType().GetProperty(n,F).SetValue(o,v); }
    static object Property(object graph,string name,string reference,object value,bool color)
    {
        object prop=New("UnityEditor.ShaderGraph.Internal."+(color?"ColorShaderProperty":"Vector1ShaderProperty"));
        Set(prop,"displayName",name); Set(prop,"overrideReferenceName",reference); Set(prop,"value",value);
        Call(graph,"AddGraphInput",prop);
        object node=New("UnityEditor.ShaderGraph.PropertyNode"); Call(graph,"AddNode",node); Set(node,"property",prop); return node;
    }
    static void Edge(object g,object a,int ai,object b,int bi) { Call(g,"Connect",Call(a,"GetSlotReference",ai),Call(b,"GetSlotReference",bi)); }
    static void Place(object node,float x,float y)
    {
        object state=node.GetType().GetProperty("drawState",F).GetValue(node);
        Set(state,"position",new Rect(x,y,230,180));Set(node,"drawState",state);
    }
    [MenuItem("FICCT/Etapa 6/Crear Shader Graph de senales")]
    public static void Crear()
    {
        const string path="Assets/FICCT236/Shaders/SenalEmergencia.shadergraph";
        if(System.IO.File.Exists(path))throw new InvalidOperationException("El graph ya existe; editarlo sin sobrescribirlo.");
        System.IO.Directory.CreateDirectory("Assets/FICCT236/Shaders");
        object graph=New("UnityEditor.ShaderGraph.GraphData"); Call(graph,"AddContexts");
        object target=New("UnityEditor.Rendering.Universal.ShaderGraph.UniversalTarget");
        Call(target,"TrySetActiveSubTarget",T("UnityEditor.Rendering.Universal.ShaderGraph.UniversalUnlitSubTarget"));
        var targets=Array.CreateInstance(T("UnityEditor.ShaderGraph.Target"),1);targets.SetValue(target,0);
        Type fields=T("UnityEditor.ShaderGraph.BlockFields");
        var descriptors=new System.Collections.Generic.List<object>();
        foreach(string n in new[]{"Position","Normal","Tangent"})descriptors.Add(fields.GetNestedType("VertexDescription",F).GetField(n,F).GetValue(null));
        descriptors.Add(fields.GetNestedType("SurfaceDescription",F).GetField("BaseColor",F).GetValue(null));
        var blocks=Array.CreateInstance(descriptors[0].GetType(),descriptors.Count);for(int i=0;i<descriptors.Count;i++)blocks.SetValue(descriptors[i],i);
        Call(graph,"InitializeOutputs",targets,blocks);
        Call(graph,"AddCategory",T("UnityEditor.ShaderGraph.CategoryData").GetMethod("DefaultCategory",F).Invoke(null,new object[]{null}));
        Set(graph,"path","FICCT236");
        object normal=Property(graph,"Normal verde","_Normal",new Color(.025f,.32f,.12f),true);
        object alerta=Property(graph,"Emergencia ambar","_Alerta",new Color(.95f,.49f,.025f),true);
        object rojo=Property(graph,"Bloqueada roja","_Rojo",new Color(.75f,.025f,.02f),true);
        object emergencia=Property(graph,"Estado emergencia","_Emergencia",0f,false);
        object bloqueo=Property(graph,"Estado bloqueada","_Bloqueada",0f,false);
        object pulso=Property(graph,"Brillo moderado","_Pulso",1f,false);
        object lerp=New("UnityEditor.ShaderGraph.LerpNode"),lerp2=New("UnityEditor.ShaderGraph.LerpNode"),mul=New("UnityEditor.ShaderGraph.MultiplyNode");
        foreach(object n in new[]{lerp,lerp2,mul}){Call(graph,"AddNode",n);Call(n,"UpdateNodeAfterDeserialization");}
        Edge(graph,normal,0,lerp,0);Edge(graph,alerta,0,lerp,1);Edge(graph,emergencia,0,lerp,2);
        Edge(graph,lerp,3,lerp2,0);Edge(graph,rojo,0,lerp2,1);Edge(graph,bloqueo,0,lerp2,2);
        Edge(graph,lerp2,3,mul,0);Edge(graph,pulso,0,mul,1);
        var getNodes=graph.GetType().GetMethods(F).First(m=>m.Name=="GetNodes"&&m.IsGenericMethodDefinition&&m.GetParameters().Length==0).MakeGenericMethod(T("UnityEditor.ShaderGraph.BlockNode"));
        object baseColor=((IEnumerable)getNodes.Invoke(graph,null)).Cast<object>().First(n=>((string)n.GetType().GetProperty("displayName",F).GetValue(n)).Contains("Base Color"));
        Edge(graph,mul,2,baseColor,0);
        Place(normal,-900,0);Place(alerta,-900,180);Place(emergencia,-900,360);
        Place(rojo,-600,450);Place(bloqueo,-600,630);Place(pulso,-250,600);
        Place(lerp,-570,0);Place(lerp2,-230,0);Place(mul,110,0);
        Set(graph.GetType().GetProperty("vertexContext",F).GetValue(graph),"position",new Vector2(500,-250));
        Set(graph.GetType().GetProperty("fragmentContext",F).GetValue(graph),"position",new Vector2(500,120));
        Call(graph,"ValidateGraph");
        T("UnityEditor.ShaderGraph.FileUtilities").GetMethod("WriteShaderGraphToDisk",F).Invoke(null,new[]{(object)path,graph});
        AssetDatabase.ImportAsset(path,ImportAssetOptions.ForceSynchronousImport);
        var shader=AssetDatabase.LoadAssetAtPath<Shader>(path);if(!shader)throw new Exception("Shader Graph no importado");
        var material=new Material(shader);AssetDatabase.CreateAsset(material,"Assets/FICCT236/Materials/SenalEmergencia.mat");AssetDatabase.SaveAssets();
    }
}
