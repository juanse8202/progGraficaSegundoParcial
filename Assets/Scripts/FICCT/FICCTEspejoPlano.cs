using UnityEngine;
using UnityEngine.Rendering;

/// <summary>Reflejo planar local. Solo se activa cerca del bano y en su mismo nivel.</summary>
[RequireComponent(typeof(Renderer))]
public sealed class FICCTEspejoPlano : MonoBehaviour
{
    public float alturaBase;
    public float lado=1;
    public Vector3 normal=Vector3.left;
    Camera reflejo;
    RenderTexture textura;
    Material material;
    bool inversionPrevia;
    void OnEnable()
    {
        if(!Application.isPlaying)return;
        textura=new RenderTexture(512,512,16,RenderTextureFormat.ARGB32){name="Reflejo_"+name,filterMode=FilterMode.Bilinear};
        textura.Create();
        material=new Material(GetComponent<Renderer>().sharedMaterial);material.SetTexture("_BaseMap",textura);
        GetComponent<Renderer>().material=material;
        var go=new GameObject("Camara_Reflejo_"+name);reflejo=go.AddComponent<Camera>();
        reflejo.enabled=false;reflejo.targetTexture=textura;reflejo.depth=-100;
        reflejo.clearFlags=CameraClearFlags.SolidColor;reflejo.backgroundColor=new Color(.18f,.21f,.23f);
        reflejo.cullingMask=~((1<<2)|(1<<5));reflejo.allowHDR=false;reflejo.allowMSAA=false;
        RenderPipelineManager.beginCameraRendering+=Antes;
        RenderPipelineManager.endCameraRendering+=Despues;
    }
    void LateUpdate()
    {
        if(!reflejo)return;
        var vista=Camera.main;
        bool activo=vista&&vista.transform.position.y>=alturaBase&&vista.transform.position.y<alturaBase+Modulo236Dimensiones.AlturaPiso&&
            vista.transform.position.z*lado>0&&Vector3.Distance(vista.transform.position,transform.position)<9;
        reflejo.enabled=activo;if(!activo)return;
        Vector3 n=normal.normalized;Vector3 punto=transform.position+n*.018f;
        float d=-Vector3.Dot(n,punto);
        var r=Matrix4x4.identity;
        r.m00=1-2*n.x*n.x;r.m01=-2*n.x*n.y;r.m02=-2*n.x*n.z;r.m03=-2*d*n.x;
        r.m10=-2*n.y*n.x;r.m11=1-2*n.y*n.y;r.m12=-2*n.y*n.z;r.m13=-2*d*n.y;
        r.m20=-2*n.z*n.x;r.m21=-2*n.z*n.y;r.m22=1-2*n.z*n.z;r.m23=-2*d*n.z;
        reflejo.transform.position=r.MultiplyPoint(vista.transform.position);
        reflejo.transform.rotation=Quaternion.LookRotation(Vector3.Reflect(vista.transform.forward,n),Vector3.Reflect(vista.transform.up,n));
        reflejo.worldToCameraMatrix=vista.worldToCameraMatrix*r;
        reflejo.fieldOfView=vista.fieldOfView;reflejo.aspect=vista.aspect;reflejo.nearClipPlane=.04f;reflejo.farClipPlane=40;
        var puntoCamara=reflejo.worldToCameraMatrix.MultiplyPoint(punto);
        var normalCamara=reflejo.worldToCameraMatrix.MultiplyVector(n).normalized;
        var plano=new Vector4(normalCamara.x,normalCamara.y,normalCamara.z,-Vector3.Dot(puntoCamara,normalCamara));
        reflejo.projectionMatrix=vista.CalculateObliqueMatrix(plano);
    }
    void Antes(ScriptableRenderContext contexto,Camera camara){if(camara==reflejo){inversionPrevia=GL.invertCulling;GL.invertCulling=!inversionPrevia;}}
    void Despues(ScriptableRenderContext contexto,Camera camara){if(camara==reflejo)GL.invertCulling=inversionPrevia;}
    void OnDisable()
    {
        RenderPipelineManager.beginCameraRendering-=Antes;RenderPipelineManager.endCameraRendering-=Despues;
        if(reflejo)Destroy(reflejo.gameObject);
        if(textura){textura.Release();Destroy(textura);}
        if(material)Destroy(material);
    }
}
