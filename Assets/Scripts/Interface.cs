using System;
using V=System.Numerics.Vector3;
using static System.MathF;
using static Canopy.Hunt;
namespace Canopy {
public abstract class Interface {
 public Hunt g=new Hunt();
 public V eye,look;
 public float mx,my;
 public bool click,quit,muted;
 public virtual void Artwork(int id,float x,float y){}
 public float spin,zoom,orbit;
 public virtual void Fade(){}
 public abstract void Box(float x,float y,float w,float h,int color,float alpha=1);
 public abstract void Text(string s,float x,float y,int size,int color);
 const int gold=0xffce71,white=0xfff8e6,dark=0x092420,red=0xff714c,sage=0xafcfb8,mint=0x83e1bf, panel=0x23463c;
 static readonly string[] Maps={"The Edge","Mist River","Ember Camp"};
 static readonly string[] Heroes={"Trail Ranger","Sheru Bhai","Mira"};
 static readonly string[] Levels={"Easy","Medium","Hard"};
 static readonly string[] Compass={"North","NE","East","SE","South","SW","West","NW"};
 bool campShop;
 Page back=Page.Menu;
 int pending=-1;
 public bool Playing=>g.page==Page.Play&&!Confirming;
 public bool Confirming{get;private set;}
 public int PreviewSkin=-1;
 public bool GuardView;
 public int quality;
 public bool hints=true;
 public Action<int> SetQuality=n=>{};
 string item="",detail="";
 int cost,icon;
 Page originPage;
 Action commit;
 public void ClearOffer(){
  Confirming=false;GuardView=false;PreviewSkin=-1;item="";commit=null;icon=0;
 }
 void Offer(string name,int amount,string info,Action action,int picture=0,int model=-1){
  if(Confirming)return;
  ClearOffer();g.shopMessage="";
  item=name;cost=amount;detail=info;commit=action;originPage=g.page;icon=picture;PreviewSkin=model;
 }
 void Decide(bool yes){
  if(!yes){Confirming=false;click=false;g.shopMessage="Cancelled   /   No coins spent";return;}
  var action=commit;bool ok=yes&&g.page==originPage&&g.Available>=cost;
  if(item=="Trail boots")ok=yes&&g.Talking&&g.chapter==7&&!g.boots&&g.coins>=cost;
  ClearOffer();click=false;
  if(ok)action?.Invoke();else g.shopMessage=yes?"Not enough available coins":"Cancelled   /   No coins spent";
 }
 void Prompt(){
  Box(-1500,-900,4400,2600,0x020e11,.82f);
  Box(352,178,576,366,dark);Box(352,178,576,5,gold);
  Text("Confirm purchase",389,208,39,white);
  Text("Buy "+item+" for "+cost+" coins?",390,278,27,gold);
  int money=item=="Trail boots"?g.coins:g.Available;
  Text("Wallet    "+g.coins+" coins",390,329,22,sage);
  Text(money>=cost?"After purchase    "+(g.coins-cost)+" coins":"Need "+(cost-money)+" more available coins",390,364,23,money>=cost?mint:red);
  if(Button("No    /    Back",438,false,390,230,60,23)){Decide(false);return;}
  if(money>=cost){
   if(Button("Yes    /    Buy",438,true,655,230,60,23))Decide(true);
  }else Text("Unavailable",678,452,23,sage);
 }
 void BuyButton(int x,int y,int width){
  if(Button("Buy    /    "+cost+" coins",y,true,x,width,49,22))Confirming=true;
 }
 void CrewPreview(int id,bool guard){
  bool has=g.Has(false,id);
  string info=guard?"Bodyguard    /    Blocks one hit every 15 seconds":Kind[id]+"    /    Playable hunter";
  Offer(Names[id],has?0:g.Price(false,id),info,()=>{
   if(g.Unlock(false,id)){CrewPreview(id,guard);g.shopMessage=Names[id]+" unlocked";}
  },0,id);
  GuardView=guard;
 }
 void Preview(){
  if(item==""||originPage!=g.page)return;
  int id=PreviewSkin;
  int y=icon>0?421:510;
  Box(678,y,511,icon>0?264:175,dark,.97f);Box(678,y,5,icon>0?264:175,gold);
  if(icon>0){Artwork(icon,829,y+5);y+=89;}
  Text(item+"    /    "+(cost==0?"Owned":"Preview"),704,y+13,28,gold);
  Text(detail,704,y+58,20,white);
  if(id>=0&&!g.Has(false,id)&&(id==12||g.Level<g.Gate(id))){
   Text(id==12?"Meet Kael in Story":"Unlock at level "+g.Gate(id)+"    /    "+cost+" coins",704,624,21,sage);
  }else if(cost>0)BuyButton(704,616,280);
  else if(id>=0){
   if(GuardView){
    if(g.skin==id)Text("Choose another hunter first",704,622,21,sage);
    else if(Button(g.partner==id?"Remove guard":"Assign guard",616,true,704,280,49,22)){
     g.SetPartner(g.partner==id?-1:id);g.shopMessage=g.partner<0?"Travelling alone":item+" will guard you";
    }
   }else if(g.skin==id)Text("Active hunter",704,622,22,mint);
   else if(Button("Play as "+item,616,true,704,280,49,22)){g.Select(id);g.shopMessage="Selected "+item;}
  }else if(icon>0){
   if(g.gun==(1<<(icon-1)))Text("Equipped",704,622,22,mint);
   else if(Button("Equip",616,true,704,280,49,22)){var equip=commit;ClearOffer();equip();}
  }
  if(Button("Close",616,false,997,164,49,21))ClearOffer();
 }
 public void Use(){
  if(Confirming)return;
  if(g.Talking&&g.chapter==7&&!g.boots){
   Offer("Trail boots",200,"Sprint stamina cost falls by one third.",()=>g.Interact());return;
  }
  ClearOffer();g.Interact();
 }
 void Travel(int i){
  if(back==Page.Pause){pending=i;g.page=Page.Confirm;}
  else {g.map=i;g.save();Visit(Page.Modes);}
 }

