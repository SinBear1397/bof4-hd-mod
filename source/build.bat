@echo off
rem Builds bof4hd.dll, ddraw.dll and the installer into source\out. Needs only the .NET Framework 4 that Windows has.
setlocal
cd /d "%~dp0"
set F=%WINDIR%\Microsoft.NET\Framework\v4.0.30319
if not exist out mkdir out
"%F%\csc.exe" /nologo /optimize /unsafe /target:library /platform:x86 /out:out\bof4hd.dll addon\bof4hd.cs addon\smooth.cs || exit /b 1
"%F%\ilasm.exe" /nologo /quiet /dll /output:out\ddraw.dll addon\ddraw.il || exit /b 1
"%F%\csc.exe" /nologo /optimize /target:winexe /platform:anycpu "/out:out\BoF4 HD Mod Installer.exe" /win32icon:installer\bof4.ico /win32manifest:installer\app.manifest /resource:installer\logo_left.png,logo.png /r:System.IO.Compression.dll /r:System.IO.Compression.FileSystem.dll installer\Installer.cs || exit /b 1
echo Done: source\out
