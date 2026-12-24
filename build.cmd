@echo off
setlocal
pushd "%~dp0" || exit /b 1
set "CSC=%WINDIR%\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
if not exist "%CSC%" (
  echo .NET Framework 4.8 x64 requis / required.
  exit /b 1
)
if not exist build mkdir build
set "FLAGS=/nologo /platform:x64 /codepage:65001 /langversion:5 /optimize+ /resource:Etoile.png,Etoile.png /r:System.Windows.Forms.dll /r:System.Drawing.dll /r:System.Management.dll"
"%CSC%" %FLAGS% /target:winexe /win32icon:Obsidian.ico /out:build\Obsidian.exe Apparence.cs Chrome.cs Diagnostic.cs Interface.cs Materiel.cs Mesure.cs MouseLab.cs Obsidian.cs Profils.cs Ressources.cs Scenes.cs Souris.cs
if errorlevel 1 exit /b 1
if /I "%~1"=="test" (
  "%CSC%" %FLAGS% /target:exe /main:TestSouris.Verification /out:build\Verification.exe Apparence.cs Chrome.cs Diagnostic.cs Interface.cs Materiel.cs Mesure.cs MouseLab.cs Obsidian.cs Profils.cs Ressources.cs Scenes.cs Souris.cs Verification.cs
  if errorlevel 1 exit /b 1
  build\Verification.exe
  if errorlevel 1 exit /b 1
)
echo OK build\Obsidian.exe
popd
exit /b 0
