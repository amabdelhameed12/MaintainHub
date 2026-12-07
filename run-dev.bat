@echo off
echo Starting MaintainHub Backend and Frontend in separate windows...

start "MaintainHub Backend" cmd /k "cd /d "%~dp0Backend\src\MaintainHub.WebAPI" && dotnet watch run --non-interactive"
start "MaintainHub Frontend" cmd /k "cd /d "%~dp0Frontend" && npm start"

echo.
echo Backend:  http://localhost:5080/swagger
echo Frontend: http://localhost:4200
echo.
echo (Two new windows opened - closing them stops the app. This window can be closed.)
