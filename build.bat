@echo off
setlocal
set "GAME=%~1"
if "%GAME%"=="" set "GAME=C:\Program Files (x86)\Steam\steamapps\common\Pathfinder Kingmaker"
if exist "%GAME%\Kingmaker.exe" goto :found
echo Game not found at: "%GAME%"
set /p "GAME=Enter full path to the Pathfinder Kingmaker folder: "
set "GAME=%GAME:"=%"
:found
if not exist "%GAME%\Kingmaker.exe" (
  echo ERROR: Kingmaker.exe not found in "%GAME%"
  pause
  exit /b 1
)
set "UMM=%GAME%\Kingmaker_Data\Managed\UnityModManager\UnityModManager.dll"
if not exist "%UMM%" set "UMM=%GAME%\Kingmaker_Data\Managed\UnityModManager.dll"
if not exist "%UMM%" (
  echo ERROR: UnityModManager.dll not found. Install Unity Mod Manager into the game first.
  pause
  exit /b 1
)
echo Game: "%GAME%"
where dotnet >nul 2>nul
if errorlevel 1 (
  echo ERROR: dotnet not found. Install .NET SDK 8 or newer, then run again.
  pause
  exit /b 1
)
echo Building... please wait.
dotnet build "%~dp0PortraitPackLocalizer.csproj" -c Release -p:KingmakerPath="%GAME%" > "%~dp0build_log.txt" 2>&1
set "RC=%errorlevel%"
type "%~dp0build_log.txt"
if not "%RC%"=="0" (
  echo.
  echo BUILD FAILED. See build_log.txt.
) else (
  echo.
  echo DONE. Mod installed to "%GAME%\Mods\PortraitPackLocalizer"
)
pause