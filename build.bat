@echo off
setlocal
set CSC="C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
if not exist %CSC% set CSC="C:\Windows\Microsoft.NET\Framework\v4.0.30319\csc.exe"
if not exist %CSC% (
    echo C# compiler csc.exe not found.
    exit /b 1
)

if not exist "%~dp0bin\Release" mkdir "%~dp0bin\Release"
del /q "%~dp0bin\Release\*" 2>nul

%CSC% /nologo /target:winexe /optimize+ /platform:anycpu ^
  /out:"%~dp0bin\Release\CenterSnap.exe" ^
  /win32icon:"%~dp0Resources\CenterSnap.ico" ^
  /win32manifest:"%~dp0app.manifest" ^
  /r:System.dll /r:System.Core.dll /r:System.Drawing.dll /r:System.Windows.Forms.dll ^
  "%~dp0*.cs" "%~dp0Controls\*.cs" "%~dp0Properties\*.cs"

if %errorlevel% neq 0 exit /b %errorlevel%
echo Build succeeded: "%~dp0bin\Release\CenterSnap.exe"
endlocal
