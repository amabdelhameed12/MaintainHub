@echo off
setlocal

echo ===========================================
echo MaintainHub - first-time setup
echo ===========================================

echo.
echo [1/5] Checking the dotnet-ef tool...
dotnet tool list --global | findstr /i "dotnet-ef" >nul || dotnet tool install --global dotnet-ef --version 8.*

echo.
echo [2/5] Restoring backend packages...
cd /d "%~dp0Backend"
dotnet restore
if errorlevel 1 goto :error

echo.
echo [3/5] Creating the initial database migration...
if exist "src\MaintainHub.Infrastructure\Migrations" (
    echo Migration already exists, skipping.
) else (
    dotnet ef migrations add InitialCreate -p src\MaintainHub.Infrastructure -s src\MaintainHub.WebAPI
    if errorlevel 1 goto :error
)

echo.
echo [4/5] Creating the database and applying the schema...
dotnet ef database update -p src\MaintainHub.Infrastructure -s src\MaintainHub.WebAPI
if errorlevel 1 goto :error

echo.
echo [5/5] Installing frontend packages (this can take a few minutes)...
cd /d "%~dp0Frontend"
call npm install
if errorlevel 1 goto :error

echo.
echo ===========================================
echo Setup complete. Run run-dev.bat to start the app.
echo ===========================================
pause
exit /b 0

:error
echo.
echo Something failed above - scroll up to see the error message.
pause
exit /b 1
