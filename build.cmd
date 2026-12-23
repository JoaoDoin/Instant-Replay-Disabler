@echo off
cd /d "%~dp0"
setlocal
set "fx=%WINDIR%\Microsoft.NET\Framework64\v4.0.30319"
"%fx%\csc.exe" /nologo /codepage:65001 /unsafe /platform:x64 /nowarn:0649 /target:winexe /win32icon:Replay.ico /win32manifest:app.manifest /out:InstantReplayDisabler.exe /r:"%fx%\WPF\PresentationFramework.dll" /r:"%fx%\WPF\PresentationCore.dll" /r:"%fx%\WPF\WindowsBase.dll" /r:System.Xaml.dll /resource:LICENSE,LICENSE Main.cs Driver.cs AssemblyInfo.cs
exit /b %errorlevel%
