@echo off
setlocal
pushd "%~dp0" || exit /b 1
set "CSC=%WINDIR%\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
if not exist "%CSC%" (
  echo .NET Framework 4.8 x64 requis / required.
  exit /b 1
)
if not exist build mkdir build
set "FLAGS=/nologo /platform:x64 /codepage:65001 /langversion:5 /optimize+ /resource:Etoile.png,Etoile.png /resource:Sabre.jpg,Sabre.jpg /resource:Ange.jpg,Ange.jpg /resource:Cristal.jpg,Cristal.jpg /resource:Eclat.jpg,Eclat.jpg /r:System.Windows.Forms.dll /r:System.Drawing.dll /r:System.Management.dll"
"%CSC%" %FLAGS% /target:winexe /win32icon:Obsidian.ico /out:build\Obsidian.exe Apparence.cs Chrome.cs Diagnostic.cs Interface.cs Materiel.cs Mesure.cs MouseLab.cs Obsidian.cs Profils.cs Ressources.cs Scenes.cs Souris.cs Score.cs Historique.cs Aide.cs Qualite.cs Traduction.cs Dashboard.cs Immersif.cs
if errorlevel 1 exit /b 1
if /I "%~1"=="test" (
  "%CSC%" %FLAGS% /target:exe /main:TestSouris.Verification /out:build\Verification.exe Apparence.cs Chrome.cs Diagnostic.cs Interface.cs Materiel.cs Mesure.cs MouseLab.cs Obsidian.cs Profils.cs Ressources.cs Scenes.cs Souris.cs Score.cs Historique.cs Aide.cs Qualite.cs Traduction.cs Dashboard.cs Immersif.cs Verification.cs
  if errorlevel 1 exit /b 1
  build\Verification.exe
  if errorlevel 1 exit /b 1
)
echo OK build\Obsidian.exe
popd
exit /b 0
