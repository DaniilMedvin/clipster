@echo off
rem Installs Clipster for the current user: program and autostart. ASCII only: cmd garbles UTF-8
setlocal
set "source=%~dp0clipster.exe"
set "folder=%LOCALAPPDATA%\Programs\Clipster"

if not exist "%source%" (
  echo clipster.exe not found. Extract the whole zip archive first.
  pause
  exit /b 1
)

if not exist "%folder%" mkdir "%folder%"
copy /y "%source%" "%folder%\clipster.exe" >nul
if errorlevel 1 (
  echo Could not copy clipster.exe. Exit Clipster from the tray menu and try again.
  pause
  exit /b 1
)

reg add "HKCU\Software\Microsoft\Windows\CurrentVersion\Run" /v Clipster /t REG_SZ /d "\"%folder%\clipster.exe\" --hidden" /f >nul
if errorlevel 1 (
  echo Could not enable autostart.
  pause
  exit /b 1
)

start "" "%folder%\clipster.exe"
echo Done. Press Ctrl+Shift+B to open Clipster.
