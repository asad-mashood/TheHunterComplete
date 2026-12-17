@echo off
cd /d "%~dp0"
Tools\gh.exe auth login --hostname github.com --git-protocol https --web --skip-ssh-key
pause
