using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public static class InkPipeline
{
    public static void Install()
    {
        const string path="Assets/InkPipeline.asset";
        var asset=AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>(path);
        if(!asset){
            var renderer=ScriptableObject.CreateInstance<UniversalRendererData>();
            AssetDatabase.CreateAsset(renderer,"Assets/InkRenderer.asset");
            asset=UniversalRenderPipelineAsset.Create(renderer);
            asset.msaaSampleCount=2;
            asset.shadowDistance=66;
            asset.shadowCascadeCount=2;
            asset.useSRPBatcher=true;
            asset.supportsHDR=false;
            AssetDatabase.CreateAsset(asset,path);
        }
        GraphicsSettings.defaultRenderPipeline=asset;
        QualitySettings.renderPipeline=asset;
        AssetDatabase.SaveAssets();
    }
}
