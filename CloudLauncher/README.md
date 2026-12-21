# Cloud saves on Windows (optional)

`TheHunter.exe` saves on your own PC, and that is all most players need. This launcher is only for playing on **two PCs** and keeping the same coins, unlocks and story progress on both.

It stores your progress in a private GitHub repository called `TheHunterSaves`, in a file named `progress.json`. Graphics, sound and control settings stay on each PC.

## What you need

- The `v1.1-cloud` release files (private release)
- An internet connection
- A GitHub account with access to `TheHunterSaves`

## First time on a PC

1. Extract all the release files into one folder.
2. Run `SignIn.cmd` once. It opens GitHub in your browser and shows a short device code. Sign in and enter the code there.
3. You don't need to do this again on this PC.

## Every time you play

1. Start the game with `CloudPlay.exe`, not `TheHunter.exe`.
2. It downloads your latest progress, then opens the game.
3. When you quit the game, leave the console window open until it says it has finished uploading.

Only play on one PC at a time.

## If both PCs changed

If you played on both PCs without syncing, the launcher shows both versions and asks you to pick **CLOUD** or **LOCAL**. Before it replaces anything it keeps a backup in:

```
%LOCALAPPDATA%\Kala\HunterCloud
```

## Notes

- Running `TheHunter.exe` directly still works. It just plays with the saves on that PC.
- The Unity editor keeps its own separate saves.

## Building the launcher yourself

Compile it with the .NET Framework compiler:

```
csc /r:System.Web.Extensions.dll CloudPlay.cs
```

Put `CloudPlay.exe` and `SignIn.cmd` next to `TheHunter.exe`, and put the GitHub CLI (`gh.exe` and its LICENSE) in a `Tools` folder beside them.
