# Windows cloud saves

Download the private v1.1-cloud release and extract everything. Open Ultra. Run SignIn.cmd once on each new PC as asad-mashood using the browser device code. Launch CloudPlay.exe every time. Keep the console open until it finishes after quitting. Only play on one PC at a time. Internet required. TheHunter.exe alone plays locally. Unity Editor uses its own local preferences.

Progress is stored in private TheHunterSaves/progress.json. If both devices changed, select CLOUD or LOCAL after comparing the two. Local backups before restore are in %LOCALAPPDATA%/Kala/HunterCloud. Graphics, sound and controls stay local.

To edit the Unity project, clone asad-mashood/TheHunterComplete and add the clone folder from disk in Unity Hub 6000.0.85f2. Open Assets/Scenes/Jungle.unity. Pull changes before editing and commit and push afterwards.

Build the Windows launcher with .NET Framework csc /r:System.Web.Extensions.dll CloudPlay.cs and place the executable and SignIn.cmd beside TheHunter.exe with GitHub CLI gh.exe and its LICENSE in Tools.
