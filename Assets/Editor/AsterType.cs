using System.Collections.Generic;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.TextCore.LowLevel;

public static class AsterType
{
    const string Dir="Assets/Resources/Type/";
    static TMP_FontAsset Face(string name,string source){
        string path=Dir+name+".asset";
        var face=AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(path);
        if(face)return face;
        var font=AssetDatabase.LoadAssetAtPath<Font>(Dir+source+".ttf");
        face=TMP_FontAsset.CreateFontAsset(font,56,6,GlyphRenderMode.SDFAA,1024,1024,AtlasPopulationMode.Dynamic,true);
        face.name=name;
        AssetDatabase.CreateAsset(face,path);
        AssetDatabase.AddObjectToAsset(face.material,face);
        AssetDatabase.AddObjectToAsset(face.atlasTexture,face);
        return face;
    }
    [MenuItem("Asterfall/Configure type")]
    public static void Install(){
        const string file="Assets/Resources/TMP Settings.asset";
        var settings=AssetDatabase.LoadAssetAtPath<TMP_Settings>(file);
        if(!settings){
            settings=ScriptableObject.CreateInstance<TMP_Settings>();
            AssetDatabase.CreateAsset(settings,file);
        }
        var body=Face("Body","SourceSans3-Regular");
        var label=Face("Label","SourceSans3-Semibold");
        var heading=Face("Heading","Alegreya-Bold");
        TMP_Settings.defaultFontAsset=body;
        TMP_Settings.fallbackFontAssets=new List<TMP_FontAsset>{body};
        heading.fallbackFontAssetTable=new List<TMP_FontAsset>{label,body};
        label.fallbackFontAssetTable=new List<TMP_FontAsset>{body};
        foreach(Object asset in new Object[]{settings,heading,label,body})EditorUtility.SetDirty(asset);
        AssetDatabase.SaveAssets();
    }
}