 public bool Main=>(campShop&&g.page==Page.Shop)||g.page==Page.Menu||g.page==Page.Heroes||g.page==Page.Modes||
  ((g.page==Page.Controls||g.page==Page.Settings||g.page==Page.Maps||g.page==Page.Credits||g.page==Page.Journal||g.page==Page.Confirm)&&back==Page.Menu);
 void Visit(Page p,Page target=Page.Menu){ClearOffer();g.shopMessage="";back=target;g.page=p;}
 public void Escape(){
  if(Confirming){Decide(false);return;}ClearOffer();
  if(Playing){if(g.showMap)g.showMap=false;else g.page=Page.Pause;}
  else if(g.page==Page.Shop)g.page=campShop?Page.Menu:Page.Pause;else if(g.page==Page.Pause)g.page=Page.Play;
  else if(g.page==Page.Finale||g.page==Page.Won||g.page==Page.Lost)g.Home();
  else if(g.page==Page.Confirm&&pending>=0)g.page=Page.Maps;
  else if(g.page==Page.Controls||g.page==Page.Maps||g.page==Page.Settings||g.page==Page.Journal||g.page==Page.Confirm)g.page=back;
  else if(g.page!=Page.Fallen)Visit(Page.Menu);
 }
 public void Camera(float clock){

  if(g.Sleeping){
   // outside the glowing tent, the dying fire in front, the camera drifting up to the stars
   V to=V.Normalize(CampFire-Tent),side=new V(to.Z,0,-to.X);
   float late=1-g.feast/SleepTime;
   eye=Tent+to*4.6f+side*2.4f+V.UnitY*(1.35f+late*.9f);
   look=Tent+to*.6f+V.UnitY*(.9f+late*3.2f);camDist=0;return;
  }
  if(g.Feasting){
   float spin=.9f+clock*.07f;
   eye=CampFire+Forward(spin)*5.4f+V.UnitY*2.25f;look=CampFire+V.UnitY*.75f;camDist=0;return;
  }
  if(g.Talking){
   V focus=g.mission+(g.Market?P(0,2.14f):V.Zero);
   V front=g.Market?P(0,-1):Forward(Bearing(g.hero.p-focus));
   eye=focus+front*(g.Market?3.72f:3.06f)+P(front.Z,-front.X)*.44f+V.UnitY*1.82f;
   look=focus+V.UnitY*1.31f;return;
  }
  if(g.page==Page.Finale&&g.trip){eye=Uni(-5,13.2f)+V.UnitY*2.1f;look=Uni(-1.4f,20.3f)+V.UnitY*1.3f;return;}
  if(g.Driving){
   V car=g.CarAt(out float heading);V ahead=Forward(heading);
   V want=car-ahead*8.4f+P(ahead.Z,-ahead.X)*1.3f+V.UnitY*3.2f;
   float dt0=Min(.1f,Max(0,clock-lastClock));lastClock=clock;
   eye=(eye-want).Length()>14?want:eye+(want-eye)*(1-Exp(-4*dt0));
   look=car+ahead*3.6f+V.UnitY*.95f;camDist=0;return;
  }
  if(g.page==Page.Finale){eye=new V(.82f,27.4f,-5.25f);look=new V(.82f,25.65f,1.14f);return;}
  if(g.Cabin){eye=new V(0,30.1f,-9.4f);look=new V(0,26.17f,1.24f);return;}
  if(g.page==Page.Heroes){
   eye=P(-20.8f,-9.4f)+V.UnitY*1.32f;look=P(-18.45f,-6.3f)+V.UnitY*(1.23f+.68f*zoom)+P(.48f*zoom,-.5f*zoom);return;
  }
  if(Main){eye=P(-21.6f+.38f*Sin(clock*.22f),-9)+V.UnitY*1.23f;look=P(-17,-4.6f)+V.UnitY*(.94f+.05f*Sin(clock*.4f));return;}
  look=g.hero.p+V.UnitY*(1.47f+g.lift*.72f);
  float view=g.yaw+orbit;V back=-Forward(view)*Cos(g.pitch)+V.UnitY*Sin(g.pitch);
  float d=g.Indoor?3.3f:4.85f;
  if(g.trip&&g.OnCampus){
   for(float t=.4f;t<d;t+=.15f)if(g.Solid(look+back*t,.12f)){d=Max(1.05f,t-.3f);break;}
  }else foreach(var o in g.props){
   if(o.height<2)continue;
   V v=o.p-g.hero.p;
   float t=V.Dot(v,-Forward(view));
   if(t>0&&t<6&&(v+Forward(view)*t).Length()<o.radius+.35f)d=Min(d,Max(1.05f,(t-o.radius-.32f)/Cos(g.pitch)));
  }
  // Camera pulls in at once when something blocks the view, but eases back out so it doesn't pop.
  float dt=Min(.1f,Max(0,clock-lastClock));lastClock=clock;
  if(d<camDist||camDist<=0)camDist=d;else camDist+=(d-camDist)*(1-Exp(-6*dt));
  eye=look+back*camDist;
 }
 float camDist,lastClock;

