@echo off
echo Fixing NuGet configuration...
echo.

REM Clear NuGet cache
dotnet nuget locals all --clear

REM Add NuGet source
dotnet nuget add source https://api.nuget.org/v3/index.json -n nuget.org

REM List sources to verify
echo.
echo Current NuGet sources:
dotnet nuget list source

echo.
echo Done! Now try BUILD.bat again
pause
