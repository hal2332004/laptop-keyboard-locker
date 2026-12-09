@echo off
setlocal
cd /d "%~dp0"

set "CSC=C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
if not exist "%CSC%" (
    echo [LOI] Khong tim thay csc.exe tai %CSC%
    exit /b 1
)

"%CSC%" /nologo /platform:x64 /target:winexe /optimize+ /win32icon:app.ico /out:"LaptopKeyboardLocker.exe" ^
    /reference:System.dll ^
    /reference:System.Core.dll ^
    /reference:System.Drawing.dll ^
    /reference:System.Windows.Forms.dll ^
    "LaptopKeyboardLocker.cs"

if %errorlevel% neq 0 (
    echo [LOI] Bien dich that bai!
    exit /b %errorlevel%
)

echo Bien dich thanh cong: LaptopKeyboardLocker.exe