 string Clock=>((int)g.time/60).ToString("00")+":"+((int)g.time%60).ToString("00");
 bool Inside(float x,float y,float w,float h)=>mx>=x&&mx<x+w&&my>=y&&my<y+h;
 bool Button(string caption,int y,bool primary=false,int x=78,int w=450,int h=54,int size=27){
  bool over=Inside(x,y,w,h);
  int ink=primary||over?dark:white;
  Box(x,y,w,h,over?white:primary?gold:panel,.98f);
  if(!primary&&!over)Box(x,y,3,h,sage,.42f);
  Text(caption,x+(w>90?16:22),y+(h-size*1.22f)*.5f,size,ink);
  if(w>90)Text(">",x+w-27,y+(h-28)*.5f,23,ink==dark?dark:gold);
  if(!over||!click)return false;
  click=false;return true;
 }
 bool Pair(string label,int y,bool right=false,bool main=false)=>Button(label,y,main,right?309:78,219);
 void Bar(float x,float y,float width,float height,float value,int col){
  Box(x,y,width,height,white,.18f);
  Box(x,y,width*Limit(value,0,1),height,col);
 }
 void Label(string left,string right,int y,int color=white){
  Text(left,80,y,23,sage);Text(right,263,y,24,color);
  Box(79,y+34,446,1,white,.14f);
 }
 void Heading(string heading,string sub){
  Text(heading,75,92,66,white);
  Text(sub,79,175,23,gold);
 }
 void Back(int y=583){if(Button("Back",y))Escape();}
 void Home(){
  Text("The Hunter",73,87,109,white);
  Text("Kala Valley    /    "+g.MapName,79,225,26,gold);
  if(Pair(g.HeroName,288)){g.shopMessage="";Visit(Page.Heroes);}
  if(Pair("Field journal",288,true)){book=0;Visit(Page.Journal);}
  Text("Change hunter   [C]",80,349,19,sage);
  Text(g.coins+" coins",312,349,19,sage);
  Box(754,196,453,200,dark,.93f);Box(754,196,453,4,gold);
  Text("One night out",775,209,36,gold);
  Text(g.leg>=Legs||g.tripDone&&g.leg==0?"Story complete   /   Replay the night":g.leg==0?"New story   /   A shikar after the last class":"Story   /   "+TripObjective(g.leg),775,258,21,white);
  if(Button(g.leg==0&&!g.tripDone?"Start new story":g.leg>=Legs||g.leg==0?"Replay story":"Continue story",296,true,774,414,50,24))g.ContinueTrip();
  Text("Campus to camp    /    COMSATS Wah",776,358,19,sage);
  Box(754,416,453,231,dark,.93f);
  Text("After the flood",775,430,36,gold);
  Text(g.chapter==15?"Valley restored   /   Replay campaign":"Story   /   "+g.Objective,775,479,21,white);
  if(Button(g.chapter==0?"Start story":g.chapter==15?"Replay story":"Continue story",515,true,774,414,50,24))g.ContinueStory();
  if(Button("Endless    /    Best "+g.endlessBest+" kills",576,false,774,414,50,23))g.Start(5);
  if(Pair("Play",403,false,true))Visit(Page.Modes);
  if(Pair("Level select",403,true))Visit(Page.Maps);
  if(Pair("Controls",468))Visit(Page.Controls);
  if(Pair("Settings",468,true))Visit(Page.Settings);
  if(Pair("Credits",533,true))Visit(Page.Credits);
  if(Pair("Quit",533)){pending=-1;Visit(Page.Confirm);}
  if(Button("Inventory   [I]     /     "+g.coins+" coins",600,true,78,450,49,25))ShopOpen();
 }
 int group,book,stock;
 void Roster(){
  Heading("Crew roster","Level "+g.Level+"    /    "+g.coins+" coins     /    "+g.HeroName);
  Text("Drag to rotate    /    Scroll to zoom    /    F  Front",82,211,18,sage);
  for(int n=0;n<5;n++)if(Button(new[]{"Hunters","Crew I","Crew II","Crew III","Kael"}[n],241,n==group,78+n*91,87,38,16)){ClearOffer();group=n;g.shopMessage="";}
  for(int i=group*3;i<Math.Min(Names.Length,group*3+3);i++){
   int y=285+(i%3)*64;
   bool has=g.Has(false,i);
   string label=Names[i]+(has?(i==g.skin?"    /    Active":"    /    Owned"):i==12?"    /    Story":"    /    L"+g.Gate(i)+"    "+g.Price(false,i)+" coins");
   bool shown=i==(PreviewSkin>=0?PreviewSkin:g.skin);
   if(Button(label,y,shown&&!GuardView,78,i>=3?321:450,54,21))CrewPreview(i,false);
   if(i>=3&&Button("Guard",y,shown&&GuardView,406,122,54,20))CrewPreview(i,true);
  }
  Text(g.shopMessage!=""?g.shopMessage:g.partner>=3?"Bodyguard   /   "+Names[g.partner]:"Select a hunter or guard to preview.",80,480,21,gold);
  if(Button("Choose difficulty",523,true))Visit(Page.Modes);
  Back(596);
 }
 void Choices(bool maps){
  Heading(maps?"Level select":"Difficulty",maps?""+g.coins+" coins    /    Select or buy a location":g.MapName+"     /     "+g.HeroName);
  for(int i=0;i<3;i++){
   int y=248+103*i;
   string name=maps?"0"+(1+i)+"    "+Maps[i]+(g.map==i?"     /     Current":""):Levels[i]+"    /    Hunt "+(3+i*2)+" animals";
   if(maps&&!g.Has(true,i))name+="   /   "+g.Price(true,i)+" coins";
   if(Button(name,y,maps?i==g.map:i==g.mode)){
    if(!maps)g.Start(i);
    else if(g.Has(true,i)){ClearOffer();Travel(i);}
    else{int id=i;Offer(Maps[id],g.Price(true,id),id==1?"River crossing, rain and dense cover":"Dusk, campfires and village paths",()=>{if(g.Unlock(true,id))Travel(id);});}
   }
   string note=maps?(new[]{"Sunlit meadow","Rain and river cover","Dusk at the village"}[i]+"   /   Best   "+g.records[i]):(3+i)+" caretakers     /     "+g.range[i]+" m range     /     "+g.damage[i]+" damage";
   Text(note,82,y+58,21,sage);
  }
  if(!maps){
   Box(751,224,455,350,dark,.94f);
   Text("Advanced hunts",775,239,34,gold);
   if(Button("Expert     /     9 animals",303,false,775,407,52,24))g.Start(3);
   if(Button("Master    /    11 animals",369,false,775,407,52,24))g.Start(4);
   if(Button("Endless    /    Best "+g.endlessBest,435,true,775,407,52,24))g.Start(5);
   Text("Every endless kill raises the threat.",776,504,21,white);
   Text("Survive as long as you can.",776,533,19,sage);
  }
  if(maps){Text(g.shopMessage,80,544,20,gold);Back(582);}
  else{
   if(Pair("Home",582))Visit(Page.Menu);
   if(Pair("Level select",582,true))Visit(Page.Maps);
  }
 }
 void Confirm(){
  bool exit=pending<0;
  Heading(exit?"Quit game?":"Restart hunt?",exit?"Your coins and records are saved.":"Travel to "+Maps[pending]+" and start a fresh round.");
  if(!exit)Text("This ends your current hunt. Banked coins stay.",80,269,22,white);
  if(Pair(exit?"Quit":"Restart",407,false,true)){
   if(exit)quit=true;
   else{g.ChangeMap(pending);back=Page.Menu;}
  }
  if(Pair("Cancel",407,true))Escape();
 }
 void Controls(){
  Heading("Field guide","Hunt the quota. Watch the wind and listen for calls.");
  string[] left={"Move","Run   /   Crouch","Look   /   Turn","Jump   /   Call","Bow   /   Knife","Steady   /   Action","Collect trophy","Map   /   Pause","Mute   /   Hunter"};
  string[] right={"WASD   or   Arrows","Shift   /   Ctrl","Mouse   /   Q and R","Space   /   T","1   /   2","Right click   /   Click or F","E","Tab   /   Esc","M   /   C in pause"};
  for(int i=0;i<left.Length;i++)Label(left[i],right[i],218+39*i);
  Back(584);Text("B   Shop    /    3 - 6   Gear    /    Alt   Cursor",85,646,16,sage);
 }
 void Adjust(string name,int y,ref int value,int low){
  Text(name,80,y+9,25,white);
  for(int i=0;i<10;i++)Box(240+i*10,y+17,7,17,i<value?gold:panel);
  if(Button("-",y,false,352,56,50,26)){value=Math.Max(low,value-1);g.save();}
  Text(value.ToString(),418,y+9,25,white);
  if(Button("+",y,false,472,56,50,26)){value=Math.Min(10,value+1);g.save();}
 }
 void Settings(){
  Heading("Settings","Adjust your controls and display.");
  Box(704,187,494,364,dark,.96f);
  Text("Graphics",731,208,35,gold);
  for(int i=0;i<3;i++)if(Button(new[]{"Laptop     /     720p","Balanced     /     1080p","Ultra     /     4K"}[i],270+i*62,quality==i,731,439,51,23)){
   quality=i;SetQuality(i);g.save();
  }
  if(Button("Control hints    /    "+(hints?"On":"Off"),469,false,731,439,49,22)){hints=!hints;g.save();}
  Adjust("Volume",234,ref g.volume,0);
  Adjust("Look speed",299,ref g.sensitivity,1);
  if(Button("Sound     /     "+(muted?"Muted":"On"),368)){muted=!muted;g.save();}
  if(Button("Map hints     /     "+(g.guide?"On":"Off"),432)){g.guide=!g.guide;g.save();}
  if(Button("Camera shake     /     "+(g.calm?"Reduced":"Normal"),496)){g.calm=!g.calm;g.save();}
  Back();
 }
 void Credits(){
  Heading("Credits","The Hunter     /     Kala Wildlands");
  Label("Engine","Unity 6",250);
  Label("Animated deer","Quaternius",304);
  Label("Steps and impacts","Kenney",358);
  Label("Bebas Neue","Dharma Type",412);
  Text("See Credits.txt in the project for sources",80,482,23,sage);
  Text("and asset licenses.",80,514,23,sage);
  Back();
 }
 void Journal(){
  Heading("Field journal","Level "+g.Level+"     /     "+g.kills+" kills     /     "+g.coins+" coins");
  for(int n=0;n<3;n++)if(Button(new[]{"Badges","Story","Records"}[n],223,book==n,78+n*153,144,42,19)){ClearOffer();book=n;}
  if(book==0){
   for(int i=0;i<6;i++){
    int x=78+i%2*231,y=280+i/2*92,m=Marks[i];bool got=(g.badges&(1<<i))!=0,ready=g.kills>=m;
    Box(x,y,219,84,ready?panel:dark,.97f);
    Artwork(5+i,x+5,y+9);
    Text(m+" kills",x+72,y+7,22,ready?gold:white);
    Text(got?"Claimed":ready?"Claim +"+g.BadgeReward(i):g.kills+" / "+m,x+72,y+36,19,ready?mint:sage);
    Bar(x+73,y+65,130,5,(float)g.kills/m,got?mint:gold);
    if(click&&Inside(x,y,219,84)){click=false;g.ClaimBadge(i);}
   }
   Text("Select a completed badge to collect coins.",80,559,19,sage);
  }else if(book==1){
   Text("After the flood, three camps have lost contact.",80,277,21,white);
   for(int i=0;i<3;i++){
    int y=311+i*77;
    Text("0"+(i+1)+"    "+Maps[i]+"    /    "+(g.chapter>=new[]{8,11,14}[i]?"Complete":"Story mission"),80,y,22,gold);
    Text(new[]{"Follow the herds to find the missing trail.","Cross the mist to reach the stranded scouts.","Supply the last camp before the cold sets in."}[i],80,y+29,20,white);
   }
   Text(g.finished?"Ending    /    "+g.Ending:"Story   /   "+g.Objective,80,553,20,mint);
  }else{
   Label("Trophies",g.totalTrophies.ToString(),280,gold);
   Label("Best hunt",g.best+" coins",322,gold);
   if(g.tracker)Text("Trail memory active    /    40 second tracks",80,370,22,mint);
   else if(Button("Longer tracks    /    300 coins",365,g.coins>=300,78,450,46,22))Offer("Trail memory",300,"Keep tracks visible for 40 seconds.",()=>g.Purchase());
   for(int i=0;i<3;i++)Label(Maps[i],g.records[i]+" points",429+i*42);
  }
  Back(596);
 }
 void End(bool pause){
  if(pause){
   Heading("Paused",g.Place+"     /     "+(g.trip?"One night out":g.Mode)+"     /     "+Clock);
   Label("Animals hunted",g.Endless?g.score+"   Best "+g.endlessBest:g.score+" / "+g.Quota,240);
   Label("Round score",g.points+" points",285);
   Label("Hunter",g.HeroName,330,gold);
   if(Pair("Resume",405,false,true))g.page=Page.Play;
   if(Pair("Change hunter",405,true))g.Cycle();
   if(Pair("Home",470))g.Home();
   if(Pair("Settings",470,true))Visit(Page.Settings,Page.Pause);
   if(g.Campaign){if(Pair("Checkpoint",535))g.Proceed();}else if(Pair("Change map",535))Visit(Page.Maps,Page.Pause);
   if(Pair("Controls",535,true))Visit(Page.Controls,Page.Pause);
   if(Button("B    /    Inventory     "+g.coins+" coins",598,true,78,450,46,24))ShopOpen();
   return;
  }
  bool won=g.page==Page.Won;
  Heading(won?"Level complete":g.trip&&g.leg==6?"Too late":"Hunt over",g.Place+"    /    "+(g.trip?"One night out":g.Mode)+"    /    "+Clock);
  Label("Animals hunted",g.Endless?g.score+"   Best "+g.endlessBest:g.score+" / "+g.Quota,217);
  Label("Keepers defeated",g.keepers.ToString(),259);
  Label("Score",g.points+" points",301,gold);
  Label("Rewards","+"+g.earned+" coins",343,gold);
  if(won&&g.skin==1){
   Box(635,566,596,85,dark,.94f);
   Text("Sheru Bhai",656,575,21,gold);
   Text("Billion, trillion, shrillin, zrllin dollar... Level done!",656,605,23,white);
  }
  if(g.Campaign){
   Text(won?"Checkpoint saved":g.trip&&g.leg==6?"Hamza needed help sooner. Try again.":"Try again from the last checkpoint",80,402,27,gold);
   Text(g.Line,80,448,20,white);
   if(Button(won?"Continue story":"Retry mission",506,true))g.Proceed();
   if(Button("Main menu",575))g.Home();
   return;
  }
  if(Pair(won?"Play again":"Retry",403,false,!won))g.Start(g.mode);
  if(Pair(won?"Continue":"Level select",403,true,won)){
   if(won&&g.map<2&&g.Has(true,g.map+1))g.ChangeMap(g.map+1);else Visit(Page.Maps);
  }
  if(Pair("Home",469))g.Home();
  if(Pair("Field journal",469,true))Visit(Page.Journal,g.page);
  if(won){
   Text("Level "+g.Level+"   /   "+new[]{"The herd reveals a path to Mist River.","The scouts light a beacon for Ember Camp.","The last camp has supplies for winter."}[g.map],81,602,20,gold);
   if(g.Level>=2&&g.Level<=10)Text(Names[g.Level+1]+" is now available in the crew roster.",81,632,19,mint);
  }
  Text(g.clean+" clean hunts     /     "+g.trophies+" trophies",81,560,25,sage);
 }
 string Direction(float a)=>Compass[((int)Round(a*4/PI)%8+8)%8];
 void Plot(V pos,float size,int col,float alpha=1){
  Box(578+pos.X*7.25f-size*.5f,360-pos.Z*7.25f-size*.5f,size,size,col,alpha);
 }
 void Map(){
  Box(0,0,1280,720,dark,.64f);Box(208,48,868,618,dark,.98f);
  Box(208,48,868,4,gold);
  Text(g.MapName+"     /     Field map",239,66,32,white);
  Text("N   ^",859,74,22,gold);
  Box(239,118,656,485,0x204436);Box(239,118,26,485,0x347f84);
  for(int i=1;i<9;i++)Box(266+i*69,118,1,485,sage,.14f);
  for(int i=1;i<7;i++)Box(266,118+i*69,629,1,sage,.14f);
  foreach(var o in g.props)Plot(o.p,o.kind==3?19:7,o.kind==3?0xf5aa63:0x608569,.63f);
  foreach(var t in g.tracks)Plot(t.p,5,gold,Limit(1-t.age/25f,.28f,.95f));
  foreach(var a in g.actors){
   if(a.hp<=0){if(a.type!=3&&!a.claimed)Plot(a.p,10,mint);continue;}
   if(!g.guide||(a.p-g.hero.p).Length()>18)continue;
   if(a.type==3)Plot(a.p,10,red);
   else{
    for(int i=-4;i<=4;i++)Plot(Bound(a.p+Forward(a.yaw+i*.3f)*6),3,gold,.55f);
    Plot(a.p,11,gold);
   }
  }
  for(int i=1;i<=7;i++)Plot(Bound(g.hero.p+Forward(g.yaw)*i*.75f),4,white);
  for(int i=1;i<10;i++)Plot(Bound(g.hero.p+Forward(g.wind)*i*1.7f),4,0x82dfea);
  Plot(g.hero.p,18,dark);Plot(g.hero.p,12,white);
  Text("You",919,125,24,white);
  Text("Wind   "+Direction(g.wind),919,170,22,0x82dfea);
  if(g.TaskOnly)Plot(g.mission,17,0xffdb41);
  Text("Tracks",919,215,22,gold);
  Text("Trophy",919,260,22,mint);
  Text("Camp",919,305,22,0xf5aa63);
  if(g.guide){Text("Keeper",919,350,22,red);Text("Prey + view",919,395,22,gold);}
  Text("TAB   Close map",239,619,22,gold);Text("Facing    "+Direction(g.yaw),531,619,22,white);
 }
 public void ShopOpen(){ClearOffer();campShop=g.page==Page.Menu;g.showMap=false;g.shopMessage="";g.page=Page.Shop;}
 void Shop(){
  Heading("Inventory",g.coins+" coins    /    "+g.Gear+" equipped");
  if(Button("5 reserve arrows    /    60 coins",226)){if(Math.Max(12,g.arrows)+g.spares>19){ClearOffer();g.shopMessage="Pack full";}else Offer("5 reserve arrows",60,"Unused reserves carry over between hunts.",()=>g.Buy(0));}
  Text("Reserve   "+g.spares,80,280,19,sage);
  if(Button(stock==0?"Next   /   5 + 6":"Back   /   3 + 4",275,false,310,218,27,18)){ClearOffer();stock=1-stock;}
  for(int id=1;id<=2;id++){
   int idx=id-1+stock*2,bit=1<<idx;int x=78+(id-1)*231;
   bool over=Inside(x,304,219,164);
   Box(x,304,219,164,over?panel:dark,.98f);
   Box(x,304,219,3,id==1?gold:0x74edff);
   Artwork(idx+1,x+10,307);
   string name=new[]{"3    Sunflare","4    Frostwing","5    Orchid","6    Aurora"}[idx];
   string badge=(g.owned&bit)==0?"View   "+new[]{350,700,950,1350}[idx]+" coins":g.gun==bit?"Equipped":"Owned";
   Text(name,x+13,385,23,white);
   Text(new[]{"High pressure","Low pressure","Quiet pulse","Less stamina"}[idx],x+13,411,16,sage);
   Box(x,433,219,35,over||g.gun==bit?gold:panel);
   Text(badge,x+13,436,22,over||g.gun==bit?dark:gold);
   if(click&&over){
    click=false;
    Offer(new[]{"Sunflare","Frostwing","Orchid","Aurora"}[idx],(g.owned&bit)!=0?0:new[]{350,700,950,1350}[idx],
     new[]{"Solar pulse    /    High herd pressure","Frost pulse    /    Low herd pressure","Quiet pulse    /    Minimal disturbance","Aurora pulse    /    Reduced stamina cost"}[idx],()=>g.Buy(bit),idx+1);
   }
  }
  if(campShop){
   if(Pair("Hunters",520))Visit(Page.Heroes);
   if(Pair("Maps",520,true))Visit(Page.Maps);
  }
  Text(g.shopMessage==""?"Pulse guns spend stamina instead of arrows.":g.shopMessage,80,campShop?477:522,20,gold);
  if(Pair(campShop?"Play":"Resume",585,false,true)){if(campShop)Visit(Page.Modes);else g.page=Page.Play;}
  if(Pair("Back",585,true))Escape();
 }
 void Mini(){
  Box(995,191,259,232,dark,.92f);Box(1005,202,239,181,0x295341);
  Box(1005,202,17,181,0x32848d);
  for(int j=1;j<5;j++)Box(1022+44*j,202,1,181,white,.12f);
  for(int j=1;j<4;j++)Box(1022,202+45*j,222,1,white,.12f);
  void Dot(V v,int size,int c)=>Box(1133+v.X*2.53f-size*.5f,292-v.Z*2.65f-size*.5f,size,size,c);
  foreach(var o in g.props)Dot(o.p,o.kind==3?8:3,o.kind==3?0xff9454:0x537951);
  foreach(var t in g.tracks)Dot(t.p,2,0xe6b969);
  foreach(var a in g.actors){
   if(a.hp<=0){if(!a.claimed&&a.type!=3)Dot(a.p,7,mint);continue;}
   if(g.guide){Dot(a.p,10,dark);Dot(a.p,7,a.type==3?red:gold);}
  }
  for(int i=1;i<=6;i++)Dot(g.hero.p+Forward(g.yaw)*i,3,white);
  if(g.TaskOnly)Dot(g.mission,14,0xffdb41);
  Dot(g.hero.p,13,dark);Dot(g.hero.p,9,white);
  Text("N",1222,206,18,white);Text("Prey",1008,390,19,gold);Text("Keepers",1063,390,19,red);Text("Tab   Map",1171,390,19,white);
  if(click&&Inside(995,191,259,232)){g.showMap=true;click=false;}
 }
 void HUD(){
  if(g.Choice){
   Box(228,445,824,233,dark,.98f);Box(228,445,824,5,gold);
   Text(g.Speaker+"    /    The choice is yours",261,461,31,gold);
   Text(g.Line,261,515,22,white);
   if(Button(g.chapter==10?"G    Fund the second boat":"G    Build a shelter",567,true,260,366,57,22))g.Share();
   else if(Button(g.chapter==10?"E    Keep 500 coins":"E    Keep 700 coins",567,false,646,374,57,22))Use();
   Text("Choose where your pay goes. Your decision changes the ending.",261,637,18,sage);
   return;
  }
  if(g.Feasting||g.trip&&g.Talking){
   // One Night Out talks play like subtitles and move on by themselves.
   string said=g.Feasting?g.FeastLine:g.Line;
   int cut=said.IndexOf(": ");
   string who=cut>0?said.Substring(0,cut):g.Speaker,words=cut>0?said.Substring(cut+2):said;
   float done=g.Feasting?1-g.feast/g.SceneTime:Limit(g.chat/ChatTime,0,1);
   if(g.Sleeping){
    float late=1-g.feast/SleepTime;
    Box(0,0,1280,720,0x03050b,.25f+.45f*late+.3f*Limit((late-.8f)*5,0,1));
    for(int z=0;z<3;z++){float u=(g.time*.35f+z*.33f)%1;Text("z",520+z*26+u*30,250-u*90-z*14,20+z*8,white);}
   }
   Box(240,548,800,128,dark,.9f);Box(240,548,6,128,gold);
   Text(who,272,560,27,gold);
   Text(words,272,600,24,white);
   if(!g.Feasting&&g.Detail!="")Text(g.Detail,800,566,19,mint);
   Bar(240,672,800*done,4,1,gold);
   Text(g.Sleeping?"Night in the tent    /    E   Skip":g.Feasting?"Barbecue night    /    E   Skip":"E   Skip",g.Feasting?815:955,640,16,sage);
   if(g.Feasting&&g.noticeTime>0&&!string.IsNullOrWhiteSpace(g.notice)){Box(368,480,571,49,dark,.94f);Text(g.notice,389,490,22,mint);}
   return;
  }
  if(g.Talking){
   Box(254,474,772,197,dark,.97f);
   Box(254,474,6,197,gold);
   Text(g.Speaker,286,489,32,gold);
   Text("Meat   "+g.meat+"     /     "+g.coins+" coins",762,500,21,sage);
   Text(g.Line,286,536,26,white);
   if(item!="Trail boots")Text(g.Detail,286,601,22,mint);
   if(item=="Trail boots"){
    BuyButton(286,590,259);
    Text("Reduces sprint drain by one third",606,600,21,mint);
   }else if(Button(g.chapter==7&&!g.boots?"E    Preview trail boots":"E    "+g.Objective,590,true,606,387,54,22))Use();
   Text("Move away to leave    /    Click or press E    /    P   Pause",286,644,16,sage);
   return;
  }
  if(g.trip&&(g.OnCampus||g.Driving)){
   bool brief=g.stepClock<7;
   Box(28,24,640,brief?106:62,dark,.94f);Box(28,24,5,brief?106:62,gold);
   Text(g.Place+"    /    "+g.Objective,46,35,27,gold);
   if(brief)Text(g.Line,46,79,20,white);
   Box(325,631,630,57,dark,.95f);
   string tip=g.Driving?"E    Skip the drive":g.Distance<=2?g.Objective:
    "WASD   Walk    /    Shift   Run    /    "+Direction(Bearing(g.mission-g.hero.p))+"   "+(int)Math.Ceiling(g.Distance)+" m to the gold marker";
   Text(tip,346,646,g.Driving||g.Distance<=2?22:19,gold);
   if(g.Driving){
    Bar(325,624,630*Limit(g.ride/RideTime,0,1),5,1,gold);
    string said=g.DriveLine;int cut=said.IndexOf(": ");
    Box(240,520,800,90,dark,.86f);Box(240,520,6,90,gold);
    Text(said.Substring(0,cut),272,530,24,gold);
    Text(said.Substring(cut+2),272,566,22,white);
   }
   if(!g.Driving&&g.noticeTime>0&&!string.IsNullOrWhiteSpace(g.notice)){Box(368,566,571,49,dark,.94f);Text(g.notice,389,576,22,mint);}
   if(Button("Pause",26,false,1095,151,49,22))g.page=Page.Pause;
   return;
  }
  if(g.Cabin){
   Box(28,24,626,106,dark,.94f);
   Text("Home    /    "+g.Objective,46,35,29,gold);
   Text(g.Line,46,79,20,white);
   Box(325,631,630,57,dark,.95f);
   Text(g.Distance<=2?"E     /     "+g.Objective:"WASD or arrows    /    Walk to the gold marker    /    P pauses",346,646,22,gold);
   if(Button("Pause",26,false,1095,151,49,22))g.page=Page.Pause;
   return;
  }
  if(g.showMap){Map();return;}
  if(g.Campaign){
   bool brief=!g.trip||g.stepClock<7;
   Box(26,149,471,brief?97:66,dark,.92f);
   Text((g.trip?g.leg+1:g.chapter).ToString("00")+"    "+g.Objective,42,158,23,gold);
   if(g.trip&&g.leg==6){Box(392,149,105,38,0xbd3f23);Text((int)Math.Ceiling(g.rescue)+" s",410,154,26,white);}
   if(brief)Text(g.Line,42,190,18,white);
   Box(26,249,471,41,dark,.94f);
   Text(g.Package+"    /    Meat "+g.meat+"    /    "+g.coins+" coins",42,257,20,mint);
   if(g.TaskOnly)Text(g.Distance<=2?(g.trip?"Talking...":"Press E to interact"):Direction(Bearing(g.mission-g.hero.p))+"   /   "+(int)Math.Ceiling(g.Distance)+" m to gold marker",42,brief?216:188,18,mint);
  }
  Mini();
  if(g.partner>=3){
   Box(995,484,259,36,dark,.92f);
   Text(Names[g.partner]+"  /  "+(g.protect<=0?"Guard ready":"Guard "+(int)Math.Ceiling(g.protect)+" s"),1007,490,19,mint);
  }
  Box(908,24,56,54,dark,.96f);Box(925,39,6,23,gold);Box(939,39,6,23,gold);
  Text("P   Pause",906,81,18,white);
  if(click&&Inside(906,24,61,79)){g.page=Page.Pause;click=false;return;}
  if(Button("B    Shop    /    "+g.coins+" coins",433,false,995,259,44,22))ShopOpen();
  if(g.canCollect){Box(508,525,264,44,dark,.9f);Text("E    Collect trophy",551,532,24,mint);}
  if(g.flash>0)Box(0,0,1280,720,red,g.flash*.55f);
  Box(26,24,288,105,dark,.92f);
  Text("Health",42,36,21,white);Text(g.hero.hp.ToString(),255,36,21,white);
  Text("Stamina",42,66,21,white);Text(((int)Max(0,g.stamina)).ToString(),255,66,21,white);
  Bar(121,44,123,11,g.hero.hp*.01f,red);Bar(121,74,123,11,g.stamina*.01f,gold);
  Text(g.covered?"In cover":"Exposed",42,97,19,g.covered?mint:white);
  Text("Wind   "+Direction(g.wind),154,97,19,mint);
  int alert=g.suspicion<35?mint:g.suspicion<70?gold:red;
  Box(513,24,254,62,dark,.92f);Text("Suspicion",531,32,22,white);
  Text(g.suspicion<35?"Low":g.suspicion<70?"Rising":"High",684,32,22,alert);
  Bar(531,65,218,7,g.suspicion*.01f,alert);
  Box(976,24,278,105,dark,.92f);
  Text(g.Place+"   /   "+(g.trip?"Shikar":g.Mode),992,33,21,white);Text(Clock,1188,33,20,sage);
  Text(g.TaskOnly?g.Distance<=2?"Press E":"Find the marker":g.Progress,992,58,26,gold);
  Text(g.points+" pts     /     +"+g.earned+" coins",992,97,19,white);
  if(g.actors.Exists(a=>a.hp>0&&a.wind>0)){
   Box(513,99,254,43,0xbd3f23);Text("Danger    /    Dodge",555,105,26,white);
  }
  if(g.pressure>.15f){Box(979,132,275,32,dark,.9f);Text("Herd pressure",992,136,19,sage);Bar(1118,144,119,7,g.pressure,red);}
  if(g.rewardTime>0){
   Box(461,158,358,52,dark,.95f);
   Text("+"+g.bonus+" coins    /    "+g.Quality+(g.heal>0?"   +"+g.heal+" hp":""),480,169,24,gold);
  }
  Box(953,625,301,70,dark,.91f);
  Text(g.Gear,969,634,23,white);Text("Arrows    "+(g.arrows+g.spares),1123,634,23,gold);
  Text("1 - 6    Gear",969,664,19,sage);
  Text("Focus",1123,664,19,g.ready?mint:sage);
  Bar(1175,671,63,8,g.steady,mint);
  if(g.noticeTime>0&&!string.IsNullOrWhiteSpace(g.notice)){
   Box(368,637,571,49,dark,.94f);Text(g.notice,389,647,g.notice.Length>44?19:23,gold);
  }else if(hints){
   Box(368,637,571,49,dark,.94f);
   Text("WASD / Arrows   Move     Shift   Run     F   Attack     E   Use     Alt   Cursor",386,650,20,gold);
  }
  if(g.page==Page.Fallen)Box(0,0,1280,720,dark,g.hero.dead*.35f);
 }
 public void UI(){
  if(Confirming){Prompt();return;}
  if(item!=""&&(g.page!=originPage||(item=="Trail boots"&&!g.Talking)))ClearOffer();
  if(Playing||g.page==Page.Fallen){HUD();return;}
  Box(-1300,-800,1852,2320,dark,.94f);
  Fade();
  Box(79,53,44,4,gold);Text("K A L A     /     W I L D L A N D S",140,41,20,gold);
  switch(g.page){
   case Page.Finale when g.trip:
    Heading("One night out","Campus to camp    /    Story complete");
    for(int i=0;i<3;i++)Text(TripMemories[i],80,244+40*i,20,white);
    Text("Back at COMSATS Wah. The day is over, and the story ends here.",80,372,20,gold);
    Box(675,506,551,163,dark,.97f);
    Text("From your journal",701,528,25,gold);
    Text(TripMemories[3],701,580,20,white);
    Text("First finish awards 1,500 coins",80,416,21,mint);
    if(Button("Return to menu",484,true))g.Home();
    if(Button("Replay the night",554))g.ContinueTrip();
    break;
   case Page.Finale:
    Heading(g.Ending,"After the flood    /    Campaign complete");
    Box(675,506,551,163,dark,.97f);
    Text("From your journal",701,528,25,gold);
    Text(g.Lesson,701,580,20,white);
    Text(g.Ferry,80,244,20,white);
    Text(g.Shelter,80,284,20,white);
    Text("Bram: Come in. Your father kept this table for us.",80,324,20,white);
    Text("Valley restored    /    First finish awards 1,000 coins",80,390,21,gold);
    if(Button("Return to menu",484,true))g.Home();
    if(Button("Start endless",554))g.Start(5);
    break;
   case Page.Menu:Home();break;
   case Page.Shop:Shop();break;case Page.Heroes:Roster();break;
   case Page.Modes:Choices(false);break;
   case Page.Maps:Choices(true);break;
   case Page.Controls:Controls();break;
   case Page.Settings:Settings();break;
   case Page.Credits:Credits();break;
   case Page.Journal:Journal();break;
   case Page.Confirm:Confirm();break;
   default:End(g.page==Page.Pause);break;
  }
  Box(79,661,446,1,sage,.32f);
  Text(muted||g.volume==0?"M    /    Sound off":"M    /    Sound on",79,673,19,sage);
  Text("Wallet     "+g.coins,323,673,19,gold);
  Preview();
 }
}
}



