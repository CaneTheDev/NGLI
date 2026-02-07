@echo off
echo ========================================
echo NGLI Organogram - Quick Build and Run
echo ========================================
echo.

REM Check if source files have changed
set REBUILD_NEEDED=0

REM Check if build output exists
if not exist "bin\Release\net8.0\win-x64\NGLIOrganogram.dll" (
    echo No previous build found. Building...
    set REBUILD_NEEDED=1
    goto BUILD
)

REM Compare timestamps of source vs build output
for %%F in (*.cs *.csproj) do (
    for /f %%A in ('powershell -command "(Get-Item '%%F').LastWriteTime -gt (Get-Item 'bin\Release\net8.0\win-x64\NGLIOrganogram.dll').LastWriteTime"') do (
        if "%%A"=="True" (
            echo Changes detected in %%F
            set REBUILD_NEEDED=1
            goto BUILD
        )
    )
)

echo No changes detected. Skipping build.
goto RUN

:BUILD
echo.
echo Building project...
dotnet build -c Release --nologo -v quiet

if %ERRORLEVEL% NEQ 0 (
    echo.
    echo ========================================
    echo BUILD FAILED! Check errors above.
    echo ========================================
    pause
    exit /b 1
)

echo Build successful!

:RUN
echo.
echo Starting NGLI Organogram...
echo ========================================
echo.
dotnet run -c Release --no-build

echo.
echo ========================================
echo Application closed.
echo ========================================
pause
