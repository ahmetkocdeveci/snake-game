@echo off
setlocal
cd /d "%~dp0"
powershell.exe -NoProfile -ExecutionPolicy Bypass -File "%~dp0scripts\build.ps1" -Run
if errorlevel 1 (
    echo.
    echo Oyun baslatilamadi. Yukaridaki hata mesajini kontrol edin.
    pause
    exit /b 1
)
