using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;
using System.IO;
public static class HunterBuild {
 [MenuItem("Hunter/Open jungle")]
 public static void Open(){EditorSceneManager.OpenScene("Assets/Scenes/Jungle.unity");}
 [MenuItem("Hunter/Build Windows")]
 public static void Build(){
  PlayerSettings.productName="The Hunter Complete";
  PlayerSettings.companyName="Kala";
  PlayerSettings.fullScreenMode=FullScreenMode.Windowed;
  PlayerSettings.defaultScreenWidth=1920;PlayerSettings.defaultScreenHeight=1080;
  Directory.CreateDirectory("Build");
  var report=BuildPipeline.BuildPlayer(new[]{"Assets/Scenes/Jungle.unity"},"Build/TheHunter.exe",BuildTarget.StandaloneWindows64,BuildOptions.None);
  if(report.summary.result!=BuildResult.Succeeded)throw new System.Exception("Build failed. Check the Editor log.");
 }
}
