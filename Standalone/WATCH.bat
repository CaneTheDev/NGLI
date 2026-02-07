@echo off
echo ========================================
echo NGLI Organogram - File Watcher
echo ========================================
echo.
echo This will watch for file changes and rebuild automatically.
echo The app will NOT auto-restart - you control when to run.
echo.
echo Press Ctrl+C to stop watching.
echo ========================================
echo.

REM Use dotnet watch to monitor file changes
dotnet watch build -c Release
