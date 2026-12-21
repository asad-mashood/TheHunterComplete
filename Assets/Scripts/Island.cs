using System;
using System.Collections.Generic;
using System.IO;
using V=System.Numerics.Vector3;
using static System.MathF;
using static Canopy.Hunt;
namespace Canopy {
public class Shape {
 public List<V> pts=new List<V>();
 public List<int> colors=new List<int>();
 public V origin;public float angle;
 // Triangles drawn while emit is on carry this flag; the shader shows them unlit (windows, lamps, fire).
 public const int Glow=0x1000000;
 public bool emit;
 public static int Tint(int c,float t)=>((int)Min(255,((c>>16)&255)*t)<<16)|((int)Min(255,((c>>8)&255)*t)<<8)|(int)Min(255,(c&255)*t);
 public static V Rot(V p,float a)=>new V(p.X*Cos(a)+p.Z*Sin(a),p.Y,p.Z*Cos(a)-p.X*Sin(a));
 public V At(V p)=>origin+Rot(p,angle);
 public void Timber(float x,float y,float z,float w,float h,float d,int c){
  V o=new V(x-w/2,y-h/2,z-d/2),u=V.UnitX*w,v=Y(h),f=V.UnitZ*d;
  void Face(V a,V b,V e){Tri(a,a+b,a+b+e,c);Tri(a,a+b+e,a+e,c);}
  Face(o,u,v);Face(o+f,v,u);Face(o,v,f);Face(o+u,f,v);Face(o,f,u);Face(o+v,u,f);
 }
 public void Tri(V a,V b,V c,int color,bool lit=true){
  a=At(a);b=At(b);c=At(c);
  if(emit)color=(color&0xffffff)|Glow;
  else if(lit){
   var n=V.Cross(c-a,b-a);float len=n.Length();
   if(len>.00001f)color=Tint(color,.68f+.43f*Abs(V.Dot(n/len,new V(-.46f,.82f,.34f))));
  }
  pts.Add(a);pts.Add(b);pts.Add(c);colors.Add(color);colors.Add(color);colors.Add(color);
 }
 public static V Y(float y)=>V.UnitY*y;
 public void Tube(V a,V b,float r,float end,int col,int sides=6){
  V axis=b-a;if(axis.Length()<.0001f)return;
  V u=V.Normalize(V.Cross(axis,Abs(axis.Y)>.9f*axis.Length()?V.UnitX:V.UnitY)),v=V.Normalize(V.Cross(u,axis));
  V last=u;
  for(int i=1;i<=sides;i++){
   float t=2*PI*i/sides;V q=u*Cos(t)+v*Sin(t);
   Tri(a+last*r,b+last*end,a+q*r,col);
   if(end>0){Tri(b+last*end,b+q*end,a+q*r,col);Tri(b,b+q*end,b+last*end,col);}
   Tri(a,a+last*r,a+q*r,col);last=q;
  }
 }
 public void Oval(V p,float x,float y,float z,int col,int n=10){
  int rows=n/2+1;
  V Point(int row,float a){
   float b=PI*(row/(float)rows-.5f);
   return p+new V(x*Sin(a)*Cos(b),y*Sin(b),z*Cos(a)*Cos(b));
  }
  for(int row=0;row<rows;row++){
   V lo=Point(row,0),hi=Point(row+1,0);
   for(int i=1;i<=n;i++){
    float a=2*PI*i/n;
    V l=Point(row,a),h=Point(row+1,a);
    if(row>0)Tri(l,lo,hi,col);
    if(row<rows-1)Tri(l,hi,h,col);
    lo=l;hi=h;
   }
  }
 }
 public void Gem(V p,float x,float y,float z,int col,int n=7){
  V last=P(0,z);
  for(int i=1;i<=n;i++){
   float t=i*2*PI/n;V q=P(Sin(t)*x,Cos(t)*z);
   Tri(p+q,p+last,p+Y(y),col);Tri(p+last,p+q,p-Y(y),Tint(col,.84f));last=q;
  }
 }
 public void Shade(V p,float r,int col=0x45582b){
  for(int i=0;i<10;i++)Tri(p,p+Forward(i*.628319f)*r,p+Forward((i+1)*.628319f)*r,col,false);
 }
 public void Clear(){pts.Clear();colors.Clear();angle=0;origin=V.Zero;}
}
public class Island:Shape {
 Random rng=new Random(481);
 float R(float a,float b)=>a+(b-a)*(float)rng.NextDouble();
 public List<int> cuts=new List<int>();
 public Island(Hunt game){
  for(int x=-44;x<58;x+=2)for(int z=-48;z<48;z+=2){
   V p=P(x,z),a=P(2,0),b=P(0,2);
   float path=Abs(x+12-.7f*z+1.6f*Sin(.3f*z));
   int c=x< -42?0xe2be79:(p-P(30,-13)).Length()<12?0xb39353:path<1.9f&&z<12?0xb5a457:
    (p-P(-5,8)).Length()<11?0x96b848:0x77983f;
   c=Tint(c,R(.94f,1.05f));Tri(p,p+a,p+b,c,false);Tri(p+a,p+b,p+a+b,Tint(c,R(.96f,1.05f)),false);
  }
  Tri(P(-62,-56),P(-44,-56),P(-62,56),0x339b98,false);Tri(P(-44,56),P(-44,-56),P(-62,56),0x339b98,false);
  for(int i=0;i<190;i++){V p=P(R(-59,-44),R(-42,42))+Y(.02f);Tri(p,p+P(.12f,2),p+P(-.12f,3),0x85cdc0,false);}
  for(int i=0;i<80;i++){
   V p=Forward(i*.07854f)*R(84,103);Gem(p-Y(3),R(11,25),R(14,39),R(11,24),i%2==0?0x3c7563:0x588568);
  }
  for(int j=-48;j<48;j+=2){
   V b=P(-62,j);
   Gem(b,3.3f,1.3f,3.2f,0x427642);
   Gem(b+P(1.9f,.42f),1.38f,.69f,1.15f,0x71806a);
   if(j%4==0)Fern(b+P(2,0)+Y(.4f),1.48f);
   if(j%6==0)Gem(P(-44.4f,j),.72f,.46f,.86f,0x967953);
  }
  foreach(var o in game.props){
   cuts.Add(pts.Count);
   V p=o.p;
   if(o.kind==0){Tree(p);}
   if(o.kind==1){Gem(p+Y(.28f),1,.63f,.92f,0x888675);Gem(p+Y(.69f),.78f,.25f,.6f,0x7c933f);}
   if(o.kind==2){V a=p+Y(.38f);Tube(a-P(1.48f,0),a+P(1.48f,0),.44f,.4f,0x754528,8);Tube(a-P(1.5f,0),a-P(1.48f,0),.33f,.33f,0xeab87b);Tube(a,a+new V(.4f,.55f,.25f),.17f,.1f,0x744126);}
   if(o.kind==3){
    Tube(p,p+Y(2.55f),2,2,0xbe7841,10);
    Tube(p+Y(2.15f),p+Y(4.8f),3,.16f,0xf5b443,12);
    Tube(p+Y(3),p+Y(4.95f),2.28f,.18f,0xc98237,12);
    for(int j=0;j<36;j++){
     V f=Forward(j*PI/18);
     Tube(p+Y(2.10f+.1f*Sin(j*3.2f))+f*2.92f,p+Y(3.14f)+f*1.93f,.126f,.08f,j%2==0?0xe5a13b:0xc68831,4);
    }
    Tube(p+Y(4.88f),p+Y(5.75f),.058f,.048f,0x613121);
    Tri(p+Y(5.74f),p+Y(5.18f),p+Y(5.54f)+P(.92f,.52f),0xfd5122);
    Tube(p+P(0,1.92f),p+P(0,1.92f)+Y(1.92f),.62f,.6f,0x38261d,4);
    for(int j=0;j<10;j++){V a=p+Forward(j*.62832f)*2;Tube(a,a+Y(2.3f),.09f,.09f,0x573021);}
   }
  }
  cuts.Add(pts.Count);
  for(int i=0;i<105;i++)Tree(i%3==0?P(i%2==0?-60:46,R(-39,39)):P(R(-45,46),i%2==0?-36:36));
  for(int i=0;i<7100;i++){
   V p=P(R(-43,44),R(-34,34));
   if(Abs(p.X+12-p.Z*.7f)<2||(p-P(30,-13)).Length()<10)continue;
   float size=R(.10f,.43f);
   if(i%17==0)Fern(p,R(.44f,1.18f));
   if(i%8==0)Gem(p,.21f,.12f,.17f,0x918875,5);
   for(int j=0;j<5;j++){
    V f=Forward(j*1.25664f),s=P(f.Z,-f.X)*size*.18f;
    Tri(p-s,p+s,p+(f*R(.3f,1.1f)+Y(R(.55f,1.4f)))*size,j%2==0?0xa7c83c:0x50802c);
   }
   if(i%25==0)Gem(p+Y(size),.11f,.19f,.11f,i%50==0?0xff7339:0xffdc59,4);
  }
 }
 void Fern(V p,float size){
  for(int k=0;k<9;k++){
   V d=Forward(k*2.4f),s=P(d.Z,-d.X)*size*.16f;
   V m=p+(d*.53f+Y(.65f+Sin(k)*.16f))*size,b=m+Y(.13f*size),tip=m+(d*.56f-Y(.13f))*size;
   int col=k%3==0?0x75bd49:0x329759;
   Tri(p,m+s,b,col);Tri(m+s,tip,b,col);
   Tri(p,m-s,b,Tint(col,.74f));Tri(m-s,tip,b,Tint(col,.74f));
  }
 }
 void Tree(V p){
  float h=R(5.6f,10);V top=p+Y(h)+P(R(-1,1),R(-1,1));
  Tube(p,top,.5f,.19f,0x68412f,8);
  if(p.X> -43&&p.X<43&&p.Z> -33&&p.Z<33)Fern(p,.94f);
  if(h<7.1f){
   for(int j=0;j<11;j++){
    V f=Forward(j*2.4f),side=P(f.Z,-f.X);
    V prev=top;
    for(int k=1;k<=7;k++){
     float t=k/7f;
     V m=top+f*3.4f*t+Y(1.24f*Sin(t*3.6f)-t*t*.83f+Sin(j)*t*.62f);
     V s=side*(.09f+.51f*Sin(t*3.14f));
     V edge=m+f*.27f-Y(.26f);
     Tri(prev,m,edge+s,0x579b37);Tri(prev,m,edge-s,0x397d3a);
     Tri(prev,edge+s,prev+s*.64f-Y(.18f),0x46852f);Tri(prev,edge-s,prev-s*.64f-Y(.18f),0x316737);
     prev=m;
    }
   }
   return;
  }
  for(int j=0;j<4;j++){
   V d=Forward(j*1.57f+R(-.3f,.3f));
   Tube(p+d*1.38f,p+Y(1.48f),.17f,.33f,0x61412b,4);
   V b=top+d*1.9f-Y(R(0,1.6f));
   Tube(top-Y(2.9f),b,.23f,.13f,0x70402b,4);
   Gem(b,2.55f,1.68f,2.6f,j%2==0?0x3b8333:0x216144);
   V l=p+d*.45f+Y(.04f),m=l+d*.92f+Y(.52f),s=P(d.Z,-d.X)*.19f;
   Tri(l,m+s,m-s,0x32763a);Tri(m+s,m-s,m+d*.9f-Y(.43f),0x65a536);
  }
  Gem(top+Y(.58f),3,2,3,0x69a439);
  if(h>8.1f)for(int j=0;j<3;j++){
   V a=top+Forward(j*2.45f)*1.73f;
   for(int k=0;k<9;k++){
    V b=a+P(.11f*Sin(k),.06f)-Y(.44f);
    Tube(a,b,.032f,.035f,0x335334,3);Gem(b,.1f,.18f,.08f,0x589e37,4);a=b;
   }
  }
 }
}
public class Cast:Shape {
 V[][] frames=new V[56][];int[] palette;
 // Curved silhouettes, picked out in brass, stay readable from behind the character.
 void Crescent(V hand,float flex,int accent){
  V up=V.Normalize(new V(.42f-.22f*flex,1,.04f));
  V flank=V.Normalize(new V(.68f,-.26f,.83f));
  V heart=hand-flank*(.33f+.21f*flex);
  for(int sign=-1;sign<=1;sign+=2){
   V prev=hand;
   for(int i=1;i<=9;i++){
    float t=i/9f;
    V p=hand+up*((.81f-.07f*flex)*sign*t)-flank*(.34f*t*t+.045f*Sin(t*PI*2));
    float r=.052f-.027f*t;
    Tube(prev,p,r+.004f,r,i==1||i==6||i==9?0xffbd50:0x312f46,5);
    Tube(prev+flank*r,p+flank*r,.012f,.012f,accent,3);
    prev=p;
   }
   Gem(prev,.048f,.069f,.044f,0xffd377,5);
   Tube(prev,heart,.008f,.008f,0xffeec2,3);
  }
  Gem(hand+flank*.108f,.063f,.101f,.061f,accent,5);
 }
 void MoonShard(V hand,float swing,int accent){
  V axis=V.Normalize(new V(.65f-.82f*swing,.6f-.83f*swing,.61f+.35f*swing));
  V side=V.Normalize(V.Cross(axis,V.UnitX)),face=V.Cross(side,axis);
  V h=hand+axis*.13f;
  Gem(hand-axis*.14f,.057f,.056f,.06f,accent,5);
  Tube(h-side*.14f,h+side*.14f,.032f,.029f,0xffb846,5);
  V m=h+axis*.24f,tip=h+axis*.54f+side*.124f;
  for(int j=-1;j<=1;j+=2){
   V edge=m+side*(j*.092f),basePoint=h+side*(j*.055f);
   for(int k=-1;k<=1;k+=2){
    V ridge=m+face*(k*.042f);int c=j==k?0xe4ffff:0x6bb5cb;
    Tri(basePoint,h,ridge,c);Tri(basePoint,ridge,edge,c);Tri(edge,ridge,tip,c);
   }
  }
  if(swing>.1f){
   V prev=tip;
   for(int i=1;i<=6;i++){
    V next=hand+Rot(tip-hand,i*.16f);
    Tri(prev,next,V.Lerp(prev,hand,(7-i)*.021f*swing),0xffd785,false);
    prev=next;
   }
  }
 }
 static float Unit(float t)=>t-Floor(t);
 static float Near(float delta,float span)=>span*(Unit(delta/span+.5f)-.5f);
 // World space deterministic motion avoids allocating one object per particle.
 void Breeze(V center,V wind,float clock,bool showers){
  V cross=P(wind.Z,-wind.X);
  for(int i=0;i<62;i++){
   float phase=Unit(clock*(.11f+.022f*Sin(i))+i*.7548777f);
   float wave=clock*3+i*1.76f;
   float x=Near(phase*27-V.Dot(center,wind),27);
   float z=Near(12*Sin(i*73.11f)+.23f*Cos(wave)-V.Dot(center,cross),24);
   V pos=center+wind*x+cross*z+Y(.65f+2.8f*(1-phase)+.4f*Sin(wave));
   float s=Min(1,8*Min(phase,1-phase))*(.054f+.025f*Cos(i));
   V nose=wind*s*1.55f,wing=(cross*Cos(wave)+Y(Sin(wave)))*(.58f*s);
   int c=i%3==0?0xffbc44:i%3==1?0xacc34c:0xe4822f;
   Tri(pos-nose,pos+wing,pos+nose,c,false);
   Tri(pos-nose,pos-wing+Y(.025f),pos+nose,Tint(c,.76f),false);
  }
  if(!showers)return;
  for(int k=0;k<390;k++){
   float f=Unit(clock*1.66f+k*.722f);
   V p=center+P(Near(11*Sin(k*4.391f)-center.X,22),Near(11*Sin(k*3.17f)-center.Z,22))+Y((1-f)*7)+wind*f*1.8f;
   V tail=p+Y(.24f)-wind*.062f;
   Tri(p,tail-P(.009f,0),tail+P(.009f,0),0x92c4ce,false);
   Tri(p,tail-P(0,.008f),tail+P(0,.008f),0x92c4ce,false);
  }
 }
 void Relic(V p,float time){
  V center=p+Y(1.06f+.095f*Sin(time*3.3f));
  for(int j=0;j<6;j++){
   V a=center+Forward(time*1.8f+j*PI/3)*.158f;
   V b=center+Forward(time*1.8f+(j+1)*PI/3)*.158f;
   Tri(a,b,center+Y(.188f),j%2==0?0xffde79:0xfff3be,false);
   Tri(a,b,center-Y(.248f),j%2==0?0xff9f27:0xd57915,false);
   float phase=Unit(time*.72f+j/6f);
   V star=p+Forward(time+j*2.4f)*(.29f+.11f*phase)+Y(.42f+phase*1.09f);
   float scale=Sin(phase*PI)*.032f;
   Gem(star,scale,scale*1.7f,scale,0xffd868,4);
  }
 }
 void Hoofprints(V p,float yaw,float age,int type){
  V f=Forward(yaw),side=P(f.Z,-f.X);
  float k=(type==1?1:1.27f)*Limit((20-age)*.28f,0,1);
  int color=age<6?0xffcb62:age<13?0xce9443:0x9e7f55;
  for(int step=-1;step<=1;step+=2){
   V heel=p+Y(.042f)+(side*.095f+f*.16f)*step;
   for(int toe=-1;toe<=1;toe+=2){
    V left=heel+side*(.083f*k*toe);
    V right=heel+side*(.014f*k*toe);
    V tip=heel+(f*.162f+side*(.019f*toe))*k;
    V back=heel+(side*(.049f*toe)-f*.049f)*k;
    Tri(left,right,tip,color,false);
    Tri(left,right,back,Tint(color,.75f),false);
    if(type==2)Gem(back-f*.058f*k,.021f*k,.006f*k,.028f*k,color,4);
   }
  }
 }
 void FieldEffects(Hunt g){
  V wind=Forward(g.wind);
  Breeze(g.hero.p,wind,g.time,g.map==1);
  foreach(var track in g.tracks)
   if((track.p-g.hero.p).LengthSquared()<625)Hoofprints(track.p,track.yaw,track.age,track.type);
  foreach(var a in g.actors)
   if((a.type==1||a.type==2)&&a.hp<=0&&!a.claimed)Relic(a.p,g.time);
  if(g.shotTime>0){
   float t=Limit(1-g.shotTime/.27f,0,1);
   V from=g.shotFrom,to=g.shotTo;
   float end=Min(1,t*1.5f),begin=Max(0,end-.31f*(1-t));
   V head=V.Lerp(from,to,end)+Y(.76f*end*(1-end));
   V tail=V.Lerp(from,to,begin)+Y(.76f*begin*(1-begin));
   Tube(tail,head,.009f,.031f,0xffd94d,4);
   Gem(head,.046f,.046f,.046f,0xffffbc,4);
  }
  if(g.hit>0)for(int j=0;j<15;j++){
   float t=Limit(1-g.hit/.21f,0,1);
   V center=g.bow?g.shotTo:g.hero.p+Forward(g.yaw)*1.75f+Y(1.1f);
   V p=center+Forward(j*2.4f)*t*.62f+Y(t*Sin(j*1.84f)*.68f);
   float s=.047f*(1-t);
   Gem(p,s,s*1.85f,s,j%2==0?0xffc348:0xffffbc,3);
  }
  if(g.rewardTime>1.38f)for(int j=0;j<12;j++){
   float t=Limit((2.1f-g.rewardTime)/.72f,0,1);
   float s=.06f*(1-t);
   V spot=g.hero.p+Forward(j*2.4f+t)*(.45f+t*.57f)+Y(.4f+t*(2+Sin(j)*.48f)-.43f*t*t);
   Gem(spot,s,s*1.4f,s,0xffcf59,4);
  }
 }
 V[] mane;int[] ivory;
 readonly V[][] herd=new V[6][];
 readonly int[][] hides=new int[6][];
 public Cast(byte[] data){
  for(int k=1;k<=5;k++){
   string key=new[]{"","rabbit","goat","cow","cow","wolf"}[k];
#if UNITY_5_3_OR_NEWER
   var blob=UnityEngine.Resources.Load<UnityEngine.TextAsset>(key).bytes;
#else
   var blob=File.ReadAllBytes("../Assets/Resources/"+key+".bytes");
#endif
   using(var f=new BinaryReader(new MemoryStream(blob))){
    int count=blob.Length/16;herd[k]=new V[count];hides[k]=new int[count];
    for(int i=0;i<count;i++){
     V p=new V(f.ReadSingle(),f.ReadSingle(),f.ReadSingle());int color=f.ReadInt32();
     if(k==4){p.X*=1.22f;p.Y*=1.1f;color=Tint(0x544944,.51f+.49f*((color>>16)/255f));}
     herd[k][i]=p*(k==1?1.65f:1);hides[k][i]=color;
    }
   }
  }
#if UNITY_5_3_OR_NEWER
  var bytes=UnityEngine.Resources.Load<UnityEngine.TextAsset>("Savanna").bytes;
#else
  var bytes=File.ReadAllBytes("../Assets/Resources/Savanna.bytes");
#endif
  using(var src=new BinaryReader(new MemoryStream(bytes))){
   mane=new V[bytes.Length/16];ivory=new int[mane.Length];
   for(int i=0;i<mane.Length;i++){mane[i]=new V(src.ReadSingle(),src.ReadSingle(),src.ReadSingle());ivory[i]=src.ReadInt32();}
  }
  using(var f=new BinaryReader(new MemoryStream(data))){
   int n=f.ReadInt32();palette=new int[n];
   for(int i=0;i<n;i++){palette[i]=(f.ReadByte()<<16)|(f.ReadByte()<<8)|f.ReadByte();f.ReadByte();}
   for(int t=0;t<56;t++){
    frames[t]=new V[n];for(int i=0;i<n;i++)frames[t][i]=new V(f.ReadSingle(),f.ReadSingle(),f.ReadSingle());
   }
  }
 }
 void Lodge(Hunt g){
  origin=Y(25);
  Timber(0,6.73f,-4.1f,38,3.39f,1.02f,0x482f24);
  Timber(0,3.4f,5.56f,27,14,.31f,0x442e26);
  Timber(0,-.24f,-1,38,.26f,25,0x382623);
  Timber(0,5.17f,0,32,.24f,13,0x462b20);
  for(int q=-1;q<=1;q+=2){
   Timber(q*6.51f,2.49f,-1.73f,.4f,5.4f,16,0x634028);
   for(int j=0;j<5;j++){
    Timber(q*6.02f,2.51f,4.3f-j*2.6f,.36f,5.15f,.35f,0x53331e);
    Timber(q*6.044f,2.28f,3.56f-j*2.6f,.212f,.105f,2.76f,0xbb8c5c);
   }
   Timber(q*5.98f,.36f,-.28f,.24f,.72f,11,0x593824);
   Timber(0,4.79f,q*3.55f,12.5f,.43f,.29f,0x4b2e1b);
   for(int j=0;j<2;j++){
    var basePt=new V(q*5.41f,0,j*5-3.21f);
    Tube(basePt,basePt+Y(.64f),.26f,.4f,0xb65f34,9);
    for(int z=0;z<11;z++)Tube(basePt+Y(.51f),basePt+Y(1.52f+.32f*Sin(z))+Forward(z*2.41f)*.54f,.152f,0,z%2==0?0x458562:0x718c42);
   }
  }
  Timber(-5.26f,.31f,-.81f,1.44f,.56f,3.23f,0x653c24);
  Timber(-5.26f,.65f,-.81f,1.41f,.18f,3.14f,0xffdfa6);
  Timber(-5.26f,.804f,-1.24f,1.44f,.176f,2.34f,0x276662);
  Timber(-5.26f,.853f,.394f,1.13f,.23f,.55f,0xffefd0);
  for(int j=0;j<4;j++){
   Timber(5.62f,j*.79f+.14f,-.35f,.68f,.103f,3.01f,0xd39e5e);
   if(j<3)for(int i=0;i<12;i++){
    float t=.48f+.155f*Sin(i*37+j);
    Timber(5.64f,.19f+t*.5f+j*.79f,-1.61f+i*.217f,.49f,t,.18f,new[]{0x7b3123,0xce9544,0x335a51,0x69472a}[(i+j)%4]);
   }
  }
  for(int q=-1;q<=1;q+=2)Timber(5.62f,1.33f,-.35f+q*1.49f,.68f,2.6f,.18f,0x8c5a38);
  for(int j=0;j<27;j++)Timber(0,-.075f,-6.7f+j*.46f,13,.14f,.455f,j%2==0?0xaf7950:0xa56a45);
  for(int j=0;j<15;j++){
   Timber(0,.17f+j*.34f,5.3f,13,.33f,.3f,j%2==0?0x946142:0x875234);
   for(int q=-1;q<=1;q+=2)Timber(6.25f*q,.17f+j*.34f,-.4f,.34f,.334f,11.6f,0x795235);
  }
  for(int j=-3;j<=3;j++)Timber(j*2,.0f,5.06f,.19f,10,.26f,0x523421);
  Timber(0,1.6f,4.94f,2.4f,3.2f,.27f,0x382921);
  for(int i=-3;i<=3;i++)Timber(i*.29f,1.45f,4.75f,.277f,2.87f,.12f,0x25615a);
  for(int i=0;i<3;i++)Timber(0,.27f+1.14f*i,4.64f,2.09f,.108f,.1f,0xc09052);
  Oval(new V(.69f,1.23f,4.55f),.105f,.104f,.09f,0xffd453);
  Timber(0,.012f,-.4f,3.8f,.028f,7.9f,0x813731);
  for(int q=-1;q<=1;q+=2){
   Timber(q*1.72f,.032f,-.4f,.091f,.022f,7.78f,0xf4bc61);
   Timber(q*3.71f,2.94f,4.89f,2.76f,2.15f,.25f,0x3e3023);
   for(int u=-1;u<=1;u+=2)for(int v=-1;v<=1;v+=2)Timber(q*3.71f+.615f*u,2.94f+.478f*v,4.72f,1.14f,.864f,.082f,v>0?0xb9e7ed:0x72afa8);
   Timber(q*3.81f,.879f,3.17f,2.91f,.17f,1.3f,0xd19a5b);
   for(int j=-1;j<=1;j+=2)Timber(q*3.81f+j*1.22f,.432f,3.16f,.18f,.85f,1.12f,0x5d3725);
   Timber(q*1.49f,2.56f,4.61f,.28f,.49f,.28f,0xffdc87);
   for(int j=0;j<5;j++)Timber(q*1.51f,.045f,-3.6f+j*1.61f,.244f,.018f,.26f,0xe2a149);
  }
  Timber(-3.8f,1.37f,3.1f,1.45f,.82f,.62f,0x253836);
  for(int j=0;j<7;j++)Timber(-4.33f+j*.103f,1.38f,2.774f,.05f,.508f,.041f,0x9fa88d);
  Timber(-3.433f,1.54f,2.77f,.48f,.166f,.04f,0xffd077);
  Tube(new V(-4.4f,1.73f,3.14f),new V(-4.7f,2.68f,3.14f),.028f,.018f,0x191e21);
  Timber(3.8f,1.37f,3.09f,1.21f,.81f,.69f,0xb4312b);
  Timber(3.8f,1.37f,2.72f,.45f,.123f,.05f,0xfff4ce);Timber(3.8f,1.37f,2.71f,.123f,.45f,.05f,0xfff4ce);
  Timber(3.8f,1.818f,3.09f,.45f,.114f,.149f,0x342825);
  if(g.page==Page.Finale){
   Timber(2.71f,.86f,.42f,5.18f,.17f,1.46f,0xbd814a);
   for(int x=0;x<4;x++){
    float cx=.77f+1.26f*x;
    Timber(cx,.41f,.43f,.14f,.86f,1.25f,0x74452e);
    Tube(new V(cx,.953f,.15f),new V(cx,1.005f,.15f),.18f,.258f,0xe8d3a5,12);
    bool guest=x==0||x==3||x==1&&(g.aid&1)!=0||x==2&&(g.aid&2)!=0;
    if(guest){
     Oval(new V(cx,1.09f,.15f),.214f,.107f,.16f,0xd88439);
     Draw(g,new Actor(0,new V(cx,25,1.67f)){avatar=new[]{9,8,12,2}[x],yaw=PI});
     origin=Y(25);angle=0;
    }
    if(x<3){
     V basePt=new V(cx+.61f,.95f,.52f);
     Tube(basePt,basePt+Y(.25f),.054f,.054f,0xffedbd);
     Gem(basePt+Y(.33f),.048f,.124f,.048f,0xffb324);
    }
   }
   origin=V.Zero;return;
  }
  origin=V.Zero;Beacon(g);
 }
 void Marker(Hunt g){
  V p=g.mission;
  for(int i=0;i<24;i++)Tube(p+Forward(i*PI/12)*.76f+Y(.07f),p+Forward((i+1)*PI/12)*.76f+Y(.07f),.041f,.041f,0xffcd45,4);
  if(!g.Talking)Gem(p+Y(2.38f+.12f*Sin(g.time*3)),.24f,.38f,.24f,0xffcf42,5);
 }
 void Beacon(Hunt g){
  V p=g.mission;
  Marker(g);
  if(!g.Cabin){
   if(g.Market){
    origin=p;
    for(int q=-1;q<=1;q+=2){
     Timber(q*2.12f,1.61f,1.33f,.155f,3.22f,.155f,0x643822);
     Timber(q*2.12f,1.61f,3.28f,.155f,3.22f,.155f,0x643822);
     Timber(q*1.62f,.56f,2.42f,1.05f,1.09f,1.34f,0x97562a);
     Timber(q*1.61f,1.12f,2.42f,1.12f,.082f,1.43f,0xc18c4d);
     for(int h=0;h<4;h++)Oval(new V(q*1.52f+Sin(h*4)*.26f,1.29f,2.41f+Cos(h*4)*.28f),.161f,.143f,.158f,0xcf602b);
     Tube(new V(q*1.87f,2.46f,1.26f),new V(q*1.87f,2.88f,1.26f),.112f,.132f,0xffc762);
    }
    for(int j=-5;j<=5;j++){
     int dye=j%2==0?0x196a61:0xf1cf88;
     Timber(j*.431f,3.14f,2.15f,.43f,.109f,3.05f,dye);
     Timber(j*.431f,2.966f,.635f,.43f,.339f,.065f,dye);
    }
    for(int j=0;j<6;j++)Timber(0,j*.174f+.077f,1.24f,4.09f,.167f,.66f,0x874925+j*0x060403);
    Timber(0,1.05f,1.23f,4.32f,.127f,.83f,0xe2aa64);
    for(int j=0;j<g.meat;j++)Timber(-1.46f+j*.374f,1.226f,1.17f,.316f,.219f,.366f,0x9e4636);
    if(g.chapter==6)for(int j=0;j<5;j++)Tube(new V(.98f,1.13f+j*.054f,1.14f),new V(.98f,1.18f+j*.054f,1.14f),.177f,.177f,0xffc739,12);
    if(g.chapter==7)for(int q=-1;q<=1;q+=2){Timber(1.2f+q*.147f,1.26f,1.19f,.23f,.33f,.214f,0x583621);Timber(1.2f+q*.147f,1.195f,1.055f,.23f,.158f,.362f,0x6a4028);}
    origin=V.Zero;Draw(g,new Actor(0,p+P(0,2.14f)){avatar=9,yaw=PI});origin=V.Zero;angle=0;
   }else if(g.chapter!=11){
    var scout=new Actor(0,p){avatar=g.chapter==8?2:g.chapter==10?8:12,yaw=Bearing(g.hero.p-p)};Draw(g,scout);origin=V.Zero;angle=0;
   }else{
    Tube(p,p+Y(1.72f),.106f,.087f,0x77482c);
    for(int j=0;j<3;j++)Tube(p+Y(1.14f+j*.18f),p+Y(1.26f+j*.18f),.125f,.125f,0xffbc42);
    if(g.chapter==11)Oval(p+Y(1.76f),.32f,.18f,.32f,0xff6332);
   }
  }
 }
 // ---- One Night Out: the friends are drawn in the same style as Mira and Kael, plus the car and the camp ----
 // top, inner, trousers, shoes, skin, hair (hijab for Ma'am Musarrat), eyes, female, accent
 static readonly int[][] Looks={
  new[]{0x24395c,0xf2efe6,0x56603f,0xf1f0ec,0xc58a62,0x1b1716,0x5a3a22,0,0xd8463a}, // you: navy jacket, backpack
  new[]{0xe0762b,0xe0762b,0x2f4f74,0x2b2b2e,0xb9784f,0x4a2c1c,0x3f7a3a,0,0xb8262e}, // Hamza: orange hoodie, red cap
  new[]{0x6a3f24,0x1c1c20,0x23272e,0x3a2618,0xd29a72,0x161210,0x3a2a22,0,0xc9ccd2}, // Bilal: leather jacket, beard
  new[]{0xb48fd0,0xb48fd0,0xf2ece0,0x9a5a3a,0xd9a27c,0x2a1a14,0x8a5a2b,1,0x2f9a8c}, // Mahnoor: kurta, teal dupatta, braid
  new[]{0x6e6a5e,0xbcd3ea,0x4a4a52,0x2a1a12,0xc28663,0x8e8b88,0x4a5a6a,0,0x7a2232}, // Dr Faisal Azam: tweed blazer, tie
  new[]{0x2c3e66,0xe8d8c4,0x2a2a30,0x5a3a2a,0xcf9a74,0xc98b8b,0x6a3e26,1,0xc8302c}, // Ma'am Musarrat: hijab, long coat, kit
 };
 bool plates;
 void Student(Hunt g,Actor a,int look,float stride){
  var k=Looks[Math.Min(look,Looks.Length-1)];
  int top=k[0],inner=k[1],pants=k[2],shoe=k[3],skin=k[4],hair=k[5],iris=k[6],accent=k[8];
  bool female=k[7]==1,hero=a.avatar<0,seated=!hero&&a.crouchBlend>.5f,bandage=!hero&&a.track>0,wave=!hero&&a.fear>0;
  int start=pts.Count;
  float s=seated?.42f:0,br=.008f*Sin(g.time*2.1f+a.home.X+look);
  V U(float x,float y,float z)=>new V(x,y-s+(y>1?br:0),z);
  float w=female?.215f:.26f;
  // legs and shoes
  float side=hero?g.hero.sdir.X:0,along=hero?g.hero.sdir.Z:1;
  for(int i=-1;i<=1;i+=2){
   V hip=new V(i*.15f,.86f-s,0),knee,foot;
   if(seated){knee=new V(i*.17f,.5f,.42f);foot=new V(i*.17f,.1f,.52f);}
   else{foot=new V(i*.16f+stride*side*i*.38f,.12f+Max(0,stride*i*.58f),stride*i*along);knee=(hip+foot)*.5f+new V(0,.12f,0);}
   Tube(hip,knee,.15f,.13f,pants);Tube(knee,foot,.135f,.1f,pants);
   Gem(foot+new V(0,.07f,.03f),.14f,.13f,.24f,shoe);
   if(look<=1)Gem(foot+new V(0,.0f,.03f),.15f,.035f,.25f,look==0?0xd8463a:0xf4f4f4);
   if(bandage&&i==1)Tube(foot+new V(0,.06f,0),foot+new V(0,.3f,0),.125f,.125f,0xf6f3ec,8);
  }
  // body
  bool longTop=look==3||look==5;
  if(longTop){
   if(seated)Tube(new V(0,.5f,-.05f),new V(0,.47f,.44f),.27f,.24f,top,12);
   else Tube(new V(0,.4f,0),new V(0,.82f,0),w+.12f,w+.05f,top,14);
  }
  Tube(U(0,.78f,0),U(0,1.04f,0),w+.045f,w,top,14);
  Tube(U(0,1.04f,0),U(0,1.38f,0),w,w+.084f,top,14);
  Tube(U(0,1.38f,0),U(0,1.48f,0),w+.084f,.14f,top,14);
  for(int q=-1;q<=1;q+=2)Oval(U(.3f*q,1.342f,0),.159f,.119f,.164f,top);
  float zt=w+.1f,zb=w+.065f;
  if(look==0||look==2||look==4||look==5){
   // open jacket, coat or blazer over the shirt
   Tri(U(-.11f,1.44f,zt-.01f),U(.11f,1.44f,zt-.01f),U(0,.84f,zb),inner);
   for(int q=-1;q<=1;q+=2)Tube(U(.11f*q,1.44f,zt),U(.02f*q,.84f,zb+.01f),.014f,.012f,Tint(top,.75f),4);
  }
  if(look==0){
   Oval(U(0,1.55f,-.17f),.2f,.13f,.14f,top);
   Timber(0,1.12f-s,-.36f,.42f,.52f,.22f,0x8a3b2a);
   Timber(0,.98f-s,-.48f,.32f,.18f,.05f,0x6d2c20);
   for(int q=-1;q<=1;q+=2)Tube(U(.17f*q,1.46f,.08f),U(.19f*q,1.0f,-.26f),.025f,.025f,0x3a2a22,4);
  }
  if(look==1){
   Oval(U(0,1.55f,-.17f),.21f,.14f,.15f,Tint(top,.92f));
   Timber(0,.98f-s,w+.01f,.28f,.15f,.04f,Tint(top,.82f));
   for(int q=-1;q<=1;q+=2)Tube(U(.05f*q,1.46f,.19f),U(.06f*q,1.2f,w+.075f),.012f,.012f,0xf4f4f4,4);
  }
  if(look==2)Gem(new V(.24f,.86f-s,.13f),.035f,.07f,.02f,accent,4);
  if(look==4){
   Tri(U(-.035f,1.42f,zt+.005f),U(.035f,1.42f,zt+.005f),U(0,.98f,zb+.02f),accent);
   Gem(U(0,1.42f,zt),.035f,.03f,.02f,accent,4);
  }
  if(look==3){
   // dupatta around the shoulders, one end in front and one behind
   Tube(U(0,1.42f,0),U(0,1.5f,0),.3f,.2f,accent,14);
   float sway=.03f*Sin(g.time*1.7f+a.home.Z)+stride*.1f;
   Tube(U(-.17f,1.42f,.18f),U(-.23f,.72f,.27f+sway),.07f,.05f,accent,8);
   Tube(U(.2f,1.42f,-.17f),U(.27f,.66f,-.3f-sway),.08f,.05f,accent,8);
  }
  if(look==5){
   Tube(U(-.24f,1.45f,.15f),U(.25f,.98f,zt-.02f),.02f,.02f,0x3a2a22,4);
   Timber(.32f,.92f-s,.08f,.1f,.2f,.24f,accent);
   Timber(.372f,.92f-s,.08f,.01f,.12f,.04f,0xffffff);
   Timber(.372f,.92f-s,.08f,.01f,.04f,.12f,0xffffff);
  }
  // head, drawn like Mira's
  float hy=-s+br;
  V H(float x,float y,float z)=>new V(x,y+hy,z);
  Tube(H(0,1.45f,0),H(0,1.65f,0),.118f,.1f,skin,12);
  if(look!=5&&look!=3)Tube(H(0,1.45f,0),H(0,1.51f,0),.178f,.153f,look==1?Tint(top,.9f):inner,12);
  Oval(H(0,1.74f,0),.199f,.255f,.185f,skin,16);
  Oval(H(0,1.68f,.06f),.167f,.178f,.139f,skin,12);
  Oval(H(0,1.709f,.187f),.026f,.04f,.032f,skin);
  int brow=look==5?0x3a2620:look==4?0x77736f:hair;
  for(int q=-1;q<=1;q+=2){
   float x=q*.081f;
   Oval(H(x,1.752f,.176f),.046f,.03f,.014f,0xfff3e4);
   Oval(H(x,1.753f,.188f),.024f,.028f,.009f,iris);
   Oval(H(x,1.753f,.195f),.011f,.017f,.006f,0x170f1e);
   Oval(H(x+.006f,1.762f,.201f),.005f,.005f,.003f,0xffffff,6);
   Tube(H(.041f*q,1.798f,.183f),H(.132f*q,1.815f,.145f),.011f,.006f,brow);
   if(female)Tube(H(.037f*q,1.769f,.191f),H(.134f*q,1.778f,.17f),.006f,.009f,brow);
   if(look!=5)Oval(H(.197f*q,1.713f,0),.032f,.06f,.036f,skin);
   if(look==4||look==5){
    int rim=look==4?0x2a2a2e:0xd4a640;
    float l=x-.068f,r=x+.068f,t=1.79f,b=1.716f,z=.207f;
    Tube(H(l,t,z),H(r,t,z),.008f,.008f,rim,4);Tube(H(l,b,z),H(r,b,z),.008f,.008f,rim,4);
    Tube(H(l,t,z),H(l,b,z),.008f,.008f,rim,4);Tube(H(r,t,z),H(r,b,z),.008f,.008f,rim,4);
    Tube(H(.15f*q,1.77f,.19f),H(.2f*q,1.76f,0),.007f,.007f,rim,4);
   }
  }
  if(look==4||look==5)Tube(H(-.013f,1.765f,.21f),H(.013f,1.765f,.21f),.007f,.007f,look==4?0x2a2a2e:0xd4a640,4);
  bool beard=look==2||look==4;
  int beardCol=look==4?0xa9a6a1:hair;
  if(beard){
   Oval(H(0,1.6f,.07f),.165f,.1f,.13f,beardCol,12);
   Tube(H(-.05f,1.668f,.2f),H(.05f,1.668f,.2f),.016f,.016f,beardCol,5);
  }
  bool happy=wave||g.Feasting;
  Oval(H(0,1.641f,beard?.214f:.194f),happy?.05f:.042f,happy?.016f:.009f,.008f,happy?0x9e4a44:0xbe6961);
  // hair and headwear: each friend gets their own
  if(look==5){
   Oval(H(0,1.79f,-.05f),.24f,.27f,.21f,hair,16);
   Tube(H(0,1.62f,-.03f),H(0,1.32f,-.02f),.23f,.36f,hair,16);
   Tube(H(-.2f,1.9f,.1f),H(.2f,1.9f,.1f),.03f,.03f,Tint(hair,.88f),6);
   Gem(H(.15f,1.6f,.17f),.022f,.022f,.022f,0xe6c35a,4);
  }else{
   Oval(H(0,1.82f,-.052f),look==2?.21f:.225f,.239f,.202f,hair,14);
   switch(look){
    case 0:
     for(int j=-3;j<=3;j++)Tube(H(.042f*j,1.99f,.106f),H(.053f*j+.084f,1.814f-.06f*Cos(j),.206f),.063f,.001f,hair,8);
     for(int j=-1;j<=1;j++)Tube(H(.05f*j,2.02f,-.02f),H(.08f*j+.02f,2.13f,-.12f),.06f,0,hair,6);
     break;
    case 1:
     for(int j=-2;j<=2;j++)Tube(H(.06f*j,1.92f,.15f),H(.075f*j,1.85f,.25f),.05f,0,hair,6);
     Oval(H(0,1.93f,-.02f),.235f,.13f,.215f,accent,14);
     Oval(H(0,1.9f,-.27f),.15f,.02f,.13f,accent,10);
     Gem(H(0,2.06f,-.02f),.025f,.02f,.025f,Tint(accent,.7f),4);
     break;
    case 2:
     Oval(H(0,2.0f,.05f),.17f,.09f,.16f,hair,12);
     for(int q=-1;q<=1;q+=2)Oval(H(.08f*q,1.98f,.17f),.06f,.035f,.02f,0x101216,8);
     Tube(H(-.03f,1.985f,.18f),H(.03f,1.985f,.18f),.008f,.008f,0x101216,4);
     break;
    case 3:
     for(int n=-3;n<=3;n++){float x=n*.049f;Tube(H(x,1.954f,.086f),H(x+.044f,1.854f-.042f*Cos(n*2),.204f-Abs(x)*.22f),.062f,.002f,hair,7);}
     for(int q=-1;q<=1;q+=2)Oval(H(.193f*q,1.777f,.033f),.052f,.198f,.115f,hair);
     for(int b=0;b<7;b++){float t=b/6f;Oval(V.Lerp(H(-.19f,1.62f,.08f),H(-.21f,1.08f,.24f),t),.058f-.012f*t,.062f,.058f-.012f*t,b%2==0?hair:Tint(hair,1.25f),8);}
     Gem(H(-.21f,1.04f,.24f),.035f,.03f,.035f,accent,4);
     for(int p=0;p<5;p++)Gem(H(.17f,1.92f,.1f)+new V(.035f*Cos(p*1.26f),.035f*Sin(p*1.26f),0),.025f,.025f,.02f,0xff8fb0,4);
     Gem(H(.17f,1.92f,.11f),.018f,.018f,.018f,0xffe07a,4);
     break;
    case 4:
     Oval(H(.03f,1.99f,.06f),.19f,.07f,.17f,hair,12);
     Tube(H(-.08f,2.03f,.14f),H(-.1f,2.02f,-.15f),.012f,.012f,Tint(hair,.7f),4);
     break;
   }
  }
  // arms: weapon for you, waving at the end, plates at the barbecue
  bool arc=hero&&g.bow&&!g.TaskOnly&&!g.Cabin;
  float flex=arc?g.hero.aimBlend:0,swing=hero&&!arc?Max(0,Sin((.53f-a.cool)*8))*(a.cool>.12f?1:0):0;
  bool plate=plates&&seated;
  for(int i=-1;i<=1;i+=2){
   V shoulder=U(i*.29f,1.37f,0),hand,elbow;
   if(seated){hand=plate?new V(i*.14f,.7f,.42f):new V(i*.2f,.62f,.42f);elbow=new V(i*.36f,.86f,.12f);}
   else{hand=U(i*.4f,1.01f,.09f-stride*i);elbow=U(i*.46f,1.12f,-.07f);}
   if(wave&&i==1){hand=U(.42f,1.95f+.06f*Sin(g.time*9),.12f);elbow=U(.5f,1.55f,.05f);}
   if(arc){
    if(i==1)hand=new V(.53f-.19f*flex,1.05f+.34f*flex,.26f+.4f*flex);
    else hand=V.Lerp(hand,new V(-.04f,1.44f,.26f),flex);
    elbow=V.Lerp(elbow,new V(i*.43f,1.36f,i==1?.32f:.07f),flex);
   }else if(hero&&i==1&&!g.TaskOnly&&!g.Cabin){hand+=new V(.14f-.43f*swing,.34f*swing,-.06f);elbow+=new V(.01f,.23f*swing,.45f*swing);}
   Tube(shoulder,elbow,.145f,.11f,top);Tube(elbow,hand,.106f,.088f,top);
   if(look==4)Oval(V.Lerp(shoulder,elbow,.92f),.12f,.1f,.12f,0x4a3a2a,8);
   Oval(hand,.084f,.106f,.087f,skin,8);
   if(hero&&i==1&&!g.TaskOnly&&!g.Cabin){if(arc)Crescent(hand,flex,0xffe48a);else MoonShard(hand,swing,0xff7734);}
  }
  if(plate){
   Oval(new V(0,.74f,.46f),.19f,.018f,.17f,0xf3efe6,12);
   for(int j=-1;j<=1;j++)Tube(new V(-.1f,.77f,.46f+j*.05f),new V(.1f,.77f,.46f+j*.05f),.026f,.026f,j==0?0x7a3b1d:0x8e4a22,6);
   Oval(new V(.1f,.78f,.4f),.05f,.02f,.04f,0xf0d9a0,6);
  }
  // same proportions as the valley crew: slimmer body, a slightly bigger head
  for(int i=start;i<pts.Count;i++){
   V local=pts[i]-origin;
   float head=Limit((local.Y-(1.46f-s))*8,0,1);
   float sc=.8f+.16f*head;
   pts[i]=origin+new V(local.X*sc,local.Y+.115f*Limit(local.Y/.84f,0,1),local.Z*sc);
  }
 }
 readonly Actor[] folk=new Actor[8];
 void Person(Hunt g,int slot,int look,V p,float yaw,bool seated=false,bool bandage=false,bool wave=false){
  var a=folk[slot]??=new Actor(0,p);
  a.p=a.home=p;a.yaw=yaw;a.avatar=20+look;a.crouchBlend=seated?1:0;a.track=bandage?1:0;a.fear=wave?1:0;
  a.cycle=a.gait=a.speed=a.dead=a.wind=0;a.hp=1;a.species=0;a.type=0;
  Draw(g,a);origin=V.Zero;angle=0;
 }
 static V Seat(int i)=>CampFire+Forward(i*1.05f+.3f)*2.35f;
 void Sit(Hunt g,int slot,int look,int seat,bool bandage=false){V p=Seat(seat);Person(g,slot,look,p,Bearing(CampFire-p),true,bandage);}
 float Toward(Hunt g,V p)=>Bearing(g.hero.p-p);
 void Trip(Hunt g){
  int L=Math.Min(g.leg,Legs);bool fin=g.page==Page.Finale;
  if(g.TaskOnly&&!g.Driving&&!g.Feasting&&!fin&&g.page==Page.Play)Marker(g);
  if(L>=2){V cp=g.CarAt(out float cy);if(g.OnCampus||L==3||L==10||(L>=4&&L<=9))Car(cp,cy);}
  if(L>=4&&L<=9)Camp(g);
  V M=g.mission;
  switch(L){
   case 0:
    Person(g,0,1,M,g.Talking?Toward(g,M):-1.5f);
    Person(g,1,3,Uni(2.5f,418.8f),0,true);
    Person(g,2,2,Uni(4.7f,422.4f),-2.3f);
    break;
   case 1:
    Person(g,0,4,M,g.Talking?Toward(g,M):PI);
    Person(g,1,5,Uni(20.6f,421.85f),0,true);
    break;
   case 2:
    Person(g,0,2,M,Toward(g,M));
    Person(g,1,1,Uni(-11.9f,-28.1f),Toward(g,Uni(-11.9f,-28.1f)));
    Person(g,2,3,Uni(-12.8f,-27.0f),Toward(g,Uni(-12.8f,-27.0f)));
    Person(g,3,4,Uni(-16.1f,-27.6f),Toward(g,Uni(-16.1f,-27.6f)));
    Person(g,4,5,Uni(-16.9f,-28.8f),Toward(g,Uni(-16.9f,-28.8f)));
    break;
   case 4:
    Sit(g,0,4,0);Sit(g,1,5,1);Sit(g,2,3,2);
    Person(g,3,1,CampFire+P(-3,1.6f),Bearing(-P(-3,1.6f)));
    Person(g,4,2,Parked+P(1.8f,1.4f),2.4f);
    break;
   case 5:case 6:{
    Sit(g,0,4,0);Sit(g,1,3,2);
    Person(g,2,2,L==5?M:Parked+P(2.3f,.3f),L==5?Toward(g,M):2.4f);
    V hurt=River;Gem(hurt+Y(.18f),.42f,.3f,.36f,0x6f6a62,6);
    Person(g,3,1,hurt,1.2f,true,false);
    V medic=L==6?M:River+P(.9f,-.9f);
    Person(g,4,5,medic,L==6&&g.Talking?Toward(g,medic):Bearing(hurt-medic),true);
    break;}
   case 7:
    if(g.Feasting){plates=true;Sit(g,0,4,0);Sit(g,1,1,1,true);Sit(g,2,5,2);Sit(g,3,3,3);Sit(g,4,2,4);Sit(g,5,0,5);plates=false;break;}
    Person(g,0,4,M,g.Talking?Toward(g,M):Bearing(Grill-M));
    Sit(g,1,1,1,true);Sit(g,2,5,2);Sit(g,3,3,3);Sit(g,4,2,4);
    break;
   case 8:
    plates=true;Sit(g,0,4,0);Sit(g,1,1,1,true);Sit(g,2,5,2);Sit(g,3,3,3);Sit(g,4,2,4);plates=false;
    break;
   case 9:
    if(g.Sleeping){Sit(g,1,5,2);Sit(g,2,3,3);break;}
    Person(g,0,1,M,g.Talking?Toward(g,M):Bearing(CampFire-M),true,true);
    Sit(g,1,5,2);Sit(g,2,3,3);
    break;
   case 11:case 12:{
    V cam=Uni(-5,13.2f);
    V[] spots={M,Uni(-1.7f,19.8f),Uni(1.6f,19.9f),Uni(2.8f,18.7f),Uni(-2.9f,18.7f),Uni(.3f,17.6f)};
    int[] who={4,1,3,2,5,0};
    for(int i=0;i<(fin?6:5);i++){
     V p=fin&&i==0?Uni(0,19.2f):spots[i];
     float yaw=fin?Bearing(cam-p):Toward(g,p);
     Person(g,i,who[i],p,yaw,false,who[i]==1,fin&&(i==1||i==2));
    }
    break;}
  }
 }
 void Car(V p,float yaw){
  origin=p;angle=yaw;
  const int paint=0xe6e7ea,glass=0x1f2b40,trim=0x2a2c31;
  Timber(0,.56f,0,1.78f,.48f,4.3f,paint);
  Timber(0,.33f,0,1.84f,.2f,4.38f,trim);
  Timber(0,1.03f,-.22f,1.6f,.5f,2.2f,paint);
  Timber(0,1.3f,-.22f,1.5f,.06f,2.0f,Tint(paint,.94f));
  for(int q=-1;q<=1;q+=2){
   Timber(q*.805f,1.05f,-.22f,.02f,.34f,1.9f,glass);
   for(int z=-1;z<=1;z+=2){
    V w=new V(q*.83f,.34f,z*1.38f);
    Tube(w,w+new V(q*.16f,0,0),.34f,.34f,0x1b1c20,12);
    Tube(w+new V(q*.16f,0,0),w+new V(q*.17f,0,0),.2f,.2f,0xb7bac0,10);
   }
  }
  Timber(0,1.04f,.885f,1.42f,.38f,.03f,glass);
  Timber(0,1.04f,-1.325f,1.42f,.36f,.03f,glass);
  Timber(0,.5f,2.16f,.72f,.15f,.03f,trim);
  Timber(0,.34f,2.2f,.42f,.11f,.02f,0xf2f2f2);
  emit=true;
  for(int q=-1;q<=1;q+=2){
   Timber(q*.62f,.62f,2.155f,.36f,.13f,.04f,0xfff2cc);
   Timber(q*.66f,.64f,-2.155f,.3f,.12f,.04f,0xd3232b);
  }
  emit=false;
  origin=V.Zero;angle=0;
 }
 void TentAt(V p,int col,bool lamp){
  origin=p;angle=Bearing(CampFire-p);
  V a=new V(-1.1f,0,-1.2f),b=new V(1.1f,0,-1.2f),c=new V(-1.1f,0,1.2f),d=new V(1.1f,0,1.2f),r0=new V(0,1.45f,-1.25f),r1=new V(0,1.45f,1.25f);
  Tri(a,c,r1,col);Tri(a,r1,r0,col);Tri(b,r0,r1,Tint(col,.82f));Tri(b,r1,d,Tint(col,.82f));
  Tri(a,r0,b,Tint(col,.9f));
  V l=new V(-.36f,0,1.21f),r=new V(.36f,0,1.21f),top=new V(0,1.18f,1.22f);
  Tri(c,l,r1,Tint(col,.92f));Tri(d,r1,r,Tint(col,.92f));Tri(l,top,r1,Tint(col,.92f));Tri(r,r1,top,Tint(col,.92f));
  if(lamp)emit=true;Tri(l,r,top,lamp?0xc98a45:0x1b1a1f,false);emit=false;
  for(int q=-1;q<=1;q+=2)Tube(new V(0,0,q*1.26f),new V(0,1.5f,q*1.26f),.025f,.025f,0x9a9da3,4);
  if(lamp){emit=true;Gem(new V(0,.38f,.85f),.07f,.1f,.07f,0xffc46a,5);emit=false;}
  origin=V.Zero;angle=0;
 }
 void Camp(Hunt g){
  bool night=g.leg>=7;
  TentAt(Tent,0xd9792b,g.leg>=8);TentAt(Tent+P(8.5f,1),0x2f5d8a,g.leg>=8);TentAt(Tent+P(-1,-6.5f),0x5b7a3a,false);
  origin=CampFire;angle=0;
  for(int i=0;i<9;i++)Gem(Forward(i*.698f)*.62f+Y(.07f),.16f,.11f,.14f,0x6f6a62,5);
  for(int i=0;i<4;i++)Tube(Forward(i*1.57f)*.45f+Y(.07f),Forward(i*1.57f+PI)*.45f+Y(.2f),.06f,.06f,0x4a2f1f,5);
  for(int s=0;s<6;s++){
   V at=Forward(s*1.05f+.3f)*2.35f,side=Forward(s*1.05f+.3f+PI/2)*.62f;
   Tube(at-side+Y(.17f),at+side+Y(.17f),.17f,.17f,0x6b4a30,7);
  }
  float size=night?1:.55f;
  if(g.Sleeping)size*=.35f+.65f*g.feast/SleepTime;
  // chai kettle on three stones, firewood stack and a mat to sit on
  V kettle=Forward(3.6f)*.95f;
  for(int i=0;i<3;i++)Gem(kettle+Forward(i*2.1f)*.16f+Y(.06f),.07f,.06f,.07f,0x5d5a55,5);
  Oval(kettle+Y(.24f),.14f,.12f,.14f,0x9aa3a8,10);
  Tube(kettle+Y(.28f)+Forward(3.6f)*.12f,kettle+Y(.36f)+Forward(3.6f)*.24f,.025f,.015f,0x9aa3a8,5);
  Tube(kettle+Y(.36f),kettle+Y(.4f),.04f,.04f,0x2b2b2e,5);
  V wood=Forward(5.9f)*3.6f;
  for(int r=0;r<3;r++)for(int j=0;j<4-r;j++){V at=wood+Forward(5.9f+PI/2)*((j-(3-r)*.5f)*.2f)+Y(.1f+r*.17f);Tube(at-Forward(5.9f)*.45f,at+Forward(5.9f)*.45f,.09f,.09f,j%2==0?0x6b4a30:0x5a3c26,6);}
  for(int st=0;st<5;st++){
   V a0=Forward(1.4f)*3.3f+Forward(1.4f+PI/2)*(-1.1f+st*.55f)+Y(.015f);
   Gem(a0,.28f,.01f,.75f,st%2==0?0x9e2f2f:0xd9a441,4);
  }
  // string lights from the orange tent to the blue one, and a lantern on a pole
  V t0=Tent-CampFire+Y(1.5f),t1=Tent+P(8.5f,1)-CampFire+Y(1.5f);
  for(int i=0;i<16;i++){
   float u=i/15f;V p=V.Lerp(t0,t1,u)-Y(.55f*Sin(PI*u));
   if(i<15){float v=(i+1)/15f;Tube(p,V.Lerp(t0,t1,v)-Y(.55f*Sin(PI*v)),.006f,.006f,0x2b2b2e,3);}
   if(night){emit=true;Gem(p-Y(.05f),.035f,.045f,.035f,i%3==0?0xffd27a:i%3==1?0xff9fd0:0x9fe0ff,4);emit=false;}
  }
  V pole=Forward(.6f)*3.4f;
  Tube(pole,pole+Y(1.7f),.03f,.025f,0x4a2f1f,5);Tube(pole+Y(1.66f),pole+Y(1.66f)+Forward(.6f+PI)*.3f,.015f,.015f,0x4a2f1f,4);
  V lamp=pole+Y(1.5f)+Forward(.6f+PI)*.3f;
  Gem(lamp+Y(.13f),.07f,.03f,.07f,0x2b2b2e,5);
  if(night){emit=true;Gem(lamp,.06f,.1f,.06f,0xffc46a,5);emit=false;}else Gem(lamp,.06f,.1f,.06f,0xd8c9a8,5);
  emit=true;
  for(int i=0;i<9;i++){
   float fl=.35f+.18f*Sin(g.time*9+i*1.7f);
   Gem(Forward(i*.7f)*.15f*size+Y((.3f+fl*.3f)*size),.11f*size,(.3f+fl*.35f)*size,.1f*size,i%3==0?0xffd25a:i%3==1?0xff8a2a:0xff5a1e,4);
  }
  for(int i=0;i<12;i++){float u=Unit(g.time*.55f+i*.37f);Gem(Forward(i*2.3f+u)*(.15f+u*.35f)+Y(.4f+u*2.1f*size),.016f,.016f,.016f,0xffb347,3);}
  emit=false;
  origin=Grill;
  Timber(0,.82f,0,1.3f,.2f,.52f,0x2b2b2e);
  for(int q=-1;q<=1;q+=2)for(int z=-1;z<=1;z+=2)Tube(new V(q*.58f,.72f,z*.2f),new V(q*.62f,0,z*.24f),.025f,.025f,0x2b2b2e,4);
  emit=true;Timber(0,.93f,0,1.2f,.03f,.42f,night?0xff6a2a:0xa8432a);emit=false;
  if(night)for(int j=0;j<6;j++){
   float x=-.5f+j*.2f;
   Tube(new V(x,.97f,-.32f),new V(x,.97f,.32f),.008f,.008f,0xc8ccd2,4);
   Tube(new V(x,.97f,-.18f),new V(x,.97f,.18f),.034f,.034f,0x7a3b1d,6);
  }
  Timber(1.25f,.25f,.3f,.62f,.5f,.42f,0x2f6db3);Timber(1.25f,.52f,.3f,.64f,.06f,.44f,0xf1f1f1);
  origin=V.Zero;angle=0;
 }
 public void Paint(Hunt g,bool effectsOnly=false){
  Clear();
  if(!effectsOnly&&g.page!=Page.Menu&&g.page!=Page.Modes&&g.page!=Page.Controls)Draw(g,g.hero);
  if(!effectsOnly)foreach(var a in g.actors)Draw(g,a);
  origin=V.Zero;angle=0;
  if(g.Cabin){Lodge(g);return;}
  if(g.trip){Trip(g);if(g.OnCampus||g.leg==3||g.leg==10)return;}
  else if(g.TaskOnly&&g.page!=Page.Won)Beacon(g);
  for(int j=0;j<180;j++){
   float t=g.time*.57f+j;
   V pos=P(39*Sin(j*134.1f)+Sin(t),30*Cos(j*11.9f)+Cos(t))+Y(1.75f+1.55f*Sin(t*.8f));
   Gem(pos,.022f,.033f,.022f,0xfff49c,3);
  }
  if(g.page==Page.Play||g.page==Page.Pause||g.page==Page.Fallen)FieldEffects(g);
  origin=P(30,-13);angle=0;
  for(int i=0;i<7;i++)Gem(Forward(i)*.26f+Y(.48f),.27f,.64f+.3f*Sin(g.time*11+i),.24f,i%2==0?0xff7023:0xffd944,4);
 }
 public void Draw(Hunt g,Actor a){
  if(a.dead>3&&a.type!=0)return;
  origin=a.p;angle=a.yaw;
  
  if(a.type==1&&a.species==0){
   int t=a.hp<=0?42+Math.Min(13,(int)(a.dead*15)):a.speed==0?28+(int)(g.time*6)%14:(a.alert?14:0)+(int)(a.cycle*2.25f)%14;
   var v=frames[t];for(int i=0;i<v.Length;i+=3)Tri(v[i],v[i+1],v[i+2],palette[i]);return;
  }
  if(a.wind>0){
   float r=g.Range;
   for(int i=0;i<64;i++){V u=Forward(i*PI/32),v=Forward((i+1)*PI/32);Tri(u*r+Y(.04f),u*(r-.18f)+Y(.04f),v*r+Y(.04f),0xff422a,false);}
   Gem(Y(2.35f),.115f,.31f,.115f,0xff3014);Gem(Y(1.98f),.07f,.07f,.07f,0xff3014);
  }
  int start=pts.Count;float stride=Sin(a.cycle)*.35f*a.gait;
  int role=a.avatar>=0?a.avatar:g.skin;
  bool kael=a.type==0&&role==12,npc=a.type==3,lion=a.type==0&&role==1,scout=a.type==0&&(role==2||kael),crew=a.type==0&&role>=3&&role<12;
  if(a.type==0&&a.avatar<0){origin+=Y(g.lift);if(g.lift>.12f)stride=.43f;}
  origin+=Y(.045f*Abs(Sin(a.cycle))+.014f*Sin(g.time*3));
  bool student=a.type==0&&(a.avatar>=20||a.avatar<0&&g.trip);
  if(student)Student(g,a,a.avatar>=20?a.avatar-20:0,stride);
  else if(a.species>0){
   int k=a.species;var geo=herd[k];var colors=hides[k];
   if(k==1)origin+=Y(Abs(stride)*.56f);
   V Walk(V p){
    float phase=(p.X*p.Z<0?-1:1)*stride*Max(0,1-p.Y/(k==1?.24f:.53f));
    p.Z+=phase*(k==1?.2f:.68f);p.Y+=Max(0,phase)*.28f;return p;
   }
   for(int t=0;t<geo.Length;t+=3)Tri(Walk(geo[t]),Walk(geo[t+1]),Walk(geo[t+2]),colors[t]);
   if(k==4)for(int q=-1;q<=1;q+=2){
    V basePt=new V(.154f*q,1.28f,.877f),bend=basePt+new V(.34f*q,-.12f,0);
    Tube(basePt,bend,.107f,.059f,0xd5b989,8);Tube(bend,bend+new V(.09f*q,.26f,-.055f),.06f,0,0xffecd2);
   }
  }else if(a.type==2){
   Gem(Y(.74f),.59f,.62f,1.04f,0x613724,9);Gem(Y(.79f)+P(0,.59f),.47f,.5f,.58f,0x482923);
   Tube(Y(.62f)+P(0,.9f),Y(.58f)+P(0,1.23f),.27f,.19f,0xba7351);
   for(int i=-1;i<=1;i+=2){
    Gem(new V(.28f*i,1.17f,.62f),.15f,.23f,.11f,0x412320);
    Gem(new V(.31f*i,.88f,.9f),.065f,.072f,.063f,0xffc957);
    Tube(new V(.2f*i,.5f,1),new V(.32f*i,.76f,1.24f),.082f,0,0xffedbd);
    for(int j=-1;j<=1;j+=2)Tube(new V(.26f*i,.68f,.46f*j),new V(.26f*i,.04f,.46f*j+stride*i*j),.15f,.09f,0x392222);
   }
  }else{
   int variant=npc?Math.Max(0,g.actors.IndexOf(a)-g.Goal)%3:0;
   int skin=npc?(variant==0?0xb47552:variant==1?0x865039:0xd5966e):lion?0xeee4ca:scout?0xffd7bf:0xb96c3f;
   int cloth=npc?(variant==0?0x365940:variant==1?0x874331:0x21515d):lion?0xfff3dc:scout?0x564789:0x17636b;
   int boot=lion?0xfdf6e6:scout?0x231e38:0x392823;
   if(kael){cloth=0x262630;boot=0x171822;skin=0xe6b79e;}
   if(crew){
    int[] fur={0,0,0,0x858c97,0x383438,0xd2a160,0x458065,0x8a98a7,0xdc632b,0x845738,0xe48a2d,0xede1d0};
    skin=fur[role];cloth=new[]{0,0,0,0x27424d,0x6b3332,0x693460,0x164739,0x39425d,0x2a5842,0x3f4957,0x352843,0x7e415a}[role];
    float width=role==4?.396f:role==3?.358f:.302f;
    Tube(Y(.78f),Y(1.36f),.245f,width,cloth,14);Tube(Y(1.36f),Y(1.49f),width,.153f,cloth,14);
    Tube(Y(.88f),Y(.954f),.29f,.29f,0x291f2b,12);
    for(int q=-1;q<=1;q+=2){
     Tube(new V(.236f*q,1.4f,width*.64f),new V(.036f*q,1.05f,.295f),.029f,.014f,0xddae57);
     Oval(new V(.3f*q,1.342f,0),.159f,.119f,.164f,cloth);
    }
    Gem(new V(0,1.034f,.304f),.067f,.086f,.044f,0xfdd476,5);
    if(role==6)Oval(Y(1.764f)-P(0,.14f),.466f,.408f,.142f,0x236048,16);
    Oval(Y(1.785f),role<=4?.34f:.274f,.334f,.29f,skin,14);
    int snout=role==4?0x615154:role==3?0xa3a2a1:role==6?0xa6bc69:0xffead1;
    Oval(Y(1.677f)+P(0,.231f),role==3?.28f:.188f,.146f,role==7||role==8?.281f:.186f,snout,12);
    for(int q=-1;q<=1;q+=2){
     if(role!=6){
      V ear=new V(.214f*q,1.986f,.003f);
      if(role==7||role==8)Tube(ear,ear+new V(.048f*q,.281f,-.052f),.132f,0,skin);
      else{Oval(ear,.107f,.116f,.069f,skin);Oval(ear+P(0,.052f),.068f,.072f,.032f,0x724f50);}
     }
     Oval(new V(.137f*q,1.847f,.245f),.063f,.043f,.035f,0x261e21);
     Oval(new V(.137f*q,1.847f,.276f),.023f,.027f,.009f,0xffc04b);
     Oval(new V(.137f*q,1.847f,.284f),.011f,.018f,.005f,0x191619);
     Tube(new V(.055f*q,1.89f,.275f),new V(.203f*q,1.924f,.21f),.027f,.017f,skin);
     if(role==3||role==6)Oval(new V(.094f*q,1.7f,.398f),.025f,.016f,.014f,0x29252c);
     if(role==6)Tube(new V(.21f*q,1.56f,.02f),new V(.36f*q,1.93f,-.023f),.043f,.019f,0xe7b751);
     if(role==5)Oval(new V(q*.081f,1.672f,.343f),.098f,.068f,.091f,0xffedcf);
    }
    if(role==3)Tube(new V(0,1.771f,.346f),new V(0,2.083f,.496f),.092f,0,0xffe6bf,9);
    else if(role!=6)Oval(new V(0,1.734f,role==7||role==8?.49f:.414f),.082f,.048f,.043f,0x251e22);
    if(role>=8){
     for(int q=-1;q<=1;q+=2){
      if(role==11){
       Oval(new V(.143f*q,2.18f,0),.09f,.303f,.081f,skin,12);
       Oval(new V(.143f*q,2.191f,.055f),.05f,.238f,.036f,0xd49689,10);
      }
      if(role==10)for(int j=0;j<3;j++)Tube(new V(q*.254f,1.74f+.078f*j,.093f),new V(q*.15f,1.721f+.074f*j,.232f),.038f,.004f,0x372522);
      if(role==8||role==9)Oval(new V(q*.125f,1.693f,.248f),.127f,.104f,.108f,role==8?0xffebcb:0xd4a175);
      if(role==9)Oval(new V(q*.235f,2.021f,0),.128f,.146f,.105f,skin);
     }
     Tube(Y(1.446f),Y(1.52f),.236f,.219f,role==9?0xa93320:0xe9b63d,12);
    }
    if(role==4)Oval(new V(0,1.976f,-.06f),.24f,.211f,.226f,skin);
   }else if(scout||npc){
    bool female=!kael&&(scout||variant==2);
    int trim=scout?0xe9ba63:0xff963f,hair=scout?0x211e3c:0x30221e;
    if(kael){
     hair=0xd9e2ec;trim=0xc3c4d2;
     for(int j=0;j<22;j++){
      float f=2*PI*j/22;
      V basePt=Y(1.934f)+Forward(f)*.118f;
      Tube(basePt,basePt+Forward(f-.5f)*.153f+Y(.126f*Sin(j*4)+.024f),.089f,.002f,j%3==1?0xaeb8ca:hair,8);
     }
     for(int j=-3;j<=3;j++)Tube(new V(.042f*j,1.99f,.106f),new V(.053f*j+.084f,1.814f-.06f*Cos(j),.206f),.063f,.001f,hair,8);
     for(int q=-1;q<=1;q+=2){
      V tail=new V(.364f*q,.26f,-.32f-.079f*Sin(g.time*3+q));
      Tube(new V(.161f*q,1.14f,-.114f),tail,.143f,.177f,0x1a1a25,8);
      Tube(tail,tail+Y(.039f),.188f,.186f,0x8d2635);
      Tube(new V(.212f*q,1.4f,.284f),new V(.022f*q,1.025f,.267f),.024f,.012f,0xd9d8de);
      Tube(new V(.194f*q,1.377f,.081f),new V(.267f*q,1.603f,-.06f),.131f,.024f,0x3e3946,7);
      Oval(new V(.33f*q,1.36f,0),.153f,.115f,.156f,0x343441);
      Tube(new V(.275f*q,1.4f,.122f),new V(.429f*q,1.396f,.074f),.022f,.026f,0xb0bcce);
     }
     Tube(new V(.212f,1.436f,.133f),new V(.04f,1.194f,.34f),.038f,.012f,0x9a2739);
     Gem(new V(0,1.235f,.332f),.032f,.063f,.029f,0xede9e1,5);
    }
    float w=female?.215f:.26f;
    Tube(Y(.78f),Y(1.04f),w+.045f,w,cloth,14);
    Tube(Y(1.04f),Y(1.38f),w,w+.084f,cloth,14);
    Tube(Y(1.38f),Y(1.48f),w+.084f,.14f,cloth,14);
    Tube(Y(.875f),Y(.955f),w+.05f,w+.042f,boot,14);
    Tube(Y(1.45f),Y(1.65f),.118f,.10f,skin,12);
    Tube(Y(1.45f),Y(1.51f),.178f,.153f,kael?0x771e2c:scout?0x342152:trim,12);
    Gem(new V(0,.92f,w+.05f),.071f,.066f,.026f,trim,4);
    Oval(Y(1.74f),.199f,.255f,.185f,skin,16);
    Oval(Y(1.68f)+P(0,.06f),.167f,.178f,.139f,skin,12);
    Oval(Y(1.709f)+P(0,.187f),.026f,.04f,.032f,skin);
    Oval(Y(1.641f)+P(0,.194f),.042f,.009f,.007f,0xbe6961);
    Oval(Y(1.82f)-P(0,.052f),.225f,.239f,.202f,hair,14);
    for(int q=-1;q<=1;q+=2){
     float x=q*.081f;
     Oval(new V(x,1.752f,.176f),.046f,.030f,.014f,0xfff3e4);
     Oval(new V(x,1.753f,.188f),.024f,.028f,.009f,kael?0x4c94bc:scout?0x703c97:0x543429);
     Oval(new V(x,1.753f,.195f),.011f,.017f,.006f,0x170f1e);
     Oval(new V(x+.006f,1.762f,.201f),.005f,.005f,.003f,0xffffff,6);
     Tube(new V(.041f*q,1.798f,.183f),new V(.132f*q,1.815f,.145f),.011f,.006f,hair);
     Tube(new V(.037f*q,1.769f,.191f),new V(.134f*q,1.778f,.17f),.006f,.009f,hair);
     Oval(new V(.197f*q,1.713f,0),.032f,.06f,.036f,skin);
     Tube(new V(.217f*q,1.409f,.145f),new V(.075f*q,1.02f,w),.026f,.016f,scout?0xf3e8dd:boot);
     Oval(new V(.216f*q,.929f,.146f),.09f,.086f,.064f,boot,8);
     if(female){
      Oval(new V(.193f*q,1.777f,.033f),.052f,.198f,.115f,hair);
      Tube(new V(.17f*q,1.824f,.118f),new V(.199f*q,1.47f,.173f),.042f,.002f,hair);
      Gem(new V(.202f*q,1.619f,.092f),.021f,.051f,.023f,trim,4);
      float sway=.04f*Sin(g.time*2+q)+stride*.15f;
      V tip=new V(.344f*q,.514f,-.405f+sway);
      Tube(new V(.19f*q,.94f,-.111f),tip,.127f,.074f,cloth,7);
      Tube(tip,tip-Y(.038f),.075f,.069f,trim);
     }
    }
    if(female){
     for(int n=-3;n<=3;n++){
      float x=n*.049f;
      Tube(new V(x,1.954f,.086f),new V(x+.044f,1.854f-.042f*Cos(n*2),.204f-Abs(x)*.22f),.062f,.002f,hair,7);
     }
     Oval(new V(0,1.936f,-.153f),.13f,.128f,.119f,hair);
     Tube(new V(0,1.898f,-.179f),new V(.04f*Sin(g.time*2),1.226f,-.36f-stride*.17f),.118f,.032f,hair,10);
     Gem(new V(0,1.386f,.308f),.067f,.087f,.028f,trim,4);
     Gem(new V(0,1.386f,.33f),.042f,.057f,.023f,0x9d81ff,4);
    }
    if(npc){
     Tube(Y(1.858f),Y(1.893f),.322f,.315f,0x554832,14);
     Tube(Y(1.887f),Y(2.044f),.23f,.193f,cloth,12);
     Tube(Y(1.897f),Y(1.931f),.234f,.226f,trim,12);
     Gem(new V(0,1.963f,.216f),.049f,.055f,.017f,0xffdf85,5);
     Tube(new V(-.233f,1.417f,.17f),new V(.185f,.922f,.236f),.037f,.032f,0x463827);
     if(variant==1)Oval(new V(0,1.582f,.093f),.155f,.117f,.086f,hair);
    }
   }else{
    Tube(Y(.78f),Y(1.41f),.25f,.36f,cloth,10);Tube(Y(.82f),Y(.95f),.29f,.29f,boot);
    Tube(Y(1.37f),Y(1.51f),.38f,.22f,lion?0x362a27:0xf17a26);
    Gem(Y(1.69f),.245f,.32f,.24f,skin);
   }
   if(lion){
    if(mane!=null){
     for(int k=0;k<mane.Length;k+=3)Tri(mane[k],mane[k+1],mane[k+2],ivory[k]);
     Oval(new V(0,1.813f,-.096f),.34f,.398f,.27f,0xe6d9c1,12);
    }
    // Layered ivory mane and fitted evening jacket.
    for(int ring=0;ring<2;ring++)for(int strand=0;strand<39;strand++){
     float az=strand*2*PI/39+ring*.087f;
     if(Cos(az)>.74f)continue;
     V ray=Forward(az);
     float jitter=.048f*Sin(strand*7.1f+ring);
     V root=Y(2.054f-ring*.183f)+ray*.244f;
     V mid=Y(1.957f-ring*.215f+jitter)+ray*(.397f+.017f*Cos(az*7));
     V tip=Y(1.77f-ring*.228f+jitter)+ray*(.415f+jitter)+P(0,-.045f);
     int col=strand%4==0?0xb9a890:strand%3==1?0xe3d7bc:0xffefd3;
     Tube(root,mid,.074f,.056f,col,6);
     Tube(mid,tip,.056f,.002f,col,6);
    }
    for(int stripe=-5;stripe<=5;stripe++){
     V startLock=new V(.029f*stripe,2.049f,.179f);
     V endLock=new V(.052f*stripe,2.267f-.004f*stripe*stripe,-.141f);
     Tube(startLock,endLock,.076f,.003f,stripe%2==0?0xf9e9cf:0xdbcaaf,7);
    }
    Tube(Y(.77f),Y(.93f),.31f,.282f,0xfff3dc,16);
    Tri(new V(-.21f,1.454f,.316f),new V(.21f,1.454f,.316f),new V(0,.947f,.324f),0x24232e);
    for(int side=-1;side<=1;side+=2){
     V shoulder=new V(side*.28f,1.409f,.253f), waist=new V(side*.021f,1.008f,.344f);
     V lapel=new V(side*.221f,1.227f,.32f);
     Tri(shoulder,lapel,waist,0xfff6e2);
     Tube(shoulder,lapel,.009f,.012f,0xf4ca66);
     Tube(lapel,waist,.012f,.008f,0xc38930);
     Oval(new V(side*.306f,1.356f,0),.172f,.131f,.212f,0xfff9eb,12);
     Tube(new V(side*.23f,1.383f,-.216f),new V(side*.11f,.9f,-.27f),.009f,.005f,0xc9af7e);
     for(int t=0;t<3;t++){
      Tube(new V(side*(.098f+t*.015f),1.735f-.018f*t,.483f),new V(side*.27f,1.75f-.043f*t,.457f),.0035f,.0004f,0x654c40,4);
     }
    }
    Tri(new V(.138f,1.243f,.299f),new V(.194f,1.344f,.304f),new V(.259f,1.246f,.262f),0x871e31);
    Tube(new V(.137f,1.246f,.319f),new V(.26f,1.25f,.268f),.012f,.013f,0xc59846);
    
    for(int j=0;j<3;j++)Gem(new V(.075f,.93f+.09f*j,.316f),.028f,.028f,.025f,0xe6a82a);
    Gem(new V(0,1.16f,-.321f),.086f,.115f,.039f,0xcf922b);
    for(int q=-1;q<=1;q+=2){
     Oval(new V(.123f*q,1.918f,.398f),.123f,.085f,.026f,0xc99b46,12);
     Oval(new V(.123f*q,1.918f,.408f),.113f,.077f,.025f,0x151c28,12);
     Tube(new V(.115f*q,1.963f,.432f),new V(.164f*q,1.931f,.432f),.005f,.003f,0x748ea4);
     Tube(new V(.233f*q,1.93f,.396f),new V(.338f*q,1.959f,.102f),.014f,.012f,0x241e1c);
     for(int b=0;b<11;b++){
      float t=b/10f;
      Oval(new V(.205f*q*t,1.189f+.229f*t*t,.372f-.097f*t*t),.024f,.027f,.02f,0xe5b84c,6);
     }
    }
    Tube(new V(-.057f,1.939f,.411f),new V(.057f,1.939f,.411f),.013f,.013f,0xd3ae61);
    Oval(new V(0,1.136f,.382f),.073f,.078f,.021f,0xe0a939,14);
    Oval(new V(0,1.136f,.399f),.054f,.058f,.014f,0x173832,12);
    Gem(new V(0,1.136f,.414f),.032f,.044f,.009f,0xffdd79,4);
    
   }else if(!npc&&!scout&&!crew){
    Tube(Y(1.77f),Y(1.85f),.46f,.4f,0xd39648,10);
    Tube(Y(1.84f),Y(2.05f),.29f,.2f,0xae6931,9);
    Tube(Y(1.85f),Y(1.91f),.29f,.27f,boot);
    Tube(Y(1.49f),Y(1.73f),.225f,.246f,0x38241d,9);
    Tube(new V(.21f,1.89f,-.13f),new V(.31f,2.22f,-.28f),.063f,.007f,0xe9531e,5);
    for(int j=-1;j<=1;j+=2){
     Tube(new V(.24f*j,1.46f,-.16f),new V(.15f*j,.89f,-.25f),.06f,.047f,0x542b17);
     Tube(new V(.18f*j,1.42f,-.43f),new V(.18f*j,1.29f,-.43f),.041f,.042f,0x4d3220);
    }
    Tube(Y(1.16f)+P(0,-.48f),Y(1.25f)+P(0,-.48f),.064f,.064f,0xfbb34c,4);
    V neck=Y(1.46f)+P(-.2f,-.2f),tail=neck+new V(-.24f,.07f*Sin(g.time*6)-.23f,-.49f);
    Tri(neck+P(.14f,0),neck,tail,0xff6225);Tri(neck+P(.14f,0),tail,tail+P(.12f,.05f),0xe74118);
    Tube(Y(.99f)+P(0,-.26f),Y(1.39f)+P(0,-.26f),.25f,.24f,0x874327,5);
    Tube(new V(-.29f,1.35f,-.34f),new V(.29f,1.35f,-.34f),.12f,.12f,0xe1ac58);
   }
   bool arc=!npc&&g.bow;
   float flex=arc?g.hero.aimBlend:0;
   int accent=lion?0xffe48a:scout?0x60faff:0xff7734;
   for(int i=-1;i<=1;i+=2){
    float side=npc?0:g.hero.sdir.X, along=npc?1:g.hero.sdir.Z;
    V hip=new V(i*.15f,.86f,0),foot=new V(i*.16f+stride*side*i*.38f,.12f+Max(0,stride*i*.58f),stride*i*along),knee=(hip+foot)*.5f+P(0,.12f);
    Tube(hip,knee,.15f,.13f,lion?0xe9e0cd:0x343831);Tube(knee,foot,.135f,.1f,lion?0xd8cdb8:boot);Gem(foot+P(0,.07f),.14f,.13f,.24f,boot);
    float swing=npc?Max(0,1-Abs(a.cool-(g.mode==0?2.2f:1.55f))*5):Max(0,Sin((.53f-a.cool)*8))*(a.cool>.12f?1:0);
    V hand=new V(i*.4f,1.01f,i==1?.35f+swing*.53f:.09f-stride*i),elbow=new V(i*.46f,1.12f,-.07f);
    if(arc){
     hand=i==1?new V(.53f-.19f*flex,1.05f+.34f*flex,.26f+.40f*flex):V.Lerp(hand,new V(-.04f,1.44f,.26f),flex);
     elbow=V.Lerp(elbow,new V(i*.43f,1.36f,i==1?.32f:.07f),flex);
    }else if(!npc&&i==1){
     hand+=new V(.14f-.43f*swing,.34f*swing,-.06f);
     elbow+=new V(.01f,.23f*swing,.45f*swing);
    }
    Tube(new V(i*.29f,1.37f,0),elbow,.145f,.11f,cloth);Tube(elbow,hand,.106f,.088f,lion||scout||npc?cloth:skin);Oval(hand,.084f,.106f,.087f,kael?boot:skin,8);
    if(lion){
     Oval(foot+P(0,.078f),.142f,.115f,.234f,0xfaf6e7,12);
     Tube(foot-Y(.065f),foot-Y(.036f),.145f,.145f,0x473524,12);
     Tube(V.Lerp(hand,elbow,.43f),V.Lerp(hand,elbow,.49f),.104f,.105f,0x392c25,12);
     if(i==-1)Oval(V.Lerp(hand,elbow,.34f)+P(-.091f,0),.024f,.061f,.054f,0xe8b340,10);
    }
    if(lion||npc||scout)Tube(V.Lerp(hand,elbow,.28f),V.Lerp(hand,elbow,.4f),.102f,.104f,lion||scout?0xd7ae59:0xff882c,10);
    if(a.avatar>=0||g.Cabin||g.TaskOnly){}else if(i==1&&arc&&g.gun>0){
     int glow=g.gun==1?0xffa42b:g.gun==4?0xf16aff:g.gun==8?0x72ff86:0x44ffff;
     var orb=hand+Y(.14f)+P(0,.24f);
     Tube(hand,orb,.08f,.15f,0x242d42);
     Tube(orb-P(0,.22f),orb+P(0,.38f),.153f,.104f,0x394966,8);
     for(int k=0;k<3;k++){
      var rim=orb+P(0,.09f*k);
      Tube(rim,rim+P(0,.042f),.166f,.166f,glow,8);
     }
     Gem(orb+P(0,.39f),.1f,.095f,.165f,glow);
     if(g.gun==2||g.gun==4)for(int j=-1;j<=1;j+=2)Gem(orb+P(.15f*j,.13f),.062f,.19f,.24f,0x83d7ff);
    }
    else if(i==1&&arc)Crescent(hand,flex,accent);
    else if(i==1&&!npc)MoonShard(hand,swing,accent);
    else if(i==1){
     V tip=V.Normalize(new V(.09f,.66f-swing*.65f,.69f));
     Tube(hand-tip*.97f,hand+tip*1.53f,.039f,.035f,0x713d23);Tube(hand+tip*1.53f,hand+tip*1.95f,.115f,0,0xffe5aa,4);
    }
   }
  }
  if(!student&&(scout||npc||lion||crew)){
   for(int i=start;i<pts.Count;i++){
    V local=pts[i]-origin;
    float scale=scout?.78f:npc?.86f:.85f;
    float head=Limit((local.Y-1.46f)*8,0,1);
    if(scout)scale+=.18f*head;
    if(lion)scale-=.09f*head;
    pts[i]=origin+new V(local.X*scale,local.Y+.115f*Limit(local.Y/.84f,0,1),local.Z*scale);
   }
  }
  float cb=a.type==0&&a.avatar<0&&g.page!=Page.Finale?g.hero.crouchBlend:0;
  if(a.type==0&&a.hp>0&&cb>.001f){
   for(int i=start;i<pts.Count;i++){
    var p=pts[i]-origin;
    float bend=Limit((p.Y-.16f)/.68f,0,1);
    pts[i]=origin+p-Y(.31f*bend*cb)+Forward(angle)*((.12f*Max(0,p.Y-.9f)+.14f*Sin(PI*bend))*cb);
   }
  }
  if(a.hp<=0){
   float fall=Limit(a.dead*2,0,1)*1.56f;
   for(int i=start;i<pts.Count;i++){var p=pts[i]-origin;pts[i]=origin+new V(p.X*Cos(fall)+p.Y*Sin(fall),p.Y*Cos(fall)-p.X*Sin(fall)+.3f*Sin(fall),p.Z);}
  }
 }
}
}



