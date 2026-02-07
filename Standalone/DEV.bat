@echo off
echo ========================================
echo NGLI Organogram - Development Mode
echo ========================================
echo.
echo This will:
echo 1. Always rebuild (even if no changes)
echo 2. Run immediately after build
echo 3. Show detailed build output
echo.
echo Press Ctrl+C to stop, or
pause

:LOOP
cls
echo ========================================
echo Building...
echo ========================================
dotnet build -c Release

if %ERRORLEVEL% NEQ 0 (
    echo.
    echo BUILD FAILED! Fix errors and press any key to retry...
    pause
    goto LOOP
)

echo.
echo ========================================
echo Build successful! Starting app...
echo ========================================
echo.

dotnet run -c Release --no-build

echo.
echo ========================================
echo App closed. Press any key to rebuild and run again...
echo Or press Ctrl+C to exit.
echo ========================================
pause
goto LOOP
