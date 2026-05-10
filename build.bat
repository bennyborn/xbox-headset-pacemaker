@echo off
setlocal
cd /d "%~dp0"

if not exist dist mkdir dist

echo Generating pacemaker.ico...
(
  echo Add-Type -AssemblyName System.Drawing
  echo $bmp = New-Object System.Drawing.Bitmap^(32, 32^)
  echo $g = [System.Drawing.Graphics]::FromImage^($bmp^)
  echo $g.SmoothingMode = [System.Drawing.Drawing2D.SmoothingMode]::AntiAlias
  echo $g.Clear^([System.Drawing.Color]::Black^)
  echo $logo = [System.Drawing.Image]::FromFile^('%CD%\icon.png'^)
  echo $g.DrawImage^($logo, 0, 0, 32, 32^)
  echo $logo.Dispose^(^); $g.Dispose^(^)
  echo $pngMs = New-Object System.IO.MemoryStream
  echo $bmp.Save^($pngMs, [System.Drawing.Imaging.ImageFormat]::Png^)
  echo $bmp.Dispose^(^)
  echo $png = $pngMs.ToArray^(^); $pngMs.Dispose^(^)
  echo $fs = [System.IO.File]::Create^('%CD%\pacemaker.ico'^)
  echo $bw = New-Object System.IO.BinaryWriter^($fs^)
  echo $bw.Write^([Int16]0^); $bw.Write^([Int16]1^); $bw.Write^([Int16]1^)
  echo $bw.Write^([byte]32^); $bw.Write^([byte]32^)
  echo $bw.Write^([byte]0^); $bw.Write^([byte]0^)
  echo $bw.Write^([Int16]1^); $bw.Write^([Int16]32^)
  echo $bw.Write^([int]$png.Length^); $bw.Write^([int]22^)
  echo $bw.Write^($png^)
  echo $bw.Dispose^(^); $fs.Dispose^(^)
) > "%TEMP%\gen_ico.ps1"

powershell -NoProfile -ExecutionPolicy Bypass -File "%TEMP%\gen_ico.ps1"
del "%TEMP%\gen_ico.ps1"
if not exist pacemaker.ico (
  echo ERROR: Icon generation failed.
  exit /b 1
)

echo Compiling...
C:\Windows\Microsoft.NET\Framework\v4.0.30319\csc.exe ^
    /target:winexe /optimize ^
    /win32icon:pacemaker.ico ^
    /resource:icon.png,icon_png ^
    /out:dist\pacemaker.exe ^
    pacemaker.cs

set RESULT=%ERRORLEVEL%
del pacemaker.ico

if %RESULT% neq 0 (
  echo.
  echo ERROR: Compilation failed.
  exit /b %RESULT%
)

echo.
echo Done: dist\pacemaker.exe
