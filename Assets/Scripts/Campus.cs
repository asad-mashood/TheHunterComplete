using System;
using V=System.Numerics.Vector3;
using static System.MathF;
using static Canopy.Hunt;
namespace Canopy {
// COMSATS Wah at dusk for "One Night Out". Built once at start-up as one static mesh.
// Everything sits CX metres east of the valley, so the two places never see each other.
// The classroom and faculty room are closed boxes further north (z around 420).
public class Campus:Shape {
 readonly Hunt g;
 readonly Random rng=new Random(2023);
 float R(float a,float b)=>a+(b-a)*(float)rng.NextDouble();
 public Campus(Hunt game){
  g=game;g.blocks.Clear();
  origin=new V(CX,0,0);angle=0;
  Grounds();MainBlock();BrickBlock();SideBlock();Wall();Lamps();Trees();Hills();
  Classroom();FacultyRoom();
  origin=V.Zero;
 }
 void Box(float x0,float y0,float z0,float x1,float y1,float z1,int c)=>Timber((x0+x1)*.5f,(y0+y1)*.5f,(z0+z1)*.5f,x1-x0,y1-y0,z1-z0,c);
 void Lit(float x0,float y0,float z0,float x1,float y1,float z1,int c){emit=true;Box(x0,y0,z0,x1,y1,z1,c);emit=false;}
 void Solid(float x0,float z0,float x1,float z1,float h)=>g.blocks.Add(new[]{CX+x0,z0,CX+x1,z1,h});
 void Flat(float x0,float z0,float x1,float z1,float y,int c){
  V a=new V(x0,y,z0),b=new V(x1,y,z0),d=new V(x0,y,z1),e=new V(x1,y,z1);
  Tri(a,b,e,c,false);Tri(a,e,d,c,false);
 }
 void Grounds(){
  for(int x=-64;x<64;x+=4)for(int z=-46;z<64;z+=4)Flat(x,z,x+4,z+4,.006f,Tint(0x4f7d45,R(.9f,1.06f)));
  for(int x=-48;x<48;x+=4)for(int z=-182;z<-46;z+=4)Flat(x,z,x+4,z+4,.006f,Tint(0x4a7440,R(.86f,1.05f)));
  // main walk from the gate to the plaza, with expansion joints
  Flat(-3,-37,3,16,.012f,0x9a9ca3);
  for(float z=-36;z<16;z+=3)Flat(-3,z,3,z+.06f,.014f,0x7d7f86);
  Flat(-15,14,15,24,.012f,0xa3a5ab);
  for(float x=-15;x<15;x+=2.5f)Flat(x,14,x+.06f,24,.014f,0x86888f);
  // car park and the road out to the hills
  Flat(-22,-37,-6,-25,.011f,0x45484f);
  for(int j=0;j<4;j++)Flat(-18,-35.2f+2.8f*j-.05f,-10,-35.2f+2.8f*j+.05f,.015f,0xe6e2d6);
  Flat(-6,-37,4.5f,-31,.010f,0x3c3f46);
  Flat(-4.5f,-182,4.5f,-31,.010f,0x3c3f46);
  for(float z=-180;z<-40;z+=5)Flat(-.08f,z,.08f,z+2.4f,.016f,0xe9e4d4);
  for(int q=-1;q<=1;q+=2)Flat(q*4.2f-.06f,-182,q*4.2f+.06f,-40,.016f,0xd8d2c2);
  // benches along the walk, facing it
  foreach(var b in new[]{P(-5.6f,-16),P(5.6f,-16),P(-5.6f,2),P(5.6f,2)}){
   float o=b.X<0?-1:1;
   Box(b.X-.25f,.42f,b.Z-.9f,b.X+.25f,.48f,b.Z+.9f,0x8a5a38);
   Box(b.X+o*.22f-.04f,.48f,b.Z-.9f,b.X+o*.22f+.04f,.9f,b.Z+.9f,0x8a5a38);
   for(int q=-1;q<=1;q+=2)Box(b.X-.22f,0,b.Z+q*.75f-.04f,b.X+.22f,.42f,b.Z+q*.75f+.04f,0x3d4046);
   Solid(b.X-.3f,b.Z-.95f,b.X+.3f,b.Z+.95f,.9f);
  }
  // flower beds either side of the steps
  for(int q=-1;q<=1;q+=2){
   float x0=q<0?-14:9,x1=q<0?-9:14;
   Box(x0,0,16,x1,.32f,19,0x5a4632);
   for(int i=0;i<26;i++)Gem(new V(R(x0+.3f,x1-.3f),.42f,R(16.3f,18.7f)),.13f,.12f,.13f,i%3==0?0xd9475b:i%3==1?0xf2c14e:0x3f7a3c,5);
   Solid(x0,16,x1,19,.4f);
  }
 }
 void MainBlock(){
  const int wall=0xc9b79a,trim=0xe4d8c2,glass=0x2b3a55,warm=0xf3b25e;
  Box(-20,0,24,20,10.2f,36,wall);
  Box(-20.6f,10.2f,23.4f,20.6f,10.7f,36.6f,0x8f877c);
  for(int f=1;f<3;f++)Box(-20.05f,f*3.35f-.15f,23.9f,20.05f,f*3.35f+.1f,24,0xb3a184);
  for(int f=0;f<3;f++)for(float x=-18.2f;x<18.5f;x+=2.6f){
   if(Abs(x)<6.6f)continue;
   float y=1+f*3.35f;bool on=R(0,1)<.38f;
   Box(x-.92f,y-.12f,23.9f,x+.92f,y+1.82f,23.97f,trim);
   if(on)Lit(x-.8f,y,23.86f,x+.8f,y+1.7f,23.93f,warm);else Box(x-.8f,y,23.86f,x+.8f,y+1.7f,23.93f,glass);
   Box(x-.03f,y,23.84f,x+.03f,y+1.7f,23.9f,trim);
  }
  // central tower with the glass hall and the warm entrance
  Box(-6,0,22.4f,6,12.6f,36,0x7b7f86);
  Box(-9,12.6f,21.4f,9,13.1f,36.6f,0x9da1a8);
  Box(-4.8f,6.6f,22.28f,4.8f,11.8f,22.42f,glass);
  for(float x=-4.8f;x<=4.85f;x+=2.4f)Box(x-.07f,6.6f,22.24f,x+.07f,11.8f,22.4f,0xb9bec6);
  Box(-4.8f,9.15f,22.24f,4.8f,9.27f,22.4f,0xb9bec6);
  Lit(-3.6f,0,22.28f,3.6f,3.2f,22.42f,0xf4b264);
  for(float x=-3.6f;x<=3.65f;x+=1.2f)Box(x-.05f,0,22.22f,x+.05f,3.2f,22.38f,0x5d6168);
  Box(-4.6f,3.4f,21.0f,4.6f,3.62f,22.4f,0x9da1a8);
  Box(-6.5f,0,20.4f,6.5f,.16f,22.4f,0xb5b1aa);
  Box(-5.5f,.16f,21.1f,5.5f,.32f,22.4f,0xbdb9b2);
  for(int q=-1;q<=1;q+=2)for(int f=0;f<2;f++)Lit(q*5.2f-.5f,4.4f+f*1.1f,22.3f,q*5.2f+.5f,5.2f+f*1.1f,22.42f,f==0?warm:0xe9a04f);
  Solid(-20,24,20,36,10.2f);Solid(-6,22.4f,6,24,12.6f);
 }
 void BrickBlock(){
  const int brick=0x9b3f2e,trim=0xe9e1d4;
  Box(24,0,-6,38,9,18,brick);
  Box(23.6f,9,-6.4f,38.4f,9.5f,18.4f,0x7a756d);
  Box(23.92f,6.4f,-6,23.98f,6.55f,18,trim);
  for(int f=0;f<2;f++)for(float z=-3.6f;z<16;z+=3f){
   float y=.9f+f*2.8f;bool on=R(0,1)<.32f;
   Box(23.9f,y-.12f,z-.95f,23.97f,y+1.72f,z+.95f,trim);
   if(on)Lit(23.86f,y,z-.82f,23.93f,y+1.6f,z+.82f,0xf0a858);else Box(23.86f,y,z-.82f,23.93f,y+1.6f,z+.82f,0x2a3650);
  }
  for(int f=0;f<3;f++)for(float x=26;x<37;x+=3){
   float y=.9f+f*2.8f;bool on=R(0,1)<.3f;
   Box(x-.95f,y-.12f,-6.07f,x+.95f,y+1.72f,-6,trim);
   if(on)Lit(x-.82f,y,-6.1f,x+.82f,y+1.6f,-6.03f,0xf0a858);else Box(x-.82f,y,-6.1f,x+.82f,y+1.6f,-6.03f,0x2a3650);
  }
  Solid(24,-6,38,18,9);
 }
 void SideBlock(){
  Box(-38,0,-4,-24,7,16,0xbfae92);
  Box(-38.4f,7,-4.4f,-23.6f,7.4f,16.4f,0x8f877c);
  for(int f=0;f<2;f++)for(float z=-1.6f;z<15;z+=2.8f){
   float y=.9f+f*3.1f;bool on=R(0,1)<.35f;
   Box(-23.97f,y-.12f,z-.9f,-23.9f,y+1.72f,z+.9f,0xe4d8c2);
   if(on)Lit(-23.93f,y,z-.78f,-23.86f,y+1.6f,z+.78f,0xf3b25e);else Box(-23.93f,y,z-.78f,-23.86f,y+1.6f,z+.78f,0x2b3a55);
  }
  Solid(-38,-4,-24,16,7);
 }
 void Wall(){
  const int cream=0xd8cfbf,brick=0x9b3f2e;
  void Run(float x0,float z0,float x1,float z1){
   Box(x0,0,z0,x1,2.1f,z1,cream);Box(x0-.05f,2.1f,z0-.05f,x1+.05f,2.3f,z1+.05f,brick);Solid(x0,z0,x1,z1,2.3f);
  }
  Run(-64,-40.3f,-8,-39.7f);Run(8,-40.3f,64,-39.7f);
  Run(-64.3f,-40,-63.7f,64);Run(63.7f,-40,64.3f,64);Run(-64,63.7f,64,64.3f);
  for(float x=-60;x<=60;x+=8)if(Abs(x)>9)Box(x-.3f,0,-40.45f,x+.3f,2.6f,-39.55f,brick);
  for(int q=-1;q<=1;q+=2){
   Box(q*7-1,0,-40.8f,q*7+1,4.6f,-39.2f,brick);
   Solid(q*7-1,-40.8f,q*7+1,-39.2f,4.6f);
   emit=true;Oval(new V(q*7,5.95f,-40),.24f,.2f,.24f,0xfff0cf,10);emit=false;
  }
  Box(-8,4.6f,-40.7f,8,5.7f,-39.3f,brick);
  Box(-8.1f,5.7f,-40.8f,8.1f,5.82f,-39.2f,0x7a756d);
  // guard booth and the raised barrier
  Box(8.6f,0,-38.6f,11.2f,2.6f,-36,cream);
  Box(8.4f,2.6f,-38.8f,11.4f,2.8f,-35.8f,0x7a756d);
  Lit(8.55f,1.1f,-37.9f,8.6f,1.9f,-36.7f,0xf0c070);
  Solid(8.6f,-38.6f,11.2f,-36,2.8f);
  Box(5.4f,0,-38.7f,5.8f,1.1f,-38.3f,0x3a3a3a);
  for(int j=0;j<6;j++)Box(5.52f,1.1f+j*.55f,-38.58f,5.68f,1.65f+j*.55f,-38.42f,j%2==0?0xd23b2f:0xf2f2f2);
  Solid(5.3f,-38.8f,5.9f,-38.2f,4.4f);
 }
 void Lamp(float x,float z,bool solid=true){
  V p=new V(x,0,z);
  Tube(p,p+Y(.35f),.14f,.12f,0x4f535b,8);
  Tube(p+Y(.35f),p+Y(4.3f),.065f,.055f,0x5d626b,6);
  emit=true;Oval(p+Y(4.45f),.2f,.17f,.2f,0xfff0cf,10);emit=false;
  Tube(p+Y(4.58f),p+Y(4.68f),.24f,.05f,0x4f535b,8);
  if(solid)Solid(x-.2f,z-.2f,x+.2f,z+.2f,4.7f);
 }
 void Lamps(){
  for(float z=-34;z<=14.1f;z+=10)for(int q=-1;q<=1;q+=2)Lamp(q*4.2f,z);
  Lamp(-13,18.6f);Lamp(13,18.6f);Lamp(-20,-24.2f);Lamp(-8,-24.2f);
  for(float z=-55;z>-180;z-=25)for(int q=-1;q<=1;q+=2)Lamp(q*5.6f,z+q*6,false);
 }
 void Round(float x,float z,float s,bool solid=true,int n=12){
  V p=new V(x,0,z);
  Tube(p,p+Y(2.3f*s),.19f*s,.14f*s,0x4a3426,7);
  Oval(p+Y(3.3f*s),1.65f*s,1.35f*s,1.65f*s,0x2f5a3a,n);
  Oval(p+Y(4.0f*s)+new V(.6f*s,0,.3f*s),1.2f*s,1.0f*s,1.2f*s,0x3a6b42,n-2);
  Oval(p+Y(3.6f*s)+new V(-.7f*s,0,-.25f*s),1.1f*s,.95f*s,1.1f*s,0x28503a,n-2);
  if(solid)Solid(x-.3f*s,z-.3f*s,x+.3f*s,z+.3f*s,6*s);
 }
 void Pine(float x,float z,float s){
  V p=new V(x,0,z);
  Tube(p,p+Y(1.3f*s),.2f*s,.16f*s,0x4a3426,6);
  for(int j=0;j<3;j++)Gem(p+Y((2.1f+j*1.35f)*s),(1.7f-j*.42f)*s,1.25f*s,(1.7f-j*.42f)*s,j%2==0?0x24493a:0x2d5741,8);
 }
 void Trees(){
  float[] spots={-12,6, -15,-9, -10,-21, 11,5, 15,-11, 12,-22, -30,-20, -46,-14, 46,-16, -48,6, 48,4,
   -30,30, 30,30, -46,32, 46,32, -14,44, 0,48, 14,44, -40,48, 40,48, 18,-34, -52,-30, 52,-30, 19,12, -54,20, 54,20};
  for(int i=0;i<spots.Length;i+=2)Round(spots[i],spots[i+1],R(.9f,1.2f));
  // the hill road: trees crowd in until it turns into jungle
  for(float z=-48;z>-180;z-=4.5f)for(int q=-1;q<=1;q+=2){
   float density=Limit((-48-z)/70f,.3f,1);
   for(int k=0;k<3;k++){
    if(R(0,1)>density)continue;
    float x=q*R(7.5f,42),s=R(.8f,1.35f),zz=z+R(-2,2);
    if(R(0,1)<.5f)Pine(x,zz,s);else Round(x,zz,s,false,9);
   }
  }
 }
 void Hills(){
  for(int i=0;i<34;i++){
   float t=i*PI*2/34;
   V p=new V(Sin(t)*R(120,150),-3,Cos(t)*R(120,150)-40);
   float wide=R(22,40);
   if(p.Z<-60&&Abs(p.X)-wide<20)continue; // keep the hill road clear
   Gem(p,wide,R(14,30),R(20,34),i%2==0?0x2c3a46:0x33424c,7);
  }
  for(int i=0;i<16;i++){
   float z=-90-i*9;
   for(int q=-1;q<=1;q+=2)Gem(new V(q*R(72,90),-3,z),R(16,22),R(12,24),R(16,22),0x2a3a3a,7);
  }
 }
 // ---- interiors ----
 const float Z0=415.5f,Z1=424.5f,H=3.4f;
 void Room(float x0,float x1,int upper,int dado,int floorA,int floorB){
  for(float x=x0;x<x1-.01f;x+=1)for(float z=Z0;z<Z1-.01f;z+=1)
   Flat(x,z,Min(x+1,x1),Min(z+1,Z1),.005f,((int)(x-x0+.01f)+(int)(z-Z0+.01f))%2==0?floorA:floorB);
  Box(x0-.2f,0,Z0-.2f,x1+.2f,H,Z0,upper);Box(x0-.2f,0,Z1,x1+.2f,H,Z1+.2f,upper);
  Box(x0-.2f,0,Z0,x0,H,Z1,upper);Box(x1,0,Z0,x1+.2f,H,Z1,upper);
  Box(x0,0,Z0,x1,1.05f,Z0+.03f,dado);Box(x0,0,Z1-.03f,x1,1.05f,Z1,dado);
  Box(x0,0,Z0,x0+.03f,1.05f,Z1,dado);Box(x1-.03f,0,Z0,x1,1.05f,Z1,dado);
  Box(x0-.2f,H,Z0-.2f,x1+.2f,H+.15f,Z1+.2f,0xd5d8dd);
  float mid=(x0+x1)*.5f,half=(x1-x0)*.25f;
  for(int q=-1;q<=1;q+=2)for(int r=0;r<2;r++)Lit(mid+q*half-.9f,H-.04f,417.6f+r*4-.3f,mid+q*half+.9f,H,417.6f+r*4+.3f,0xf2f6ff);
  Solid(x0-.2f,Z0-.2f,x1+.2f,Z0,H);Solid(x0-.2f,Z1,x1+.2f,Z1+.2f,H);
  Solid(x0-.2f,Z0,x0,Z1,H);Solid(x1,Z0,x1+.2f,Z1,H);
 }
 void Window(float x0,float x1,float z){
  float a=Min(x0,x1),b=Max(x0,x1);
  Box(a,1.2f,z-.9f,b,2.7f,z+.9f,0x8a96a3);
  Lit(a-.02f,1.28f,z-.8f,b+.02f,2.62f,z+.8f,0x1f2c4a);
  Box(a-.03f,1.28f,z-.03f,b+.03f,2.62f,z+.03f,0x8a96a3);
 }
 void Desk(float x0,float x1,float z,int top){
  Box(x0,.72f,z-.3f,x1,.77f,z+.3f,top);
  for(int q=0;q<2;q++)for(int r=-1;r<=1;r+=2){float x=q==0?x0+.05f:x1-.05f;Box(x-.025f,0,z+r*.25f-.025f,x+.025f,.72f,z+r*.25f+.025f,0x4a4f57);}
  Box(x0+.05f,.36f,z+.25f,x1-.05f,.72f,z+.28f,0x5a6068);
  Solid(x0,z-.32f,x1,z+.32f,.8f);
 }
 void Chair(float x,float z,int c,float facing=1){
  Box(x-.22f,.43f,z-.22f,x+.22f,.47f,z+.22f,c);
  float b=z-facing*.23f;
  Box(x-.22f,.47f,b-.02f,x+.22f,.95f,b+.02f,c);
  for(int q=-1;q<=1;q+=2)for(int r=-1;r<=1;r+=2)Box(x+q*.18f-.02f,0,z+r*.18f-.02f,x+q*.18f+.02f,.43f,z+r*.18f+.02f,0x3d4046);
  Solid(x-.24f,z-.26f,x+.24f,z+.26f,.95f);
 }
 void Classroom(){
  Room(-6.5f,6.5f,0xb4bcc6,0x3f6a6e,0xc5c9cf,0xbcc1c8);
  int[] bags={0x8a3b2e,0x2b4d7a,0x3a3a3a,0x6b5a2e,0x2e6b4f,0x7a2e5b};
  int n=0;
  foreach(float z in new[]{417.6f,419.4f,421.2f})for(int q=-1;q<=1;q+=2){
   float x0=q<0?-4.3f:1.9f,x1=q<0?-1.9f:4.3f;
   Desk(x0,x1,z,0xc8955b);
   for(int c=0;c<2;c++){
    float cx=x0+.6f+c*1.2f;
    Chair(cx,z-.62f,0xc8955b);
    if(n%3!=1)Box(cx-.18f,.77f,z-.12f,cx+.18f,1.06f,z+.12f,bags[n%bags.Length]);
    n++;
   }
  }
  // teacher's desk, whiteboard and clock
  Box(-1.2f,0,422.6f,1.2f,.74f,423.4f,0x8b5e3c);Box(-1.25f,.74f,422.55f,1.25f,.79f,423.45f,0xa8774f);
  Box(-.5f,.79f,422.8f,.1f,.83f,423.2f,0xe8e4da);
  Solid(-1.25f,422.55f,1.25f,423.45f,.8f);
  Box(-3.2f,1.05f,424.38f,3.2f,2.75f,424.5f,0x5a6068);
  Box(-3.05f,1.15f,424.33f,3.05f,2.65f,424.42f,0xf1f3f5);
  Box(-3.05f,1.08f,424.2f,3.05f,1.12f,424.4f,0x9aa0a8);
  Box(4.0f,2.55f,424.42f,4.9f,2.95f,424.5f,0x22262b);
  for(float z=417.2f;z<424;z+=2.8f)Window(-6.5f,-6.44f,z);
  // door with the exit sign
  Box(6.44f,0,422.2f,6.5f,2.2f,423.4f,0x8b5e3c);
  Box(6.4f,1.0f,422.35f,6.44f,1.08f,422.5f,0xd8c38a);
  Lit(6.42f,2.32f,422.4f,6.47f,2.6f,423.2f,0x1f8a4c);
  // notice board at the back
  Box(-5,1.3f,415.5f,-2.2f,2.4f,415.56f,0xa57a4c);
  for(int i=0;i<5;i++)Box(-4.8f+i*.52f,1.45f+(i%2)*.3f,415.56f,-4.42f+i*.52f,1.9f+(i%2)*.3f,415.58f,i%2==0?0xf6f3ea:0xf2e58f);
 }
 void FacultyRoom(){
  Room(18.5f,29.5f,0xd8cbb2,0x6e4b33,0xc2bcb0,0xb9b3a7);
  // Sir Tariq's desk with a computer
  Box(25.2f,.72f,423,28,.77f,423.9f,0x8b5e3c);Box(25.25f,0,423.05f,27.95f,.72f,423.85f,0x6e4b33);
  Box(26.2f,.77f,423.58f,27.2f,1.36f,423.64f,0x1f2226);Lit(26.28f,.84f,423.55f,27.12f,1.3f,423.58f,0x8fc2ee);
  Box(26.3f,.77f,423.18f,27.1f,.79f,423.38f,0x2b2d31);
  Box(25.4f,.77f,423.2f,25.9f,.92f,423.6f,0x2f4f7a);Box(25.4f,.92f,423.2f,25.9f,.98f,423.6f,0x8a2f2f);
  Chair(26.6f,424.15f,0x2b2d31,-1);
  Solid(25.2f,423,28,423.9f,.8f);
  // Ma'am Sana's desk
  Box(19.3f,.72f,422.3f,22.0f,.77f,423.2f,0x8b5e3c);Box(19.35f,0,422.35f,21.95f,.72f,423.15f,0x6e4b33);
  Box(20.1f,.77f,422.95f,21.1f,1.3f,423.0f,0x1f2226);Lit(20.17f,.83f,422.92f,21.03f,1.25f,422.95f,0x9fd0f0);
  Box(19.5f,.77f,422.4f,19.9f,.83f,422.7f,0xf3f0e6);
  Solid(19.3f,422.3f,22.0f,423.2f,.8f);
  Chair(20.6f,421.85f,0x2b2d31);
  // bookshelves, tea table, window, plant and the door you came in by
  Box(29.42f,0,416.5f,29.5f,2.3f,419.8f,0x5a3d28);
  for(int q=0;q<2;q++)Box(28.7f,0,q==0?416.5f:419.74f,29.5f,2.3f,q==0?416.56f:419.8f,0x6e4b33);
  Box(28.7f,2.26f,416.5f,29.5f,2.32f,419.8f,0x6e4b33);
  int[] spines={0x7b3123,0xce9544,0x335a51,0x69472a,0x2f4f7a,0x8a6f3c};
  for(int r=0;r<4;r++){
   Box(28.7f,.1f+r*.55f,416.56f,29.42f,.14f+r*.55f,419.74f,0x6e4b33);
   for(int i=0;i<13;i++){float t=.3f+.1f*Sin(i*37+r);Box(28.8f,.14f+r*.55f,416.62f+i*.24f,29.4f,.14f+r*.55f+t,416.8f+i*.24f,spines[(i+r)%spines.Length]);}
  }
  Solid(28.7f,416.5f,29.5f,419.8f,2.3f);
  Box(22.6f,0,418.9f,24.4f,.68f,419.9f,0x6e4b33);Box(22.55f,.68f,418.85f,24.45f,.72f,419.95f,0xa8774f);
  Oval(new V(23.2f,.82f,419.4f),.11f,.1f,.11f,0xb8bcc2,8);Tube(new V(23.3f,.86f,419.4f),new V(23.42f,.9f,419.4f),.02f,.012f,0xb8bcc2,4);
  for(int i=0;i<3;i++)Tube(new V(23.7f+i*.18f,.72f,419.2f+i*.15f),new V(23.7f+i*.18f,.8f,419.2f+i*.15f),.035f,.04f,0xf3f0e6,8);
  Solid(22.55f,418.85f,24.45f,419.95f,.75f);
  for(float z=418;z<423;z+=3)Window(18.5f,18.56f,z);
  Tube(new V(19.2f,0,416.2f),new V(19.2f,.45f,416.2f),.2f,.24f,0xb65f34,9);
  for(int i=0;i<9;i++)Tube(new V(19.2f,.4f,416.2f),new V(19.2f,1.1f+.2f*Sin(i),416.2f)+Forward(i*.7f)*.35f,.07f,0,i%2==0?0x3f7a3c:0x5a8a42,4);
  Solid(18.9f,415.9f,19.5f,416.5f,1.2f);
  Box(23.4f,0,415.5f,24.6f,2.2f,415.56f,0x8b5e3c);
  Box(22.4f,2.55f,424.42f,25.6f,3.1f,424.5f,0x2d4a3e);
  Box(20.2f,1.4f,424.44f,22.4f,2.3f,424.5f,0xa57a4c);
  for(int i=0;i<4;i++)Box(20.35f+i*.5f,1.55f+(i%2)*.25f,424.4f,20.72f+i*.5f,1.95f+(i%2)*.25f,424.44f,i%2==0?0xf6f3ea:0xf2e58f);
 }
}
}
