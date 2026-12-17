using System;
using System.IO;
using System.Text;
using System.Diagnostics;
using System.Collections.Generic;
using Microsoft.Win32;
using System.Web.Script.Serialization;
using System.Threading;

class CloudPlay {
 const string repo="repos/asad-mashood/TheHunterSaves";
 const string file=repo+"/contents/progress.json";
 const string key=@"Software\Kala\The Hunter Complete";
 static readonly JavaScriptSerializer json=new JavaScriptSerializer();
 static readonly string folder=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"Kala","HunterCloud");
 static readonly string stamp=Path.Combine(folder,"synced.json");
 static readonly string[] names="Top0 Top1 Top2 Tracker Habitat Trophies Roster Wallet Record Points Gear Spares CampGrant Regions People Loadout WildKills ValleyWins Marks Partner Chapters TrailStep LongestRun ValleyRestored MarketStep Cargo TrailBoots ValleyAid".Split();
 static string Id(string name){
  uint h=5381;
  foreach(char c in name)h=unchecked(h*33)^c;
  return name+"_h"+h;
 }
 static string Read(){
  var data=new SortedDictionary<string,int>(StringComparer.Ordinal);
  using(var k=Registry.CurrentUser.OpenSubKey(key)){
   if(k!=null)foreach(string name in names){
    object v=k.GetValue(Id(name));
    if(v is int)data[name]=(int)v;
   }
  }
  return json.Serialize(data);
 }
 static void Restore(string data){
  var d=json.Deserialize<Dictionary<string,int>>(data);
  if(!d.ContainsKey("Wallet")||!d.ContainsKey("CampGrant")||!d.ContainsKey("Gear")||!d.ContainsKey("People"))throw new Exception("Incomplete cloud save.");
  using(var k=Registry.CurrentUser.CreateSubKey(key)){
   foreach(string n in names)if(d.ContainsKey(n))k.SetValue(Id(n),d[n],RegistryValueKind.DWord);else k.DeleteValue(Id(n),false);
  }
 }
 static string Gh(string args,string input=null){
  var info=new ProcessStartInfo(Path.GetFullPath(@"Tools\gh.exe"),args);
  info.UseShellExecute=false;
  info.EnvironmentVariables["GH_HOST"]="github.com";
  info.RedirectStandardOutput=info.RedirectStandardInput=true;
  using(var p=Process.Start(info)){
   if(input!=null)p.StandardInput.Write(input);
   p.StandardInput.Close();
   string s=p.StandardOutput.ReadToEnd().Trim();
   p.WaitForExit();
   if(p.ExitCode!=0)throw new Exception("GitHub unavailable or save changed elsewhere. Reopen CloudPlay to retry. Local progress is retained.");
   return s;
  }
 }
 static void Check(){
  if(Gh("api user --jq .id")!="174713866"||Gh("api "+repo+" --jq .private")!="true")throw new Exception("Requires asad-mashood and a private save repository.");
 }
 static string Fetch(out string sha){
  var result=json.Deserialize<Dictionary<string,object>>(Gh("api "+file));
  sha=(string)result["sha"];
  return Encoding.UTF8.GetString(Convert.FromBase64String((string)result["content"]));
 }
 static void Push(string data,string sha){
  if(data=="{}")throw new Exception("No local progress found.");
  Check();
  var body=new Dictionary<string,string>();
  body["message"]="Save valley progress";
  body["content"]=Convert.ToBase64String(Encoding.UTF8.GetBytes(data));
  if(sha!=null)body["sha"]=sha;
  Gh("api -X PUT "+file+" --input -",json.Serialize(body));
  string check;
  if(Fetch(out check)!=data)throw new Exception("Save verification failed. Retry before switching PCs.");
  File.WriteAllText(stamp,data);
  Console.WriteLine("Cloud progress verified.");
 }
 static void Run(string[] args){
  Directory.SetCurrentDirectory(AppDomain.CurrentDomain.BaseDirectory);
  Directory.CreateDirectory(folder);
  if(Process.GetProcessesByName("TheHunter").Length>0)throw new Exception("Close TheHunter first.");
  Check();
  string local=Read(),sha=null;
  if(args.Length==1&&args[0]=="--initial"){Push(local,null);return;}
  string remote=Fetch(out sha);
  if(args.Length==1&&args[0]=="--verify"){
   if(remote!=local)throw new Exception("Local and remote differ.");
   Console.WriteLine("Verified "+json.Deserialize<Dictionary<string,int>>(remote).Count+" progress fields.");return;
  }
  string last=File.Exists(stamp)?File.ReadAllText(stamp):"";
  bool cloud=local=="{}"||local==last;
  if(local!=remote&&!cloud&&remote!=last){
   Console.WriteLine("Different saves detected. Type CLOUD to restore GitHub or LOCAL to play this PC's save. Enter cancels.");
   foreach(string s in new[]{remote,local}){
    var d=json.Deserialize<Dictionary<string,int>>(s);
    Console.WriteLine((s==remote?"CLOUD":"LOCAL")+"   Coins "+d["Wallet"]+"   Kills "+d["WildKills"]);
   }
   string choice=Console.ReadLine();
   if(choice!="CLOUD"&&choice!="LOCAL")return;
   cloud=choice=="CLOUD";
  }
  if(local!=remote&&cloud){
   File.WriteAllText(Path.Combine(folder,DateTime.UtcNow.Ticks+".json"),local);
   Restore(remote);
   if(Read()!=remote)throw new Exception("Restore failed. Local backup saved.");
  }
  File.WriteAllText(stamp,remote);
  Console.WriteLine("Keep this window open. Wait for sync after quitting.");
  using(var p=Process.Start(Path.GetFullPath("TheHunter.exe")))p.WaitForExit();
  string after=Read();
  if(after!=remote)Push(after,sha);
  else Console.WriteLine("No changes to upload.");
 }
 static int Main(string[] args){
  bool first;
  using(var mutex=new Mutex(true,"Local\\HunterCloudPlay",out first)){
   if(!first)return 1;
   try{Run(args);return 0;}
   catch(Exception e){Console.WriteLine(e.Message+"\nUse SignIn.cmd to log in. Press Enter to close.");if(args.Length==0)Console.ReadLine();return 1;}
  }
 }
}
