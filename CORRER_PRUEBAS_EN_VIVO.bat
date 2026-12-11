@echo off
chcp 65001 >nul
cd /d "%~dp0"
title Pruebas JUnit en vivo - SistemaHotel
set "PATH=%USERPROFILE%\Desktop\hotel-pruebas-reserva\tools\apache-maven-3.9.9\bin;%PATH%"
for /f %%i in ('powershell -NoProfile -Command "Get-Date -Format yyyyMMddHHmm"') do set "CICLO=vivo%%i"
echo ==============================================================
echo  SistemaHotel - 24 pruebas JUnit de caja negra (ciclo %CICLO%)
echo  Espere unos 40 segundos...
echo ==============================================================
".venv\Scripts\python.exe" tools\run_junit.py --cycle %CICLO%
echo.
echo Abriendo la carpeta de evidencias...
explorer "docs\proyecto_final\evidencias\%CICLO%"
pause
