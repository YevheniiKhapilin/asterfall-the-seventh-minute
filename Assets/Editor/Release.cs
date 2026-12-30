using System;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditor.Build.Reporting;
using UnityEngine;
using System.IO;

public static class Release
{
    const string Scene="Assets/Windward.unity";
    static void Prepare(){
        if(!File.Exists(Scene)){
            var boot=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
            EditorSceneManager.SaveScene(boot,Scene);
        }
        EditorBuildSettings.scenes=new[]{new EditorBuildSettingsScene(Scene,true)};
        PlayerSettings.productName="Asterfall";
        PlayerSettings.companyName="Windward";
        PlayerSettings.fullScreenMode=FullScreenMode.Windowed;
        PlayerSettings.defaultScreenWidth=1440;
        PlayerSettings.defaultScreenHeight=900;
        PlayerSettings.SplashScreen.show=false;
        PlayerSettings.runInBackground=true;
        PlayerSettings.SetApplicationIdentifier(UnityEditor.Build.NamedBuildTarget.Standalone,"com.windward.asterfall");
        AssetDatabase.SaveAssets();
    }
    public static void QA()=>Build(BuildTarget.StandaloneOSX,"QA/Asterfall.app",true);
    public static void LocalMac()=>Build(BuildTarget.StandaloneOSX,"LocalMac/Asterfall.app");
    public static void Mac()=>Build(BuildTarget.StandaloneOSX,"macOS/Asterfall.app");
    public static void Windows()=>Build(BuildTarget.StandaloneWindows64,"Windows/Asterfall.exe");
    public static void Linux()=>Build(BuildTarget.StandaloneLinux64,"Linux/Asterfall.x86_64");
    static void Build(BuildTarget target,string path,bool tests=false){
        Prepare();
        if(!BuildPipeline.IsBuildTargetSupported(BuildTargetGroup.Standalone,target))throw new Exception("Install Unity module for "+target);
        var report=BuildPipeline.BuildPlayer(new BuildPlayerOptions { scenes=new[]{Scene},locationPathName="Builds/"+path,target=target,options=BuildOptions.None,extraScriptingDefines=tests?new[]{"ASTER_QA"}:Array.Empty<string>() });
        if(report.summary.result!=BuildResult.Succeeded)throw new Exception(report.summary.result.ToString());
    }
}
