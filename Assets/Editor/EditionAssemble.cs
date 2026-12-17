using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using Canopy;
using V=System.Numerics.Vector3;
using System.Collections.Generic;
using System.IO;
using static Canopy.Hunt;

public static class EditionAssemble{
 static Vector3 U(V p)=>new Vector3(p.X,p.Y,p.Z);
 static Material mat;
 static Dictionary<string,GameObject> models=new Dictionary<string,GameObject>();
 static Transform Group(string name,Transform parent=null){
  var t=new GameObject(name).transform;t.SetParent(parent);return t;
 }
 static GameObject Save(string name,Shape s,V pivot,int from,int until,Prop obstacle=null){
  if(models.ContainsKey(name))return models[name];
  int n=until-from;
  var mesh=new Mesh{name=name,indexFormat=UnityEngine.Rendering.IndexFormat.UInt32};
  var points=new Vector3[n];var colors=new Color32[n];var ids=new int[n];
  for(int i=0;i<n;i++){
   points[i]=U(s.pts[i+from]-pivot);int c=s.colors[i+from];ids[i]=i;
   colors[i]=new Color32((byte)(c>>16),(byte)(c>>8),(byte)c,255);
  }
  mesh.vertices=points;mesh.colors32=colors;mesh.triangles=ids;mesh.RecalculateNormals();mesh.RecalculateBounds();
  AssetDatabase.CreateAsset(mesh,"Assets/Models/"+name+".asset");
  var obj=new GameObject(name);
  obj.AddComponent<MeshFilter>().sharedMesh=mesh;obj.AddComponent<MeshRenderer>().sharedMaterial=mat;
  if(obstacle!=null){
   var o=obj.AddComponent<ValleyObstacle>();o.kind=obstacle.kind;o.height=obstacle.height;o.radius=obstacle.radius;
  }
  var prefab=PrefabUtility.SaveAsPrefabAsset(obj,"Assets/Prefabs/"+name+".prefab");
  Object.DestroyImmediate(obj);models[name]=prefab;return prefab;
 }
 static MeshFilter Place(GameObject prefab,Transform parent,V p){
  var go=(GameObject)PrefabUtility.InstantiatePrefab(prefab,parent);
  go.transform.position=U(p);return go.GetComponent<MeshFilter>();
 }
 public static void Create(){
  const string file="Assets/Scenes/Jungle.unity";
  if(File.Exists("Assets/Settings/Hunt Rules.asset"))throw new System.Exception("Scene already assembled. Open Jungle instead.");
  var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
  var world=Group("01   Kala Valley");
  var terrain=Group("Ground, river and undergrowth",world);
  var groups=new[]{Group("Trees and palms",world),Group("Rocks",world),Group("Fallen logs",world),Group("Caretaker village",world)};
  var actors=Group("02   Playable hunters");var wild=Group("03   Wildlife");var camp=Group("04   Caretakers");
  var rig=Group("05   Camera and game rules");
  var control=rig.gameObject.AddComponent<HunterGame>();
  control.balance=ScriptableObject.CreateInstance<HuntSettings>();
  AssetDatabase.CreateAsset(control.balance,"Assets/Settings/Hunt Rules.asset");
  var light=Group("06   Afternoon sun").gameObject.AddComponent<Light>();light.type=LightType.Directional;light.shadows=LightShadows.Soft;
  light.transform.rotation=Quaternion.Euler(49,213,0);control.sunrise=light;RenderSettings.sun=light;
  var camera=rig.gameObject.AddComponent<Camera>();camera.tag="MainCamera";camera.fieldOfView=54;
  camera.clearFlags=CameraClearFlags.SolidColor;camera.backgroundColor=new Color(1,.92f,.72f);
  rig.position=new Vector3(-31,3,-27);rig.rotation=Quaternion.Euler(16,35,0);rig.gameObject.AddComponent<AudioListener>();
  mat=new Material(Shader.Find("Canopy/Sun"));AssetDatabase.CreateAsset(mat,"Assets/Materials/Valley Sun.mat");control.surface=mat;
  var game=new Hunt();game.Start(2);
  var island=new Island(game);
  int first=island.cuts[0],last=island.cuts[island.cuts.Count-1];
  Place(Save("River valley",island,V.Zero,0,first),terrain,V.Zero);
  Place(Save("Forest border and grass",island,V.Zero,last,island.pts.Count),terrain,V.Zero);
  int tree=0;
  for(int i=0;i<game.props.Count;i++){
   var o=game.props[i];var name=new[]{"Canopy tree","Moss rock","Trail log","Thatch hut"}[o.kind];
   if(o.kind==0)name+=" "+(1+tree++%16).ToString("00");
   var f=Place(Save(name,island,o.p,island.cuts[i],island.cuts[i+1],o),groups[o.kind],o.p);
   f.name=name+"  "+i;
  }
  var cast=new Cast(Resources.Load<TextAsset>("Stag").bytes);
  MeshFilter Character(string name,int type,Transform parent,V pos){
   cast.Clear();cast.Draw(game,new Actor(type,V.Zero));return Place(Save(name,cast,V.Zero,0,cast.pts.Count),parent,pos);
  }
  control.hunters=new MeshFilter[3];control.entry=Group("Start position",actors);control.entry.position=U(game.entry);
  for(int i=0;i<3;i++){
   game.skin=i;control.hunters[i]=Character(game.HeroName,0,actors,game.entry+P(i*1.8f,0));
  }
  control.animals=new MeshFilter[7];control.animalStarts=new Transform[7];
  for(int i=0;i<7;i++){
   var a=game.actors[i];var f=Character(a.type==1?"Meadow deer":"Wild boar",a.type,wild,a.p);
   control.animals[i]=f;control.animalStarts[i]=f.transform;
  }
  control.guards=new MeshFilter[5];control.guardStarts=new Transform[5];
  for(int i=0;i<5;i++){
   var f=Character("Valley warden",3,camp,game.actors[7+i].p);
   control.guards[i]=f;control.guardStarts[i]=f.transform;
  }
  EditorSceneManager.SaveScene(scene,file);EditorBuildSettings.scenes=new[]{new EditorBuildSettingsScene(file,true)};
  AssetDatabase.SaveAssets();
  Debug.Log("EDITION READY "+models.Count+" prefabs, "+game.props.Count+" props");
 }
}
