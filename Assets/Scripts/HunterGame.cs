using UnityEngine;
using Canopy;
using System.Collections.Generic;
using V=System.Numerics.Vector3;

public class HunterGame : MonoBehaviour {
 class Display:Interface {
  public Font font;
  Texture2D ramp;
  Texture2D[] art=new Texture2D[10];
  public override void Artwork(int id,float x,float y){
   if(!art[id-1])art[id-1]=Resources.Load<Texture2D>(id>=5?"Medal"+(id-5):id==1?"Sunflare":id==2?"Frostwing":id==3?"Orchid":"Aurora");
   if(art[id-1])GUI.DrawTexture(new Rect(x,y,id>=5?62:199,id>=5?62:80),art[id-1],ScaleMode.ScaleToFit);
  }
  public override void Fade(){
   if(!ramp){
    ramp=new Texture2D(256,1,TextureFormat.RGBA32,false);ramp.wrapMode=TextureWrapMode.Clamp;
    for(int i=0;i<256;i++)ramp.SetPixel(i,0,new Color(.0353f,.141f,.1255f,.94f*(1-i/255f)));
    ramp.Apply();
   }
   GUI.DrawTexture(new Rect(552,-800,411,2320),ramp);
  }
  public static Color32 ColorOf(int c)=>new Color32((byte)(c>>16),(byte)(c>>8),(byte)c,255);
  public override void Box(float x,float y,float w,float h,int c,float alpha=1){
   Color col=ColorOf(c);col.a=alpha;GUI.color=col;GUI.DrawTexture(new Rect(x,y,w,h),Texture2D.whiteTexture);GUI.color=Color.white;
  }
  // Reuse one style per font size instead of making a new one for every label.
  readonly Dictionary<int,GUIStyle> styles=new Dictionary<int,GUIStyle>();
  public override void Text(string s,float x,float y,int size,int c){
   int px=Mathf.Max(19,size);
   if(!styles.TryGetValue(px,out var style)){
    style=new GUIStyle(){font=font,fontSize=px,alignment=TextAnchor.MiddleLeft};
    styles[px]=style;
   }
   style.normal.textColor=ColorOf(c);GUI.Label(new Rect(x,y,550,size*1.22f),s,style);
  }
 }
 Display ui=new Display();
 [Header("Valley and balance")]
 public HuntSettings balance;
 public Light sunrise;
 public Material surface;
 public Transform entry;
 public Transform[] animalStarts,guardStarts;
 public MeshFilter[] hunters,animals,guards;
 Mesh[] live;
 static V Map(Transform t)=>Hunt.P(t.position.x,t.position.z);
 HabitatPlan[] plans;
 void ReadHabitat(Hunt g){
  var plan=plans[g.map];if(!plan)return;
  g.yaw=plan.startYawDegrees*Mathf.Deg2Rad;g.wind=plan.windDegrees*Mathf.Deg2Rad;
  g.detectionScale=plan.detectionScale;
  if(plan.useSceneMarkers)return;
  g.routeStart=Hunt.P(plan.entry.x,plan.entry.y);
  if(plan.animals.Length>=7)g.routeAnimals=System.Array.ConvertAll(plan.animals,p=>Hunt.P(p.x,p.y));
  if(plan.caretakers.Length>=5)g.routeGuards=System.Array.ConvertAll(plan.caretakers,p=>Hunt.P(p.x,p.y));
 }
 void BindScene(){
  plans=new HabitatPlan[3];
  for(int i=0;i<3;i++)plans[i]=Resources.Load<HabitatPlan>("Levels/"+i+" "+new[]{"The Edge","Mist River","Ember Camp"}[i]);
  ui.g.loadPlan=ReadHabitat;
  var g=ui.g;
  g.props.Clear();
  foreach(var o in FindObjectsByType<ValleyObstacle>(FindObjectsSortMode.None))
   g.props.Add(new Prop(o.kind,Map(o.transform),o.radius*Mathf.Max(o.transform.lossyScale.x,o.transform.lossyScale.z),o.height*o.transform.lossyScale.y));
  g.entry=Map(entry);
  for(int i=0;i<7;i++)g.animals[i]=Map(animalStarts[i]);
  for(int i=0;i<5;i++)g.guards[i]=Map(guardStarts[i]);
  g.range=balance.attackRange;g.damage=balance.damage;g.deerCoins=balance.deer;g.boarCoins=balance.boar;
  g.skin=Mathf.Clamp(PlayerPrefs.GetInt("Roster"),0,12);g.coins=PlayerPrefs.GetInt("Wallet");g.best=PlayerPrefs.GetInt("Record");
  g.bank=PlayerPrefs.GetInt("Points",PlayerPrefs.GetInt("Top0")+PlayerPrefs.GetInt("Top1")+PlayerPrefs.GetInt("Top2"));
  g.owned=PlayerPrefs.GetInt("Gear");g.spares=PlayerPrefs.GetInt("Spares");
  g.tracker=PlayerPrefs.GetInt("Tracker")==1;g.totalTrophies=PlayerPrefs.GetInt("Trophies");
  g.map=Mathf.Clamp(PlayerPrefs.GetInt("Habitat"),0,2);
  g.sensitivity=PlayerPrefs.GetInt("Sensitivity",5);g.volume=PlayerPrefs.GetInt("Master",7);
  g.calm=PlayerPrefs.GetInt("Calm")==1;g.guide=PlayerPrefs.GetInt("Guide",1)==1;
  ui.muted=PlayerPrefs.GetInt("Muted")==1;
  for(int i=0;i<3;i++)g.records[i]=PlayerPrefs.GetInt("Top"+i);
  g.regions=1|PlayerPrefs.GetInt("Regions")|(1<<g.map);
  g.people=1|PlayerPrefs.GetInt("People")|(1<<g.skin);
  for(int i=0;i<3;i++)if(g.records[i]>0)g.regions|=1<<i;
  g.gun=PlayerPrefs.GetInt("Loadout");
  bool starter=!PlayerPrefs.HasKey("CampGrant");
  if(starter)g.coins+=350;
  g.kills=PlayerPrefs.GetInt("WildKills",g.totalTrophies);g.wins=PlayerPrefs.GetInt("ValleyWins");
  g.badges=PlayerPrefs.GetInt("Marks");g.partner=PlayerPrefs.GetInt("Partner",-1);g.chapters=PlayerPrefs.GetInt("Chapters");
  int oldStep=Mathf.Clamp(PlayerPrefs.GetInt("TrailStep"),0,10);
  g.chapter=Mathf.Clamp(PlayerPrefs.GetInt("MarketStep",new[]{0,1,2,3,4,8,9,11,12,14,15}[oldStep]),0,15);
  g.boots=PlayerPrefs.GetInt("TrailBoots")==1;g.meat=PlayerPrefs.GetInt("Cargo");
  if(g.chapter>=4)g.people|=1<<12;
  g.finished=PlayerPrefs.GetInt("ValleyRestored")==1;g.endlessBest=PlayerPrefs.GetInt("LongestRun");
  g.aid=Mathf.Clamp(PlayerPrefs.GetInt("ValleyAid"),0,3);
  g.leg=Mathf.Clamp(PlayerPrefs.GetInt("TripStep"),0,Hunt.Legs);g.tripDone=PlayerPrefs.GetInt("TripDone")==1;
  ui.hints=PlayerPrefs.GetInt("ControlHints",1)!=0;
  ui.quality=Mathf.Clamp(PlayerPrefs.GetInt("ValleyGraphics",SystemInfo.graphicsMemorySize>=8000?2:1),0,2);
  ui.SetQuality=ApplyDisplay;
  g.save=()=>{
   saveDirty=true;
   PlayerPrefs.SetInt("ValleyAid",g.aid);PlayerPrefs.SetInt("TripStep",g.leg);PlayerPrefs.SetInt("TripDone",g.tripDone?1:0);PlayerPrefs.SetInt("ControlHints",ui.hints?1:0);PlayerPrefs.SetInt("ValleyGraphics",ui.quality);
   PlayerPrefs.SetInt("MarketStep",g.chapter);PlayerPrefs.SetInt("Cargo",g.meat);PlayerPrefs.SetInt("TrailBoots",g.boots?1:0);PlayerPrefs.SetInt("LongestRun",g.endlessBest);PlayerPrefs.SetInt("ValleyRestored",g.finished?1:0);
   PlayerPrefs.SetInt("WildKills",g.kills);PlayerPrefs.SetInt("ValleyWins",g.wins);
   PlayerPrefs.SetInt("Marks",g.badges);PlayerPrefs.SetInt("Partner",g.partner);PlayerPrefs.SetInt("Chapters",g.chapters);
   PlayerPrefs.SetInt("CampGrant",1);PlayerPrefs.SetInt("Regions",g.regions);
   PlayerPrefs.SetInt("People",g.people);PlayerPrefs.SetInt("Loadout",g.gun);
   for(int i=0;i<3;i++)PlayerPrefs.SetInt("Top"+i,g.records[i]);
   PlayerPrefs.SetInt("Points",g.bank);PlayerPrefs.SetInt("Gear",g.owned);PlayerPrefs.SetInt("Spares",g.spares);PlayerPrefs.SetInt("Tracker",g.tracker?1:0);PlayerPrefs.SetInt("Muted",ui.muted?1:0);PlayerPrefs.SetInt("Master",g.volume);
   PlayerPrefs.SetInt("Sensitivity",g.sensitivity);PlayerPrefs.SetInt("Guide",g.guide?1:0);
   PlayerPrefs.SetInt("Calm",g.calm?1:0);PlayerPrefs.SetInt("Habitat",g.map);PlayerPrefs.SetInt("Trophies",g.totalTrophies);
   PlayerPrefs.SetInt("Roster",g.skin);PlayerPrefs.SetInt("Wallet",g.coins);PlayerPrefs.SetInt("Record",g.best);};
  g.Start(0);g.page=Page.Menu;if(starter){g.save();FlushSave();}
  partnerMesh=Instantiate(hunters[0],hunters[0].transform.parent);partnerMesh.name="Trail companion";
  live=new Mesh[16];
  for(int j=0;j<16;j++){live[j]=new Mesh();live[j].MarkDynamic();}
 }
 // PlayerPrefs.Save() hits the registry and can hitch a frame, so values are set right away
 // but only written to disk in menus/pause, or every 8s while playing.
 bool saveDirty;float saveTimer;
 void FlushSave(){if(!saveDirty)return;saveDirty=false;saveTimer=0;PlayerPrefs.Save();}
 void OnApplicationQuit(){FlushSave();}
 void OnApplicationPause(bool paused){if(paused)FlushSave();}
 MaterialPropertyBlock characterLight;
 readonly Dictionary<MeshFilter,MeshRenderer> renderers=new Dictionary<MeshFilter,MeshRenderer>();
 void Pose(MeshFilter filter,int index,Actor a,bool preview=false){
  bool on=a!=null&&!(a.hp<=0&&a.dead>3&&a.type!=0);
  if(filter.gameObject.activeSelf!=on)filter.gameObject.SetActive(on);
  if(!on)return;
  if(index<3){
   if(!renderers.TryGetValue(filter,out var mr))renderers[filter]=mr=filter.GetComponent<MeshRenderer>();
   characterLight.SetFloat("_Portrait",preview?1f:0f);
   mr.SetPropertyBlock(characterLight);
  }
  var p=a.p;float yaw=a.yaw;
  float shownYaw=a.type==0||!a.yawInit?yaw:a.ryaw; // smoothed heading for animals and guards
  filter.transform.position=preview?new Vector3(-17.65f,0,-7.62f):Vec(p);
  filter.transform.rotation=Quaternion.Euler(0,preview?240+ui.spin:shownYaw*Mathf.Rad2Deg,0);
  a.p=V.Zero;a.yaw=0;cast.Clear();cast.Draw(ui.g,a);a.p=p;a.yaw=yaw;
  if(filter.sharedMesh!=live[index])filter.sharedMesh=live[index];
  Upload(live[index],cast);
 }
 MeshFilter partnerMesh;
 Actor menuDeer; // created once, the old code allocated a new one every frame on the title screen
 void AnimateWorld(){
  var g=ui.g;bool roster=g.page==Page.Heroes;
  int selected=g.skin;int oldAvatar=g.hero.avatar;
  if(roster&&ui.GuardView)g.hero.avatar=ui.PreviewSkin;
  if(roster&&ui.PreviewSkin>=0)g.skin=ui.PreviewSkin;
  try{for(int i=0;i<3;i++)Pose(hunters[i],i,g.page!=Page.Finale&&!g.Talking&&!g.Driving&&!g.Feasting&&(roster||!ui.Main)&&(g.skin>=3?0:g.skin)==i?g.hero:null,roster);}finally{g.skin=selected;g.hero.avatar=oldAvatar;}
  Pose(partnerMesh,15,!ui.Main&&!g.Talking&&!g.Cabin&&!g.trip&&g.partner>=3&&g.partner!=g.skin?g.escort:null);
  for(int i=0;i<7;i++){
   if(ui.Main&&i==0&&!roster){menuDeer??=new Actor(1,Hunt.P(-16,-6)){yaw=2.7f};Pose(animals[0],3,menuDeer);}
   else Pose(animals[i],3+i,!ui.Main&&i<g.Goal?g.actors[i]:null);
  }
  for(int i=0;i<5;i++)Pose(guards[i],10+i,!ui.Main&&i<g.Guards?g.actors[i+g.Goal]:null);
  cast.Paint(g,true);Upload(dynamicMesh,cast);
 }
 Camera cam;
 Cast cast;
 Mesh dynamicMesh;
 Material mat;
 AudioSource loop,effects,weather;
 AudioSource[] surround=new AudioSource[8];int channel;
 int region=-1;
 public Hunt Game=>ui.g;
 void EnvironmentPass(Hunt g){
  // Campfire light for the night at camp, with a gentle flicker.
  bool fire=!ui.Main&&g.trip&&g.leg>=4&&g.leg<=9;
  Shader.SetGlobalVector("_Fire",fire?new Vector4(Hunt.CampFire.X,.6f,Hunt.CampFire.Z,(g.leg>=7?1f:.45f)*(.9f+.1f*Mathf.Sin(Time.time*11)+.06f*Mathf.Sin(Time.time*23))):Vector4.zero);
  int index=ui.Main?0:g.Sky;
  if(index==region)return;region=index;
  Shader.SetGlobalFloat("_Habitat",region);
  if(region>=3){
   // 3 campus dusk, 4 night in the forest, 5 sunrise
   sunrise.transform.rotation=Quaternion.Euler(region==4?38:region==3?20:15,region==4?140:region==3?250:95,0);
   sunrise.shadowStrength=region==4?.45f:region==3?.6f:.8f;
   cam.backgroundColor=region==5?new Color(1,.72f,.58f):region==4?new Color(.04f,.05f,.1f):new Color(.1f,.12f,.22f);
   weather.clip=clips["wind"];weather.volume=region==4?.3f:.22f;weather.Play();
   return;
  }
  sunrise.transform.rotation=Quaternion.Euler(plans[region]?plans[region].sunAltitude:49,region==1?168:213,0);
  sunrise.shadowStrength=region==1?.5f:.91f;
  cam.backgroundColor=region==2?new Color(1,.68f,.46f):region==1?new Color(.62f,.76f,.81f):new Color(1,.92f,.72f);
  weather.clip=plans[region]&&plans[region].weather?plans[region].weather:clips[region==1?"rain":"wind"];weather.volume=region==1?.63f:.48f;weather.Play();
 }
 Actor aimTarget;
 void Reticle(Hunt g,float scale){
  if(!ui.Playing||g.showMap||g.Cabin||g.TaskOnly)return;
  var target=aimTarget; // worked out once per frame in Update
  var mark=target==null?g.hero.p+Hunt.Forward(g.yaw)*14+V.UnitY*1.06f:target.p+V.UnitY*(target.species==1?.34f:target.type==2?.76f:1.17f);
  var screen=cam.WorldToViewportPoint(Vec(mark));screen.x*=Screen.width;screen.y*=Screen.height;
  float x=(screen.x-Screen.width/2f)/scale+640,y=(Screen.height/2f-screen.y)/scale+360;
  y=Mathf.Clamp(y,176,544);float len=10-g.steady*5;
  int tint=target!=null?0xffd16a:0xffffff;
  ui.Box(x-2,y-2,4,4,tint);
  for(int i=-1;i<=1;i+=2){
   ui.Box(x+(i<0?-len-9:len),y-1,9,2,tint);
   ui.Box(x-1,y+(i<0?-len-9:len),2,9,tint);
  }
  if(target!=null&&g.rewardTime<=0){
   ui.Box(x-63,y+23,126,30,0x092420,.86f);
   ui.Text(target.Label+"   "+Mathf.RoundToInt((target.p-g.hero.p).Length())+" m",x-49,y+26,19,tint);
  }
 }
 Dictionary<string,AudioClip> clips=new Dictionary<string,AudioClip>();
 static Vector3 Vec(V v)=>new Vector3(v.X,v.Y,v.Z);
 Mesh Layer(string label){
  var layer=new GameObject(label);var mesh=new Mesh(){indexFormat=UnityEngine.Rendering.IndexFormat.UInt32};
  layer.AddComponent<MeshFilter>().sharedMesh=mesh;layer.AddComponent<MeshRenderer>().sharedMaterial=mat;
  return mesh;
 }
 List<Vector3> pos=new List<Vector3>();List<Color32> colors=new List<Color32>();
 int[] identity=new int[0]; // 0,1,2,... reused for every mesh upload
 void Upload(Mesh mesh,Shape s){
  int n=s.pts.Count;
  pos.Clear();colors.Clear();
  if(pos.Capacity<n){pos.Capacity=n;colors.Capacity=n;}
  if(identity.Length<n){int old=identity.Length;System.Array.Resize(ref identity,Mathf.Max(n,old*2));for(int i=old;i<identity.Length;i++)identity[i]=i;}
  for(int i=0;i<n;i++){
   int c=s.colors[i];var col=Display.ColorOf(c);
   if((c&Shape.Glow)!=0)col.a=0; // alpha 0 tells the shader to draw it unlit (lamps, windows, fire)
   pos.Add(Vec(s.pts[i]));colors.Add(col);
  }
  mesh.Clear();mesh.SetVertices(pos);mesh.SetColors(colors);mesh.SetIndices(identity,0,n,MeshTopology.Triangles,0);
 }
 // Diagnostic: TheHunter.exe -nightShot <stage> <png> opens one stage of One Night Out, saves a
 // screenshot and quits, without touching your saved progress.
 int shotStage=-1;string shotFile;float shotClock;
 void NightShot(Hunt g){
  if(shotClock==0){
   g.save=()=>{};
   if(shotStage>=20){g.leg=shotStage==20?7:9;g.ContinueTrip();g.meat=3;g.hero.p=g.mission;g.Interact();}
   else if(shotStage>=Hunt.Legs){g.leg=Hunt.Legs-1;g.ContinueTrip();g.hero.p=g.mission;g.Interact();}
   else{
    g.leg=shotStage;g.ContinueTrip();
    if(g.TaskOnly&&!g.Driving){
     var to=g.mission-g.hero.p;to.Y=0;
     if(to.Length()>.1f){to=System.Numerics.Vector3.Normalize(to);g.hero.p=g.mission-to*3.4f;g.yaw=g.hero.yaw=Hunt.Bearing(to);}
    }
   }
  }
  shotClock+=Time.unscaledDeltaTime;
  if(shotClock>(shotStage==3||shotStage==10?5f:3f)&&shotFile!=null){ScreenCapture.CaptureScreenshot(shotFile);shotFile=null;Invoke(nameof(QuitShot),1.5f);}
 }
 void QuitShot(){Application.Quit();}
 void Awake(){
  var args=System.Environment.GetCommandLineArgs();
  int at=System.Array.IndexOf(args,"-nightShot");
  if(at>=0&&at+2<args.Length&&int.TryParse(args[at+1],out shotStage))shotFile=args[at+2];else shotStage=-1;
  characterLight=new MaterialPropertyBlock();
  // vsync to the monitor instead of a hard 75 fps cap
  Application.targetFrameRate=-1;
  QualitySettings.vSyncCount=1;QualitySettings.antiAliasing=4;
  QualitySettings.shadows=ShadowQuality.All;QualitySettings.shadowDistance=48;
  QualitySettings.shadowResolution=ShadowResolution.High;QualitySettings.shadowCascades=2;
  var sun=sunrise;
  sun.type=LightType.Directional;sun.transform.rotation=Quaternion.Euler(49,213,0);
  sun.shadows=LightShadows.Soft;sun.shadowStrength=.91f;sun.shadowBias=.035f;sun.shadowNormalBias=.17f;
  RenderSettings.sun=sun;

  cam=GetComponent<Camera>();cam.clearFlags=CameraClearFlags.Skybox;
  RenderSettings.skybox=new Material(Resources.Load<Shader>("ValleySky"));cam.backgroundColor=new Color(1f,.92f,.72f);cam.nearClipPlane=.06f;cam.farClipPlane=165;cam.fieldOfView=57;
  loop=gameObject.AddComponent<AudioSource>();effects=gameObject.AddComponent<AudioSource>();loop.loop=true;loop.volume=.56f;
  foreach(var c in Resources.LoadAll<AudioClip>(""))clips[c.name]=c;
  weather=gameObject.AddComponent<AudioSource>();weather.loop=true;
  for(int i=0;i<surround.Length;i++){
   var s=new GameObject("Habitat audio "+i).AddComponent<AudioSource>();surround[i]=s;
   s.spatialBlend=1;s.rolloffMode=AudioRolloffMode.Linear;s.minDistance=4;s.maxDistance=39;s.dopplerLevel=0;
  }
  ui.g.spatial=(n,p)=>{var s=surround[channel++%surround.Length];s.transform.position=Vec(p)+Vector3.up;s.PlayOneShot(clips[n],.67f);};
  var voice=gameObject.AddComponent<AudioSource>();
  voice.clip=clips["SheruVictory"];voice.volume=.92f;voice.spatialBlend=0;
  ui.g.sound=n=>{
   if(n=="sheru"){voice.Stop();voice.PlayDelayed(.32f);}
   else effects.PlayOneShot(clips[n],n=="win"?.42f:.75f);
  };
  ui.font=Resources.Load<Font>("BebasNeue-Regular");
  Shader.SetGlobalTexture("_LeafFloor",Resources.Load<Texture2D>("forest_ground_04"));
  Shader.SetGlobalTexture("_Footpath",Resources.Load<Texture2D>("grass_path_2"));
  Shader.SetGlobalTexture("_BarkTex",Resources.Load<Texture2D>("bark_brown_01"));
  mat=surface;BindScene();
  dynamicMesh=Layer("Motes and campfire");dynamicMesh.MarkDynamic();
  cast=new Cast(Resources.Load<TextAsset>("Stag").bytes);
  BuildCampus();
 }
 Material signs;
 // COMSATS Wah for the second story: one static mesh plus a few 3D signs.
 void BuildCampus(){
  var campus=new Campus(ui.g);
  Upload(Layer("COMSATS Wah campus"),campus);
  signs=new Material(Resources.Load<Shader>("SignText")){mainTexture=ui.font.material.mainTexture};
  float x=Hunt.CX;
  var white=new Color(.97f,.96f,.93f);var ink=new Color(.17f,.2f,.25f);
  Sign("COMSATS UNIVERSITY\nWah Campus",x+23.85f,7.55f,6,90,.62f,white);
  Sign("COMSATS UNIVERSITY\nWah Campus",x+31,7.75f,-6.12f,0,.5f,white);
  Sign("ACADEMIC BLOCK",x,4.25f,22.2f,0,.42f,new Color(1,.93f,.8f));
  Sign("COMSATS UNIVERSITY ISLAMABAD",x,5.15f,-40.74f,0,.42f,white);
  Sign("WAH CAMPUS",x,5.15f,-39.26f,180,.45f,white);
  Sign("LAST CLASS OF THE SEMESTER",x,2.25f,424.3f,0,.2f,ink);
  Sign("Exams are over. See you next term!",x,1.8f,424.3f,0,.14f,ink);
  Sign("5:40 PM",x+4.45f,2.75f,424.4f,0,.17f,new Color(1,.55f,.4f));
  Sign("EXIT",x+6.405f,2.46f,422.8f,90,.16f,white);
  Sign("NOTICES",x-3.6f,2.27f,415.6f,180,.12f,ink);
  Sign("FACULTY ROOM",x+24,2.88f,424.4f,0,.24f,white);
  Sign("Department of Computer Science",x+24,2.64f,424.4f,0,.11f,white);
 }
 void Sign(string text,float x,float y,float z,float rotation,float height,Color color){
  var go=new GameObject("Sign  "+text.Replace("\n"," "));
  go.transform.SetPositionAndRotation(new Vector3(x,y,z),Quaternion.Euler(0,rotation,0));
  var t=go.AddComponent<TextMesh>();
  t.font=ui.font;t.text=text;t.fontSize=64;t.characterSize=height*10f/64f;
  t.anchor=TextAnchor.MiddleCenter;t.alignment=TextAlignment.Center;t.color=color;t.lineSpacing=.9f;
  go.GetComponent<MeshRenderer>().sharedMaterial=signs;

 }
 void OnApplicationFocus(bool focus){if(!focus&&shotStage<0){if(ui.Playing)ui.Escape();FlushSave();}}
 RenderTexture high;
 Camera output;
 void OnDestroy(){
  if(high){cam.targetTexture=null;high.Release();Destroy(high);}
  if(output)Destroy(output.gameObject);
 }
 void ApplyDisplay(int q){
  int width=new[]{1280,1920,3840}[q];
  QualitySettings.shadowDistance=q==0?28:q==1?48:68;
  QualitySettings.shadowResolution=q==2?ShadowResolution.VeryHigh:q==1?ShadowResolution.High:ShadowResolution.Medium;
  QualitySettings.shadowCascades=q==2?4:2;
  QualitySettings.anisotropicFiltering=AnisotropicFiltering.ForceEnable;
  QualitySettings.antiAliasing=q==1?4:2;
  QualitySettings.globalTextureMipmapLimit=q==0?2:q==1?1:0;
  if(!Application.isEditor&&shotStage<0){
   Screen.SetResolution(width,width*9/16,FullScreenMode.FullScreenWindow);
   if(high){cam.targetTexture=null;high.Release();Destroy(high);high=null;}
   if(output)output.enabled=false;
   if(q==2){
    high=new RenderTexture(3840,2160,24,RenderTextureFormat.ARGB32){name="Valley UHD",filterMode=FilterMode.Bilinear,antiAliasing=1};
    if(high.Create()){
     if(!output){
      var presentation=new GameObject("UHD presentation");
      output=presentation.AddComponent<Camera>();output.cullingMask=0;
      output.depth=cam.depth+1;output.clearFlags=CameraClearFlags.Nothing;
      presentation.AddComponent<ValleyOutput>();
     }
     output.GetComponent<ValleyOutput>().scene=high;cam.targetTexture=high;output.enabled=true;
    }else{Destroy(high);high=null;}
   }
  }
  Invoke(nameof(ReportDisplay),1.4f);
 }
 void ReportDisplay(){if(!Application.isEditor && System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-valleyPreview")>=0)ScreenCapture.CaptureScreenshot(System.IO.Path.Combine(System.IO.Path.GetTempPath(),"ValleyDisplayCheck.png"));Debug.Log("Valley display "+Screen.width+" x "+Screen.height+" / "+ui.quality+" scene "+cam.pixelWidth+" x "+cam.pixelHeight);}
 void Start(){ApplyDisplay(ui.quality);}
 void Update(){
  var g=ui.g;
  if(shotStage>=0)NightShot(g);
  if(ui.Confirming){
   Cursor.lockState=CursorLockMode.None;Cursor.visible=true;
   if(Input.GetKeyDown(KeyCode.Escape)||Input.GetKeyDown(KeyCode.N))ui.Escape();
   return;
  }
  if(Input.GetKeyDown(KeyCode.Escape))ui.Escape();
  if(Input.GetKeyDown(KeyCode.C)&&(g.page==Page.Menu||g.page==Page.Pause)){
   if(g.page==Page.Pause)g.Cycle();else g.page=Page.Heroes;
  }
  if(g.page==Page.Menu&&(Input.GetKeyDown(KeyCode.I)||Input.GetKeyDown(KeyCode.B)))ui.ShopOpen();
  if(Input.GetKeyDown(KeyCode.Return)){
   if(g.page==Page.Menu||g.page==Page.Heroes){ui.ClearOffer();g.page=Page.Modes;}
   else if(g.page==Page.Lost||g.page==Page.Won)g.Retry();
  }
  if(Input.GetKeyDown(KeyCode.M)){ui.muted=!ui.muted;g.save();}
  EnvironmentPass(g);
  if(saveDirty&&(!ui.Playing||(saveTimer+=Time.unscaledDeltaTime)>8))FlushSave();
  if(ui.Playing){
   if(Input.GetKeyDown(KeyCode.B))ui.ShopOpen();
   if(!g.Cabin&&!(g.trip&&(g.OnCampus||g.Driving))&&Input.GetKeyDown(KeyCode.Tab))g.showMap=!g.showMap;
   if(!g.showMap){
    if(Input.GetKeyDown(KeyCode.Alpha1))g.Equip(0);
    if(Input.GetKeyDown(KeyCode.Alpha3))g.Equip(1);
    if(Input.GetKeyDown(KeyCode.Alpha5))g.Equip(4);
    if(Input.GetKeyDown(KeyCode.Alpha6))g.Equip(8);
    if(Input.GetKeyDown(KeyCode.Alpha4))g.Equip(2);
    if(Input.GetKeyDown(KeyCode.Alpha2))g.Equip(-1);
    if(g.Choice&&Input.GetKeyDown(KeyCode.G))g.Share();else if(Input.GetKeyDown(KeyCode.E))ui.Use();
    if(Input.GetKeyDown(KeyCode.T))g.Call();
   }
  }
  g.aiming=!g.Cabin&&!g.TaskOnly&&ui.Playing&&!g.showMap&&g.bow&&Input.GetMouseButton(1);
  g.crouch=ui.Playing&&(Input.GetKey(KeyCode.LeftControl)||Input.GetKey(KeyCode.RightControl));
  float scale=(.4f+.12f*g.sensitivity)*(g.aiming?.48f:1);
  AudioListener.volume=ui.muted?0:g.volume*.1f;
  var music=clips[ui.Main?"menu":"forest"];if(loop.clip!=music){loop.clip=music;loop.Play();}
  bool locked=Cursor.lockState==CursorLockMode.Locked;
  bool pointer=g.Talking||Input.GetKey(KeyCode.LeftAlt)||Input.GetKey(KeyCode.RightAlt);
  if(Input.GetKeyDown(KeyCode.P))ui.Escape();
  if(g.page==Page.Heroes){
   if(Input.GetMouseButton(0)&&Input.mousePosition.x>Screen.width*.43f)ui.spin-=Input.GetAxisRaw("Mouse X")*5;
   ui.spin+=Axis(KeyCode.D,KeyCode.RightArrow,KeyCode.A,KeyCode.LeftArrow)*120*Time.deltaTime;
   ui.zoom=Mathf.Clamp01(ui.zoom+Input.mouseScrollDelta.y*.14f);
   if(Input.GetKeyDown(KeyCode.F)){ui.spin=0;ui.zoom=0;}
  }else{ui.spin=ui.zoom=0;}
  bool inspect=ui.Playing&&!pointer&&!g.showMap&&Input.GetKey(KeyCode.V);
  if(inspect)ui.orbit+=Input.GetAxisRaw("Mouse X")*.055f;
  else ui.orbit=0;
  if(!g.Talking&&!g.Cabin&&!inspect&&!pointer&&locked&&ui.Playing&&!g.showMap){
   g.yaw+=Input.GetAxisRaw("Mouse X")*.036f*scale;
   g.pitch=Mathf.Clamp(g.pitch-Input.GetAxisRaw("Mouse Y")*.027f*scale,.03f,.87f);
  }
  Cursor.lockState=ui.Playing&&!pointer?CursorLockMode.Locked:CursorLockMode.None;Cursor.visible=!ui.Playing||pointer;
  float x=Axis(KeyCode.D,KeyCode.RightArrow,KeyCode.A,KeyCode.LeftArrow);
  float z=Axis(KeyCode.W,KeyCode.UpArrow,KeyCode.S,KeyCode.DownArrow);
  if(ui.Playing&&!g.Cabin&&!g.showMap)g.yaw+=((Input.GetKey(KeyCode.R)?1:0)-(Input.GetKey(KeyCode.Q)?1:0))*Time.deltaTime*2.35f;
  g.Tick(Time.deltaTime,x,z,Input.GetKey(KeyCode.LeftShift)||Input.GetKey(KeyCode.RightShift),Input.GetKeyDown(KeyCode.Space),(!inspect&&!pointer&&locked&&Input.GetMouseButtonDown(0))||Input.GetKeyDown(KeyCode.F));
  aimTarget=ui.Playing&&!g.showMap&&!g.Cabin&&!g.TaskOnly?g.Target():null;
  ui.Camera(Time.time);
  if(!ui.Main&&!g.Cabin&&!g.Talking&&!g.Driving&&!g.Feasting&&g.page!=Page.Finale){
   var side=Hunt.Forward(g.yaw+ui.orbit+Mathf.PI*.5f)*(g.aiming?.99f:g.Indoor?.55f:.88f);
   var slide=(ui.eye-ui.look).Length()<2.5f?.15f:1;
   ui.eye+=side*slide;ui.look+=side*slide;
  }
  if(g.Indoor)ui.eye=g.Room(ui.eye);
  if(signs&&signs.mainTexture!=ui.font.material.mainTexture)signs.mainTexture=ui.font.material.mainTexture;
  cam.fieldOfView=g.Talking?42f:g.Cabin?51f:Mathf.Lerp(cam.fieldOfView,ui.Main?(g.page==Page.Heroes?48f-ui.zoom*28:42f):g.aiming?36f:g.hero.speed>5?61f:54f,1-Mathf.Exp(-7*Time.deltaTime));
  var bob=ui.Playing&&g.lift==0?Mathf.Sin(g.hero.cycle*2)*.018f:0;
  transform.position=Vec(ui.eye)+Vector3.up*(g.calm?0:bob+g.hit*.22f*Mathf.Sin(Time.time*66));
  transform.LookAt(Vec(ui.look));
  AnimateWorld();
  if(ui.quit){
   Application.Quit();
   #if UNITY_EDITOR
   UnityEditor.EditorApplication.isPlaying=false;
   #endif
  }
 }
 float Axis(KeyCode positive,KeyCode altPositive,KeyCode negative,KeyCode altNegative){
  return Hunt.Axis(Held(positive),Held(altPositive),Held(negative),Held(altNegative));
 }
 bool Held(KeyCode key)=>Input.GetKey(key);
 void OnGUI(){
  // OnGUI fires for Layout, mouse-move and key events too. Drawing only happens on Repaint
  // and buttons only care about a left click, so skip the rest.
  var e=Event.current;
  if(e.type!=EventType.Repaint&&!(e.type==EventType.MouseDown&&e.button==0))return;
  float s=Mathf.Min(Screen.width/1280f,Screen.height/720f);
  GUI.matrix=Matrix4x4.TRS(new Vector3((Screen.width-1280*s)/2,(Screen.height-720*s)/2,0),Quaternion.identity,Vector3.one*s);
  ui.mx=(Input.mousePosition.x-Screen.width/2f)/s+640;
  ui.my=(Screen.height/2f-Input.mousePosition.y)/s+360;ui.click=e.type==EventType.MouseDown&&e.button==0;
  Reticle(ui.g,s);ui.UI();
 }
}



