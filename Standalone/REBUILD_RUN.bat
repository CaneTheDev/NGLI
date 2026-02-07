@echo off
echo ========================================
echo NGLI Organogram - Force Rebuild and Run
echo ========================================
echo.

echo Cleaning previous build...
dotnet clean -c Release --nologo -v quiet

echo.
echo Building project...
dotnet build -c Release --nologo

if %ERRORLEVEL% NEQ 0 (
    echo.
    echo ========================================
    echo BUILD FAILED! Check errors above.
    echo ========================================
    pause
    exit /b 1
)

echo.
echo Build successful! Starting app...
echo ========================================
echo.

dotnet run -c Release --no-build

echo.
echo ========================================
echo Application closed.
echo ========================================
pause
