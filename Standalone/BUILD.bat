@echo off
echo Building NGLI Organogram...
echo.

dotnet restore
dotnet build -c Release

echo.
echo Build complete! Run with: dotnet run
echo.
echo To create standalone EXE:
echo dotnet publish -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true
echo.
pause
