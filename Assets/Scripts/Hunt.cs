using System;
using System.Collections.Generic;
using V=System.Numerics.Vector3;
using static System.MathF;

namespace Canopy {
public enum Page { Menu, Heroes, Modes, Controls, Play, Pause, Fallen, Lost, Won, Settings, Credits, Maps, Journal, Shop, Confirm, Finale }
public class Track {
 public V p; public float age,yaw; public int type;
}
public class Actor {
 public bool claimed;public float fear,track,curious,pulse;public V refuge;
 public V p,home,dir;
 // Smoothed values so walking, stopping and aiming ease in and out instead of snapping.
 public V sdir;
 public float gait,aimBlend,crouchBlend,ryaw; // ryaw: smoothed yaw used only for drawing
 public bool yawInit;
 public int species,avatar=-1;
 public string Label=>type==3?"Warden":species>0?new[]{"","Rabbit","Goat","Cow","Buffalo","Wolf"}[species]:type==1?"Deer":"Boar";
 public int type,hp=1;
 public float yaw,cycle,timer,cool,wind,dead,speed;
 public bool alert;
 public Actor(int t,V v){p=home=v;type=t;hp=t==3?2:1;}
}
public class Prop {
 public int kind; public V p; public float radius,height;
 public Prop(int k,V v,float r,float h){kind=k;p=v;radius=r;height=h;}
}
public class Hunt {
 public static float Axis(bool plus,bool altPlus,bool minus,bool altMinus)=>
  (plus||altPlus?1:0)-(minus||altMinus?1:0);
 public static V P(float x,float z)=>new V(x,0,z);
 public static V Forward(float yaw)=>P(Sin(yaw),Cos(yaw));
 public static float Bearing(V v)=>Atan2(v.X,v.Z);
 public static float Limit(float v,float a,float b)=>Max(a,Min(b,v));
 public readonly List<Prop> props=new List<Prop>();
 public List<Actor> actors=new List<Actor>();
 public Actor hero;
 public Page page;
 public int mode,score,skin,coins,earned,bonus,heal,best;
 public Action<Hunt> loadPlan;
 public V[] routeAnimals,routeGuards;
 public V? routeStart;
 public float detectionScale;
 public int map,arrows,keepers,trophies,totalTrophies,clean,volume=7,sensitivity=5,points;
 public int[] records=new int[3];
 public static readonly string[] Names={"Trail Ranger","Sheru Bhai","Mira","Rino","Koba","Sherni","Sampwa","Ash","Nara","Bram","Tala","Pip","Kael"};
 public static readonly string[] Kind={"Ranger","Lion","Scout","Rhino","Gorilla","Lioness","Cobra","Wolf","Fox","Bear","Tiger","Hare","Guide"};
 public static readonly int[] Marks={50,100,200,300,500,1000};
 public int kills,wins,badges,partner=-1,chapters;
 public int Level=>1+wins;
 public Actor escort;
 public float protect;
 public int Gate(int i)=>Math.Max(1,i-1);
 public void SetPartner(int i){
  if(i<0){partner=-1;save();return;}
  if(i<3||i>=Names.Length||i==skin||!Has(false,i))return;
  partner=i;save();
 }
 public int BadgeReward(int i)=>Marks[i]*2;
 public void ClaimBadge(int i){
  if(i<0||i>=6||kills<Marks[i]||(badges&(1<<i))!=0)return;
  badges|=1<<i;coins+=BadgeReward(i);sound("reward");save();
 }
 public int regions=1,people=1;
 public bool Has(bool region,int i)=>((region?regions:people)&(1<<i))!=0;
 public int Price(bool region,int i)=>i*(region?300:250);
 public bool Unlock(bool region,int i){
  if(i<0||i>(region?2:Names.Length-1))return false;
  if(Has(region,i))return true;
  if(!region&&Level<Gate(i)){shopMessage="Win "+(Gate(i)-Level)+" more hunts to reach level "+Gate(i);return false;}
  int cost=Price(region,i);
  if(Available<cost){shopMessage="Need "+(cost-Available)+" more coins";return false;}
  coins-=cost;
  if(region)regions|=1<<i;else people|=1<<i;
  shopMessage="Unlocked permanently";save();return true;
 }
 public void Cycle(){for(int n=1;n<=Names.Length;n++){int i=(skin+n)%Names.Length;if(Has(false,i)){Select(i);return;}}}
 public int bank,owned,gun,spares;
 public bool fatigued;
 public string shopMessage="";
 public string Gear=>gun==1?"Sunflare":gun==2?"Frostwing":gun==4?"Orchid":gun==8?"Aurora":bow?"Bow":"Knife";
 public void Equip(int id){
  if(id>0&&(owned&id)==0){Tell("Locked    /    B opens the shop");return;}
  gun=Math.Max(0,id);bow=id>=0;
 }
 public void Buy(int id){
  int price=id==0?60:id==1?350:id==2?700:id==4?950:1350;
  if(id==0&&(page==Page.Shop?Math.Max(12,arrows):arrows)+spares>19){shopMessage="Pack full   /   Use arrows first";return;}
  if(id!=0&&(owned&id)!=0){Equip(id);shopMessage=Gear+" equipped";save();return;}
  if(Available<price){shopMessage="Need "+(price-Available)+" more coins";return;}
  coins-=price;
  if(id==0){spares+=5;shopMessage="Five reserve arrows added";}
  else{owned|=id;Equip(id);shopMessage=Gear+" unlocked and equipped";}
  save();
 }
 public bool tracker;
 public bool Purchase(){if(tracker||Available<300)return false;coins-=300;tracker=true;save();return true;}
 public bool bow=true,guide=true,calm,covered,aiming,crouch,showMap;
 public float grace; public float stamina=100,suspicion,wind,steady,noticeTime,shotTime,callDelay,noise,pressure;
 public string notice="",Quality="Unrated";
 public V shotFrom,shotTo;
 public List<Track> tracks=new List<Track>();
 public string MapName=>Cabin?"Home":map==1?"Mist River":map==2?"Ember Camp":"The Edge";
 public bool ready{get{
  if(hero.cool>0)return false;
  if(bow&&steady<.42f){var t=Target();if(t!=null&&(t.p-hero.p).Length()>10)return false;}
  return(!bow||gun>0||arrows+spares>0)&&stamina>=(gun==8?10:gun>0?16:bow?8:4);
 }}
 public bool canCollect=>Trophy()!=null;
 public Action<string,V> spatial=(name,p)=>{};
 public void Home(){Start(mode);page=Page.Menu;}
 public void ChangeMap(int index){map=index;Start(mode);save();}
 public void Tell(string msg,float duration=2){notice=msg;noticeTime=duration;}
 Actor Trophy(){
  foreach(var a in actors)if(a.hp<=0&&!a.claimed&&a.type!=3&&(a.p-hero.p).Length()<3.3f)return a;
  return null;
 }
 public void Collect(){
  if(page!=Page.Play)return;
  var a=Trophy();if(a!=null)Claim(a);else Tell("Move closer to a gold trophy");
 }
 void Claim(Actor a){
  if(a.claimed)return;
  a.claimed=true;trophies++;totalTrophies++;points+=50;bank+=50;coins+=25;earned+=25;
  best=Math.Max(best,earned);records[map]=Math.Max(records[map],points);arrows=Math.Min(12,arrows+1);
  sound("reward");Tell("Trophy    +25 coins    +50 points");save();
 }
 public void Call(){
  if(page!=Page.Play)return;
  if(callDelay>0){Tell("Call ready in "+(int)Math.Ceiling(callDelay)+" s");return;}
  callDelay=12;sound("call");int count=0;
  foreach(var a in actors){
   if(a.hp<=0||(a.p-hero.p).Length()>34)continue;
   if(a.type==3){a.curious=5;a.refuge=hero.p;continue;}
   if(a.fear<=.05f){a.curious=7;a.refuge=hero.p;count++;spatial(a.type==1?"call":"grunt",a.p);}
  }
  Tell(count>0?"A call answers nearby":"No answer yet");
 }
 bool Blocked(V from,V to){
  var line=to-from;float l=line.LengthSquared();if(l<.04f)return false;
  foreach(var o in props){
   if(o.height<1)continue;
   var m=o.p-from;float t=V.Dot(m,line)/l;
   if(t>.015f&&t<.985f&&(m-line*t).LengthSquared()<o.radius*o.radius)return true;
  }
  return false;
 }
 V Safe(V p){
  p=Bound(p);
  for(int i=0;i<60&&props.Exists(o=>(o.p-p).Length()<o.radius+.8f);i++)
   p=Bound(p+Forward(i*2.4f)*(1+i*.16f));
  return p;
 }
 public float rewardTime;
 public Action save=()=>{};
 public int[] damage={5,10,20};
 public float[] range={3,5,8};
 public int deerCoins=100,boarCoins=150;
 public bool story;
 public int chapter,endlessBest;
 public bool finished;
 public int aid;
 public bool Choice=>story&&Talking&&(chapter==10||chapter==13);
 // ---- Second story: One Night Out. Last class at COMSATS Wah, a shikar, a night in camp, home at sunrise. ----
 public const float CX=400; // the campus sits far east of the valley, past the camera's far plane
 public const int Legs=12;
 public bool trip,tripDone;
 public int leg;
 public float ride,rescue;
 public const float RideTime=11,RescueTime=30;
 public readonly List<float[]> blocks=new List<float[]>(); // campus solids: x0,z0,x1,z1,height (world)
 readonly List<Prop> tripProps=new List<Prop>();
 public bool Campaign=>story||trip;
 public bool Indoor=>trip&&leg<=1&&page!=Page.Finale;
 public bool OnCampus=>trip&&(leg<=2||leg>=11);
 public bool Driving=>trip&&(leg==3||leg==10)&&page==Page.Play;
 public bool TripHunt=>trip&&(leg==4||leg==8);
 public int Sky=>!trip?map:leg<=3?3:leg<=6?2:leg<=9?4:5;
 public static readonly string[] Crew={"Hamza","Bilal","Mahnoor","Dr Faisal Azam","Ma'am Musarrat"};
 public static V Uni(float x,float z)=>P(CX+x,z);
 public static readonly V CampFire=P(-5,8),Grill=P(-3.2f,6.2f),Tent=P(-10,12),River=P(-39.5f,13),Parked=P(-32,-28);
 public string Place=>!trip?MapName:leg==0?"Classroom":leg==1?"Faculty room":leg<=2||leg>=11?"COMSATS Wah":leg==3||leg==10?"On the road":"Shikar camp";
 static readonly string[] TripGoals={"Talk to Hamza by the window","Find Dr Faisal Azam in the faculty room","Meet Bilal at his car","Drive out to the jungle","Hunt three animals for the barbecue","Get the first-aid kit from the car","Reach Hamza at the river","Bring the meat to the barbecue","Drive off two wild boars","Sleep in your tent","Drive back to campus","Say goodbye at the main block","Back home"};
 public static string TripObjective(int l)=>TripGoals[Math.Min(l,Legs)];
 static readonly string[] TripBriefs={"5:40 PM. The last class of the semester just ended.","A trip needs a teacher. Dr Faisal is still in the faculty room.","Evening on campus. Bilal is waiting in the car park.","Out through the main gate and up into the hills.","Forest wardens walk these paths at dusk. Stay out of their sight.","Hamza slipped on the river rocks! Ma'am Musarrat needs her kit.","Hamza is hurt by the river, west of camp. Hurry!","The fire is ready. Dr Faisal is at the grill.","The smell of the barbecue drew wild boars to camp!","The fire burns low. Ma'am Musarrat keeps the first watch.","Sunrise. Bilal drives everyone back to Wah.","Back on campus. Everyone gathers by the steps.","The day is over."};
 static readonly string[] TripTalks={"Hamza: Exams are done, yaar! Let's go on a shikar tonight.","Dr Faisal: A shikar? Count me in. Ma'am Musarrat will bring the first-aid kit.","Bilal: Everyone in! The jungle is an hour from Wah.","Bilal: Hold on, the hill road is bumpy.","","Bilal: Here, the red bag. Run, I'll bring the torch!","Ma'am Musarrat: Only a sprain. Hold still, Hamza. You'll walk tomorrow.","Dr Faisal: Seekh kebabs under the stars. Best class we ever had!","","Hamza: Good night, yaar. Best shikar ever.","","Dr Faisal: Go home and rest. Next semester, we do this again.",""};
 static readonly string[] TripSpeakers={"Hamza","Dr Faisal","Bilal","Bilal","","Bilal","Ma'am Musarrat","Dr Faisal","","Hamza","","Dr Faisal",""};
 static readonly string[] TripDetails={"Hamza is in","Dr Faisal and Ma'am Musarrat join","Leave campus","","","First-aid kit","Hamza is safe","Deliver 3 meat packs","","Sleep until morning","","End the day",""};
 public string TripBrief=>TripBriefs[Math.Min(leg,Legs)];
 // Conversations play by themselves once you reach someone; E only skips ahead.
 public float chat,advance,feast,stepClock;
 public const float ChatTime=3.4f,FeastTime=14,AdvanceTime=1.8f;
 public bool Feasting=>trip&&feast>0&&page==Page.Play;
 public static V SeatAt(int i)=>CampFire+Forward(i*1.05f+.3f)*2.35f;
 static readonly string[] FeastLines={"Dr Faisal: First plates go to the hunters. Well done, all of you.","Hamza: One good foot, and still the best kebabs in Pakistan.","Mahnoor: Look up. You never see stars like this in Wah.","Bilal: Next time I'm bringing a guitar. Hamza can't sing anyway.","Ma'am Musarrat: Eat slowly, everyone. The chai is nearly ready.","Hamza: Wait... did something just move in the bushes?"};
 static readonly string[] SleepLines={"Hamza: Psst... are you awake?","You: Go to sleep, Hamza.","Hamza: Thanks for running to the river today, yaar. Seriously.","Mahnoor: Shooting star! Quick, everyone make a wish.","Ma'am Musarrat: Lights out, all of you. Long drive in the morning.","The fire burns down to embers. The jungle goes quiet."};
 static readonly string[] DriveOut={"Bilal: Seatbelts, everyone. Ma'am, you pick the music.","Ma'am Musarrat: Something old, please. Noor Jehan.","Hamza: Sir, does this trip count for extra marks?","Dr Faisal: Only if you bring back dinner, Hamza."};
 static readonly string[] DriveHome={"Bilal: Look at that sunrise over the hills.","Hamza: My ankle says we are never doing this again.","Mahnoor: You said that last night too. Then you ate six kebabs.","Dr Faisal: So... same time next semester?"};
 public bool Sleeping=>Feasting&&leg==9;
 public float SceneTime=>leg==9?SleepTime:FeastTime;
 public const float SleepTime=15;
 public string FeastLine{get{var lines=leg==9?SleepLines:FeastLines;float t=SceneTime;return lines[Math.Min(lines.Length-1,(int)((t-feast)/(t/lines.Length)))];}}
 public string DriveLine{get{var lines=leg==10?DriveHome:DriveOut;return lines[Math.Min(lines.Length-1,(int)(ride/(RideTime/lines.Length)))];}}
 public static readonly string[] TripMemories={"Hamza: My ankle still hurts, but I'd go again tomorrow.","Ma'am Musarrat: Everyone came home safe. That is what matters.","Bilal: My car smells of smoke and kebabs now.","We left campus as classmates. We came back as friends."};
 public void ContinueTrip(){
  if(leg>=Legs)leg=0;
  story=false;trip=true;map=0;
  if(leg==4)meat=0;
  Begin(0);
  ride=0;rescue=RescueTime;chat=advance=feast=stepClock=0;
  float face=0;V at=hero.p;
  switch(leg){
   case 0:at=Uni(0,417.2f);mission=Uni(-4.3f,422.4f);break;
   case 1:at=Uni(24,416.6f);mission=Uni(26.6f,422.2f);break;
   case 2:at=Uni(0,17.5f);face=PI;mission=Uni(-14,-28.6f);break;
   case 5:at=P(-6,2);face=-2.4f;mission=Parked+P(1.8f,1.4f);break;
   case 6:at=Parked+P(2.4f,2.6f);face=-.3f;mission=River+P(.9f,-.9f);break;
   case 7:at=River+P(2,-1);face=1.3f;mission=Grill+P(0,-1.1f);break;
   case 9:at=CampFire+P(1,-3.5f);face=-.6f;mission=Tent+P(1.4f,-1.4f);break;
   case 11:at=Uni(-12,-27.2f);face=.55f;mission=Uni(0,19.2f);break;
   default:face=yaw;mission=hero.p;break;
  }
  if(leg==4||leg==8){
   // keep the opening spawns away from the people sitting at camp
   for(int i=0;i<Goal&&i<actors.Count;i++){
    var a=actors[i];
    if(leg==8){a.type=2;a.species=0;a.p=a.home=Safe(CampFire+Forward(1.2f+i*2.6f)*12.5f);}
    else if((a.p-CampFire).Length()<11)a.p=a.home=Safe(P(17,-5+i*6));
   }
   if(leg==8){at=CampFire+P(-1,-3.6f);face=.3f;}
  }
  hero.p=at;hero.yaw=yaw=face;
  if(leg==8)hero.p=Safe(at);
  SyncTripProps();
  save();
 }
 void SyncTripProps(){
  foreach(var o in tripProps)props.Remove(o);
  tripProps.Clear();
  if(!trip||OnCampus||leg==3||leg==10)return;
  tripProps.Add(new Prop(2,Parked,1.75f,1.5f));
  tripProps.Add(new Prop(2,Tent,1.3f,1.6f));
  tripProps.Add(new Prop(2,Tent+P(8.5f,1),1.3f,1.6f));
  tripProps.Add(new Prop(2,Tent+P(-1,-6.5f),1.3f,1.6f));
  tripProps.Add(new Prop(1,CampFire,.85f,.6f));
  props.AddRange(tripProps);
 }
 void FinishRide(){leg++;ContinueTrip();sound("reward");}
 void TripInteract(){
  if(Driving){FinishRide();return;}
  if(feast>0){feast=Min(feast,.01f);return;}
  if(advance>0)return;
  if(TripHunt){Collect();return;}
  if(leg>=Legs)return;
  if(Distance>2){Tell("Move closer to the gold marker");return;}
  if(Cargo>0&&meat<Cargo){Tell("Missing meat   /   Hunt "+(Cargo-meat)+" more");return;}
  if(Cargo>0)meat-=Cargo;
  chat=0;
  if(leg==7){
   // everyone sits down around the fire to eat before the night goes wrong
   feast=FeastTime;hero.p=SeatAt(5);hero.yaw=yaw=Bearing(CampFire-hero.p);sound("reward");save();return;
  }
  if(leg==9){
   // crawl into the tent and watch the night pass
   feast=SleepTime;hero.p=Tent;sound("reward");save();return;
  }
  V previous=hero.p;float face=yaw;
  leg++;sound("reward");
  if(leg==Legs){
   if(!tripDone){coins+=1500;tripDone=true;}
   page=Page.Finale;if(skin==1)sound("sheru");save();return;
  }
  ContinueTrip();
  if(leg==6||leg==7){hero.p=previous;yaw=hero.yaw=face;}
  if(leg==2)Tell("Dr Faisal and Ma'am Musarrat are coming along",3);
  if(leg==6)Tell("First-aid kit   /   Run to the river",3);
  if(leg==7)Tell("Hamza is patched up   /   Back to camp",3);
 }
 public V CarAt(out float heading){
  if(leg<=2||leg>=11){heading=leg>=11?-PI/2:PI/2;return Uni(-14,-31);}
  if(leg==3||leg==10){
   float u=Limit(ride/RideTime,0,1);u=u*u*(3-2*u);
   V a=CarPath(leg==3?u:1-u),b=CarPath(Limit(leg==3?u+.01f:1-u-.01f,0,1));
   if(leg==10&&u>.985f){heading=-PI/2;return a;}
   heading=(b-a).Length()>.0001f?Bearing(b-a):PI/2;return a;
  }
  heading=.62f;return Parked;
 }
 static readonly V[] Route={Uni(-14,-31),Uni(-6,-31),Uni(-.6f,-35),Uni(0,-42),Uni(0,-172)};
 static V CarPath(float u){
  float total=0;for(int i=1;i<Route.Length;i++)total+=(Route[i]-Route[i-1]).Length();
  float d=u*total;
  for(int i=1;i<Route.Length;i++){
   float seg=(Route[i]-Route[i-1]).Length();
   if(d<=seg)return V.Lerp(Route[i-1],Route[i],d/seg);
   d-=seg;
  }
  return Route[Route.Length-1];
 }
 public bool Solid(V p,float pad=0){
  foreach(var b in blocks)if(p.X>b[0]-pad&&p.X<b[2]+pad&&p.Z>b[1]-pad&&p.Z<b[3]+pad&&p.Y<b[4])return true;
  return false;
 }
 public V Room(V p){
  if(!Indoor)return p;
  float cx=CX+(leg==0?0:24),hw=leg==0?6.2f:5.2f;
  return new V(Limit(p.X,cx-hw,cx+hw),Min(p.Y,3.12f),Limit(p.Z,415.8f,424.2f));
 }
 V Slide(V p,V d){
  V q=p+P(d.X,0);if(Solid(q,.3f))q=p;
  V r=q+P(0,d.Z);if(Solid(r,.3f))r=q;
  if(Indoor){float cx=CX+(leg==0?0:24),hw=leg==0?6.2f:5.2f;r=P(Limit(r.X,cx-hw,cx+hw),Limit(r.Z,415.8f,424.2f));}
  else r=P(Limit(r.X,CX-58,CX+58),Limit(r.Z,-38.6f,58));
  return r;
 }
 public string Ending=>new[]{"A table for one","The second crossing","A light in the pass","The long table"}[aid];
 public string Ferry=> (aid&1)!=0?"Mira: Your second boat brought the mill families home.":"Mira: The mill families spent the night on the far bank.";
 public string Shelter=> (aid&2)!=0?"Kael: Your shelter kept the night crew warm.":"Kael: We took turns keeping watch in the cold.";
 public string Lesson=>new[]{"My purse was full. At supper, six seats stood empty.","I paid for a boat. Six more voices filled the room.","We shared a roof. Next time I will send a boat, too.","I set out to feed my family. Tonight the whole valley sat down."}[aid];
 public void Share(){
  if(!Choice||meat<Cargo)return;
  aid|=chapter==10?1:2;
  Interact();
 }
 public V mission;
 public bool Endless=>mode==5;
 public bool Cabin=>story&&(chapter<3||chapter>=14&&page!=Page.Won);
 public bool TaskOnly=>story&&chapter!=4&&chapter!=9&&chapter!=12||trip&&!TripHunt;
 public bool Talking=>(story&&!Cabin&&chapter!=11||trip&&!Driving&&leg<Legs&&feast<=0&&advance<=0)&&page==Page.Play&&!showMap&&TaskOnly&&Distance<=2;
 public string Speaker=>trip?TripSpeakers[Math.Min(leg,Legs)]:Market?"Bram":chapter==8?"Mira":chapter==10?"Nara":"Kael";
 public string Detail=>trip?TripDetails[Math.Min(leg,Legs)]:chapter==3?"Kael joins your crew":chapter==5?"3 packs for the shelter":chapter==6?"Payment   +450":chapter==7?(boots?"Boots equipped":"Cost   200 coins"):chapter==8?"Hand over the medical bag":chapter==10?"Payment   +500":"Payment   +700";
 public bool Market=>story&&chapter>=5&&chapter<=7;
 public int meat;
 public bool boots;
 public int Available=>Math.Max(0,coins-(chapter==7&&!boots?200:0));
 public int Cargo=>trip?(leg==7?3:0):chapter==5?3:chapter==10?5:chapter==13?7:0;
 public string Package=>trip?"Shikar night":Market?"Bram's provisions":chapter==3?"Kael   /   Trail guide":chapter==8?"Mira   /   Medic":chapter==10?"Nara   /   Ferryman":chapter==13?"Kael   /   Caravan":"After the flood";
 public int Quota=>Endless?int.MaxValue:trip?(leg==8?2:3):3+2*mode;
 public float Heat=>Endless?score/(12f+score):0;
 public int Damage=>Endless?5+score:mode>2?20+(mode-2)*4:damage[mode];
 public string Progress=>Endless?"Kills  "+score+"   /   Tier "+(score+1):"Hunt quota    "+score+" / "+Quota;
 public string Objective=>trip?TripObjective(leg):new[]{"Answer the radio","Pack medicine","Leave the lodge","Meet Kael on the trail","Gather three meat packs","Deliver 3 meat packs to Bram","Collect 450 coins","Buy trail boots   /   200 coins","Find Mira at Mist River","Gather five meat packs","Bring 5 packs to Nara","Light the camp beacon","Gather seven meat packs","Deliver 7 packs to Kael","Call Mira from home","The valley reunited"}[chapter].Replace("Buy trail boots   /   200 coins",boots?"Check your trail boots":"Buy trail boots   /   200 coins");
 public string Line=>trip?(Talking&&TripTalks[Math.Min(leg,Legs)]!=""?TripTalks[Math.Min(leg,Legs)]:TripBrief):new[]{"Six families are stranded. Your sister calls.","Mira: Bring Dad's medical bag to the river.","Kael is waiting beyond the tree line.","Kael: Your father kept a seat for every traveller.","Bring the meat to Bram's provisions stall.","Bram: Your dad opened this shop in the last flood.","Bram: Take your pay. You'll need boots upriver.",boots?"Bram: Your boots are ready. Find Mira.":"Trail boots reduce sprint drain by one third.","Mira: The medicine! Now we can move the sick.","The rescue boat needs food for the crossing.","One boat takes the sick. A second can bring the families.","Light the beacon so Nara can find the landing.","Prepare provisions for the winter caravan.","The pass is freezing. Your fee could shelter the crew.","Mira is calling. Who made it back for supper?","The bridge is open. Everyone made it home."}[chapter];
 public float Distance=>(hero.p-mission).Length();
 public void ContinueStory(){
  if(chapter>=15){chapter=0;meat=0;aid=0;}
  story=true;trip=false;
  map=chapter<8?0:chapter<11?1:chapter<14?2:0;
  if(!TaskOnly)meat=0;
  regions|=1<<map;
  Begin(map);SyncTripProps();save();
 }
 public void Proceed(){if(trip)ContinueTrip();else ContinueStory();}
 public void Retry(){if(trip)ContinueTrip();else if(story)ContinueStory();else Start(mode);}
 public void Interact(){
  if(page!=Page.Play||showMap)return;
  if(trip){TripInteract();return;}
  if(!story||(!Cabin&&!TaskOnly)){Collect();return;}
  if(Distance>2){Tell("Move closer to the gold marker");return;}
  if(Cargo>0&&meat<Cargo){Tell("Missing provisions");return;}
  if(chapter==3)people|=1<<12;
  if(Cargo>0)meat-=Cargo;
  if(chapter==6)coins+=450;
  if(chapter==7&&!boots){
   if(coins<200){Tell("Earn 200 coins in free play");return;}
   coins-=200;boots=true;
  }
  if(chapter==10&&(aid&1)==0)coins+=500;
  if(chapter==13&&(aid&2)==0)coins+=700;
  V previous=hero.p;float face=yaw;chapter++;sound("reward");
  if(chapter==15){
   if(!finished){coins+=1000;finished=true;}
   page=Page.Finale;if(skin==1)sound("sheru");save();return;
  }
  ContinueStory();
  if(chapter<3||chapter==6||chapter==7){hero.p=previous;yaw=face;}
  if(chapter==4)Tell("Kael joined your roster",3);
  if(chapter==8)Tell("Trail boots equipped   /   Sprint longer",3);
  if(chapter==11)Tell((aid&1)!=0?"The second boat is on its way":"Nara paid 500 coins",3);
  if(chapter==14)Tell((aid&2)!=0?"The night crew has shelter":"Kael paid 700 coins",3);
 }
 void Replace(Actor a){
  V v=Safe(hero.p+Forward(R(0,6.28f))*22);
  if((v-hero.p).Length()<11)v=Safe(-hero.p+P(12,8));
  if((v-hero.p).Length()<9)v=Safe(P(hero.p.X>0?-18:18,hero.p.Z>0?-14:14));
  int t=a.type==3?3:score%2+1;
  actors[actors.IndexOf(a)]=new Actor(t,v){species=t==3?0:(score+map)%6,timer=2,yaw=R(0,6.28f)};
 }

