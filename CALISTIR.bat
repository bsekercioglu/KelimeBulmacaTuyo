@echo off
echo Kelime Bulmaca Tuyo Sistemi Baslatiliyor...
echo.

cd /d "%~dp0"
dotnet run --urls "http://localhost:8080"

pause
