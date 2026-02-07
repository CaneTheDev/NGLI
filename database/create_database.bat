@echo off
echo Creating NGLI Structure Database...

REM Check if SQLite is installed
where sqlite3 >nul 2>nul
if %ERRORLEVEL% NEQ 0 (
    echo ERROR: SQLite3 not found!
    echo Please install SQLite from: https://www.sqlite.org/download.html
    echo Or use: winget install SQLite.SQLite
    pause
    exit /b 1
)

REM Create database
sqlite3 ngli_structure.db < ngli_structure.sql

if %ERRORLEVEL% EQU 0 (
    echo SUCCESS: Database created at ngli_structure.db
    echo.
    echo Next steps:
    echo 1. Copy ngli_structure.db to Unity/Assets/StreamingAssets/
    echo 2. Open Unity project
    echo 3. Press Play
) else (
    echo ERROR: Failed to create database
)

pause