 public string HeroName=>Names[skin];
 public V entry=P(-28,-23);
 public V[] animals={P(-16,-6),P(-7,7),P(15,21),P(1,11),P(24,7),P(10,24),P(30,-2)};
 public V[] guards={P(-11,-2),P(18,10),P(6,3),P(-8,13),P(10,21)};
 public void Select(int index){if(index==partner)partner=-1;skin=index;save();}
 void Reward(int type){
  bonus=type==1?deerCoins:boarCoins;coins+=bonus;earned+=bonus;rewardTime=2.1f;
  heal=Math.Min(5,100-hero.hp);hero.hp+=heal;best=Math.Max(earned,best);sound("reward");save();
 }
 public int Goal=>Cabin||TaskOnly?0:Endless?7:Math.Min(7,Quota);
 public int Guards=>Cabin||TaskOnly?0:trip?(leg==4?2:0):Endless?4:Math.Min(5,3+mode);
 public float Range=>Endless?3+5*Heat:range[Math.Min(mode,2)];
 public string Mode=>new[]{"Easy","Medium","Hard","Expert","Master","Endless"}[mode];
 public float time,lift,vy,yaw,pitch,flash,hit,step;
 public Action<string> sound=s=>{};
 Random rng;
 public float R(float a,float b)=>a+(b-a)*(float)rng.NextDouble();
 public Hunt(){
  rng=new Random(335);
  foreach(var v in new[]{P(27,-10),P(36,-7),P(33,-17),P(24,-18)})props.Add(new Prop(3,v,2.3f,6));
  for(int i=0;i<265;i++){
   V p=P(R(-42,42),R(-32,32));
   if((p-P(-28,-23)).Length()<6 || (p-P(-5,8)).Length()<9 || (p-P(30,-13)).Length()<12 || (p-P(14,22)).Length()<7 || (Abs(p.X+12-p.Z*.7f)<3&&p.Z<12)||props.Exists(o=>(o.p-p).Length()<3))continue;
   int k=i<196?0:i<234?1:2;
   props.Add(new Prop(k,p,k==0?.59f:k==1?.86f:1.16f,k==0?7:.85f));
  }
  props.Add(new Prop(2,P(-22,-14),1.2f,.83f));
  Start(0);page=Page.Menu;
 }
 public void Start(int level){story=trip=false;Begin(level);SyncTripProps();}
 void Begin(int level){
  tracks.Clear();keepers=trophies=clean=points=0;arrows=12;stamina=100;fatigued=false;bow=true;if((owned&gun)==0)gun=0;
  grace=steady=suspicion=callDelay=noticeTime=shotTime=pressure=noise=0;covered=aiming=crouch=showMap=false;
  Quality="Unrated";notice="";wind=.35f+map*1.8f;
  rng=new Random(143+level);mode=level;page=Page.Play;score=earned=bonus=heal=0;rewardTime=time=lift=vy=step=flash=hit=0;yaw=.62f;pitch=.29f;
  if(map==1)yaw=.15f;else if(map==2)yaw=-.95f;
  routeAnimals=routeGuards=null;routeStart=null;detectionScale=map==1?.85f:1;
  loadPlan?.Invoke(this);
  hero=new Actor(0,Safe(routeStart??(map==0?entry:map==1?P(-39,-25):P(38,-26)))){hp=100,yaw=yaw};actors.Clear();
  if(Cabin){
   yaw=0;hero.p=new V(0,25,-2);hero.yaw=0;escort=null;
   mission=new V(chapter==1?3.8f:chapter==2?0:-3.8f,25,chapter==2?4.1f:2.2f);
   return;
  }
  if(story){
   mission=Safe(hero.p+Forward(yaw)*16);
   if(Market){
    for(int i=0;i<40;i++){
     var trial=Bound(hero.p+Forward(yaw+Sin(i*2.4f)*.82f)*(10+i*.32f));
     if(props.Exists(o=>(o.p-trial-P(0,2)).Length()<o.radius+3.3f))continue;
     mission=trial;break;
    }
    yaw=Bearing(mission-hero.p);
   }
  }
  V[] spawn=map==0?animals:map==1?new[]{P(-38,-7),P(-32,12),P(-21,25),P(-16,6),P(-36,27),P(-10,-3),P(-27,-12)}:
   new[]{P(22,-15),P(12,10),P(27,4),P(9,-10),P(34,21),P(12,18),P(-5,8)};
  if(routeAnimals!=null)spawn=routeAnimals;
  for(int i=0;i<Goal;i++)Add(i==0||i==1||i==3||i==5?1:2,spawn[i]);
  for(int i=0;i<Goal;i++)actors[i].species=new int[,]{{0,1,2,0,3,4,5},{3,4,0,2,1,5,0},{5,0,4,1,3,0,2}}[map,i];
  escort=new Actor(0,Safe(hero.p+P(-1.65f,0))){avatar=partner};protect=0;
  for(int i=0;i<Guards;i++)Add(3,routeGuards!=null?routeGuards[i]:map==0?guards[i]:map==1?P(-31+4*i,-6+i*7):P(25-i*3,-12+i*6));
 }
 void Add(int t,V v){
  v=Safe(v);
  actors.Add(new Actor(t,v){yaw=R(-3,3),timer=R(.5f,3)});
 }
 public static V Bound(V v)=>P(Limit(v.X,-42,42),Limit(v.Z,-32,32));
 public V Move(V v,V delta,float y){
  V p=Bound(v+delta);
  foreach(var o in props){
   if(y>o.height||Abs(p.X-o.p.X)>3)continue;
   var d=p-o.p;float n=d.Length(),r=o.radius+.36f;
   if(n<r)p=o.p+(n<.001f?V.UnitX:d/n)*r;
  }
  return Bound(p);
 }
 public Actor Target(){
  Actor target=null;float best=999;
  foreach(var a in actors){
   if(a.hp<=0)continue;
   var delta=a.p-hero.p;float d=delta.Length(),front=V.Dot(delta,Forward(yaw));
   if(!bow){
    if(d<2.85f&&(d<.85f||front>.52f*d)&&d<best&&!Blocked(hero.p,a.p)){best=d;target=a;}
    continue;
   }
   if(front<=0||d>26)continue;
   float offset=Abs(V.Dot(delta,Forward(yaw+PI/2)));
   if(offset>.68f+d*(.012f+steady*.024f)||Blocked(hero.p,a.p))continue;
   float cost=offset+.028f*d;if(cost<best){best=cost;target=a;}
  }
  return target;
 }
 void Attack(){
  if(bow&&gun==0&&arrows+spares==0){Tell("No arrows   /   Press 2 for knife");return;}
  if(bow&&steady<.42f&&Target()!=null&&(Target().p-hero.p).Length()>10){Tell("Hold still to build focus",1.3f);return;}
  if(!ready){if(stamina<(gun==8?10:gun>0?16:8))Tell("Rest to recover stamina");return;}
  var a=Target();hero.cool=gun==1?1.25f:gun==2?.95f:gun==4?1.45f:gun==8?1.1f:bow?.88f:.53f;stamina-=gun==8?10:gun>0?16:bow?8:4;
  sound(gun>0?"pulse":bow?"release":"swing");if(bow&&gun==0){if(arrows>0)arrows--;else{spares--;save();}}
  shotTime=bow?.27f:0;shotFrom=hero.p+V.UnitY*1.32f;
  shotTo=a==null?shotFrom+Forward(yaw)*26:a.p+V.UnitY*.95f;
  noise=bow?1.2f:.5f;pressure=Min(1,pressure+(gun==1?.55f:gun==2?.16f:gun==4?.08f:gun==8?.22f:bow?.3f:.1f));
  foreach(var b in actors)if(b!=a&&b.hp>0&&b.type!=3&&((b.p-hero.p).Length()<(bow?16:6)||(b.p-shotTo).Length()<9)){
   b.fear=4;b.curious=0;
   b.home=Bound(b.home+Forward(b.yaw+.45f)*9);
  }
  float focus=steady;steady=0;
  if(a==null){Tell("Miss    /    Nearby wildlife alerted",1.25f);return;}
  hit=.21f;sound("fx2");
  if(--a.hp>0)return;
  if(a.type==3){if(Endless)Replace(a);keepers++;Tell("Caretaker down");return;}
  float dist=(a.p-hero.p).Length();
  float accuracy=Abs(V.Dot(a.p-hero.p,Forward(yaw+PI/2)));
  bool precise=bow?focus>.8f&&accuracy<.56f&&!a.alert:!a.alert||crouch;
  if(precise)clean++;
  Quality=precise?"Pristine":a.alert?"Rushed":"Standard";
  int extra=precise?75:0;
  int award=(a.type==1?100:150)+extra+(bow?(int)dist*2:45);points+=award;bank+=award;
  records[map]=Math.Max(points,records[map]);
  if(story||trip)meat++;
  kills++;score++;Reward(a.type);sound(a.type==1?"call":"grunt");
  if(precise){earned+=50;bonus+=50;coins+=50;best=Math.Max(best,earned);save();}
  Tell(Quality+"    /    "+(precise?"Precision bonus":"Trophy nearby"),1.75f);
  if(Array.IndexOf(Marks,kills)>=0)Tell("New badge   /   "+kills+" kills   /   Field journal",3);
  if(Endless||score<=Quota-Goal){
   if(Endless){endlessBest=Math.Max(endlessBest,score);if(score%10==0){wins++;if(skin==1)sound("sheru");}}
   Claim(a);Replace(a);Tell(Endless?"Tier "+(score+1)+"    /    Difficulty increased":"Fresh tracks in the valley");return;
  }
  if(score==Quota){wins++;chapters|=1<<map;Claim(a);page=Page.Won;sound("win");if(skin==1)sound("sheru");if(story){chapter++;save();}if(trip){leg++;page=Page.Play;advance=AdvanceTime;save();Tell(leg==5?"Three for the barbecue   /   Head back to camp":"The boars ran off   /   Camp is safe again",2.4f);}}
 }
 public void Tick(float dt,float x,float z,bool run,bool jump,bool attack){
  if(page==Page.Menu||page==Page.Heroes||page==Page.Modes){time+=dt;return;}if(page==Page.Won){foreach(var a in actors)if(a.hp<=0)a.dead+=dt;return;}if(page==Page.Fallen){hero.dead+=dt;if(hero.dead>=2)page=Page.Lost;return;}
  if(page!=Page.Play||showMap)return;
  dt=Min(.05f,dt);time+=dt;rewardTime=Max(0,rewardTime-dt);flash=Max(0,flash-dt);hit=Max(0,hit-dt);
  protect=Max(0,protect-dt);
  if(Driving){
   ride+=dt;hero.speed=0;hero.gait=0;noticeTime=Max(0,noticeTime-dt);
   if(ride>=RideTime)FinishRide();
   return;
  }
  if(trip){
   stepClock+=dt;
   if(feast>0){
    feast-=dt;hero.speed=hero.gait=0;noticeTime=Max(0,noticeTime-dt);
    if(feast<=0){
     feast=0;bool night=leg==7;leg++;ContinueTrip();
     if(night){sound("call");Tell("Wild boars!   /   Drive them away from camp",3);}else Tell("Morning   /   Pack up, Bilal is driving",3);
    }
    return;
   }
   if(advance>0&&(advance-=dt)<=0){advance=0;ContinueTrip();return;}
   if(Talking){chat+=dt;if(chat>=ChatTime){TripInteract();return;}}else chat=0;
  }
  if(trip&&leg==6&&!Talking&&(rescue-=dt)<=0){rescue=0;page=Page.Lost;sound("loss");return;}
  if(!Cabin&&!trip&&partner>=3&&skin!=partner){
   escort.avatar=partner;
   V aim=hero.p+Forward(yaw-1.57f)*1.65f+Forward(yaw)*.62f;
   V delta=aim-escort.p;float len=delta.Length();
   escort.speed=Min(8,len*4);
   if(len>6)escort.p=Safe(aim);
   else if(len>.05f)escort.p=Move(escort.p,delta*(Min(escort.speed*dt,len)/len),0);
   escort.gait+=(Limit(escort.speed/4f,0,1.35f)-escort.gait)*Min(1,dt*9);
   escort.cycle+=dt*escort.speed*2;escort.yaw=len>.65f?Atan2(delta.X,delta.Z):yaw;
  }
  hero.cool-=dt;hero.yaw=yaw;
  grace=Max(0,grace-dt);shotTime=Max(0,shotTime-dt);callDelay=Max(0,callDelay-dt);noticeTime=Max(0,noticeTime-dt);
  pressure=Max(0,pressure-dt*.022f);noise=Max(0,noise-dt);
  wind+=dt*(.042f+.063f*Sin(.32f*time));
  suspicion=Max(0,suspicion-dt*12);
  for(int i=tracks.Count-1;i>=0;i--)if((tracks[i].age+=dt*(tracker?.5f:1))>20)tracks.RemoveAt(i);
  bool moving=x!=0||z!=0;
  if(stamina<1)fatigued=true;
  if(stamina>=20)fatigued=false;
  run=run&&moving&&!crouch&&!aiming&&!fatigued;
  if(jump&&lift==0&&stamina>=10)stamina-=10;else jump=false;
  stamina=Limit(stamina+dt*(run?(boots?-6:-9):moving?6:13),0,100);
  steady=Limit(steady+dt*(!moving&&lift==0?(aiming?.9f:.67f):-2),0,1);
  covered=crouch&&props.Exists(o=>(o.p-hero.p).Length()<o.radius+1.7f);
  float pace=run?7.6f:crouch?1.85f:aiming?2.3f:4;
  var d=Forward(yaw)*z+Forward(yaw+PI/2)*x;
  if(d.Length()>1)d=V.Normalize(d);
  if(jump&&lift==0)vy=7.6f;
  vy-=18*dt;lift=Max(0,lift+vy*dt);if(lift==0)vy=0;
  hero.dir=P(x,z);hero.speed=d.Length()*pace;
  float ease=Min(1,dt*(moving?9:7));
  hero.sdir+=(hero.dir-hero.sdir)*ease;
  hero.gait+=(Limit(hero.speed/4f,0,1.35f)-hero.gait)*ease;
  hero.aimBlend+=((aiming?.65f+.35f*steady:0)-hero.aimBlend)*Min(1,dt*12);
  hero.crouchBlend+=((crouch&&lift<.05f?1:0)-hero.crouchBlend)*Min(1,dt*10);
  if(Cabin){
   var pos=hero.p+d*pace*dt;
   float mx=pos.Z<1.25f?4.09f:4.66f;
   hero.p=new V(Limit(pos.X,-mx,mx),25,Limit(pos.Z,-3.6f,Abs(pos.X)>1.92f?2.22f:4.15f));
   hero.cycle+=dt*hero.speed*2.35f;return;
  }
  if(OnCampus){
   hero.p=Slide(hero.p,d*pace*dt);
   hero.cycle+=dt*hero.speed*2.35f;
   if(lift==0&&hero.speed>0&&(step-=dt)<=0){sound(((int)(time*5)%2)==0?"fx0":"fx1");step=run?.245f:.39f;}
   return;
  }
  hero.p=Move(hero.p,d*pace*dt,lift);
  if(Market&&Abs(hero.p.X-mission.X)<2.45f&&hero.p.Z>mission.Z+.54f&&hero.p.Z<mission.Z+4.2f)hero.p.Z=mission.Z+.54f;
  hero.cycle+=dt*hero.speed*2.35f;
  if(lift==0&&hero.speed>0&&(step-=dt)<=0){sound(((int)(time*5)%2)==0?"fx0":"fx1");step=run?.245f:.39f;}
  if(attack&&!TaskOnly&&hero.cool<=0){Attack();if(page==Page.Won)return;}
  foreach(var a in actors){
   if(a.hp<=0){a.dead+=dt;continue;}
   var to=hero.p-a.p;float dist=to.Length();bool guard=a.type==3;
   // Visual-only smoothing: stride eases with speed, drawn heading turns instead of snapping.
   a.gait+=(Limit(a.speed/(guard?1.65f:1.18f),0,1.5f)-a.gait)*Min(1,dt*8);
   if(!a.yawInit){a.ryaw=a.yaw;a.yawInit=true;}
   a.ryaw+=Limit(Atan2(Sin(a.yaw-a.ryaw),Cos(a.yaw-a.ryaw)),-dt*9,dt*9);
   a.curious=Max(0,a.curious-dt);a.fear=Max(0,a.fear-dt);
   float range=guard?(Endless?9+Heat*8:mode==0?9:Range+7):13;
   bool sight=V.Dot(to,Forward(a.yaw))>.34f*dist&&dist<range&&!Blocked(a.p,hero.p);
   bool scent=V.Dot(-to,Forward(wind))>.83f*dist;
   float senses=(sight?(crouch?.46f:1):.16f)+(scent?.35f:0)+(run?.6f:moving&&!crouch?.27f:0)+(noise>0?.58f:0);
   float reach=range*senses*(covered?.5f:1)*detectionScale;
   bool close=guard?dist<range*(crouch&&!a.alert?.68f:1)+(a.alert?2:0)&&(!Blocked(a.p,hero.p)||dist<4):dist<3.2f||a.fear>0||dist<reach+pressure*3+(a.alert?2:0);
   suspicion=Max(suspicion,Limit(100*(guard?range:reach)/Max(1,dist),0,100));
   if(!guard){
    if(close&&!a.alert){a.fear=2.7f;a.home=Bound(a.p+Forward(Bearing(-to))*8);}
    if((a.track-=dt)<=0&&a.speed>.01f){
     tracks.Add(new Track{p=a.p,yaw=a.yaw,type=a.type});a.track=a.alert?.31f:1.1f;
    }
    if((a.pulse-=dt)<=0&&dist<31){spatial(a.type==1?"call":"grunt",a.p);a.pulse=R(7,16);}
   }
   if(close&&!a.alert)spatial(guard?"alert":a.type==1?"call":"grunt",a.p);
   a.alert=close;a.cool-=dt;a.timer-=dt;
   if(a.timer<=0){a.dir=Forward(R(-PI,PI));a.timer=R(1.5f,4.5f);}
   var dir=(a.p-a.home).Length()>11?a.home-a.p:a.dir;
   a.speed=a.timer<1?0:1.18f;
   if(guard&&!close){
    Actor escort=null;float best=1000;
    foreach(var prey in actors)if(prey.type!=3&&prey.hp>0){
     float weight=(prey.p-a.p).Length()+(prey.alert?-8:0);
     if(weight<best){best=weight;escort=prey;}
    }
    if(escort!=null){
     var patrol=escort.p+Forward(time*.22f+a.home.X)*4.5f;
     dir=patrol-a.p;a.speed=dir.Length()<1?0:escort.alert?2.7f:1.65f;
    }
   }
   if(!close&&a.curious>0){dir=a.refuge-a.p;a.speed=1.7f;}
   if(close){
    dir=guard?to:-to;
    a.speed=guard?(dist<2?0:3+(Endless?Heat*3:mode*.65f)):5.85f+(Endless?Heat*2:mode*.43f);
    if(!guard){
     if(a.timer<.72f)a.speed*=.68f;
     dir+=P(-dir.Z,dir.X)*(.49f*Sin(time*1.9f+a.home.X));
     var edge=a.p-Bound(a.p+dir*.4f)+dir*.4f;
     if(edge.Length()>.1f)dir=V.Normalize(dir+P(.001f,0))-V.Normalize(edge)*1.4f+a.dir*.6f;
    }
   }
   if(guard){
    if(a.wind>0){
     a.speed=0;
     a.wind-=dt;
     if(a.wind<=0){
      if(grace<=0&&dist<=Range&&lift<1.05f&&!Blocked(hero.p,a.p)){
       grace=1.55f;
       if(!trip&&partner>=3&&partner!=skin&&protect<=0&&(escort.p-hero.p).Length()<4){
        protect=15;Tell(Names[partner]+" blocked the hit");sound("reward");continue;
       }
       hero.hp=Math.Max(0,hero.hp-Damage);flash=.38f;sound("fx2");
       if(hero.hp==0){page=Page.Fallen;sound("loss");return;}
      }
     }
    }else if(dist<=Range&&a.cool<=0&&!Blocked(hero.p,a.p)){a.wind=Endless?1.05f-.5f*Heat:mode==0?1.05f:.75f;a.cool=Endless?3.25f-1.55f*Heat:mode==0?3.25f:2.3f;sound("alert");}
   }
   if(a.wind>0)a.speed=0;
   if(dir.Length()>.001f){
    dir=V.Normalize(dir);
    foreach(var b in actors)if(b!=a&&b.hp>0&&(b.p-a.p).Length()<1.2f)dir+=(a.p-b.p)*.8f;
    float angle=Bearing(dir);V next=a.p;
    for(int k=0;k<5;k++){
     var f=Forward(angle+(k==0?0:(k%2==1?1:-1)*((k+1)/2)*.84f));
     next=Move(a.p,f*a.speed*dt,0);if((next-a.p).Length()>=a.speed*dt*.58f)break;
    }
    if((next-a.p).Length()>.001f)a.yaw=Bearing(next-a.p);
    else if(close)a.yaw=angle;
    a.p=next;a.cycle+=dt*a.speed*2.4f;
   }
  }
 }
}
}

