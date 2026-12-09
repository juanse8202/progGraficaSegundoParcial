using UnityEngine;

/// <summary>Keep world-space labels on the dynamic font atlas, with depth testing supplied by their material.</summary>
[ExecuteAlways, RequireComponent(typeof(TextMesh))]
public sealed class FICCTWorldText : MonoBehaviour
{
    Texture previousAtlas;
    MaterialPropertyBlock block;
    TextMesh textMesh;
    Renderer textRenderer;

    void OnEnable()
    {
        textMesh=GetComponent<TextMesh>();
        textRenderer=GetComponent<Renderer>();
        previousAtlas=null;
        if(textMesh.font!=null)textMesh.font.RequestCharactersInTexture(textMesh.text,textMesh.fontSize,textMesh.fontStyle);
    }

    void LateUpdate()
    {
        if(textMesh==null||textMesh.font==null||textRenderer==null)return;
        var atlas=textMesh.font.material.mainTexture;
        if(atlas==previousAtlas)return;
        if(block==null)block=new MaterialPropertyBlock();
        textRenderer.GetPropertyBlock(block);
        block.SetTexture("_MainTex",atlas);
        textRenderer.SetPropertyBlock(block);
        previousAtlas=atlas;
    }
}
