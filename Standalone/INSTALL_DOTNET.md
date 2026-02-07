# Install .NET SDK - Quick Guide

## Option 1: Direct Download (Recommended)

1. **Go to**: https://dotnet.microsoft.com/download/dotnet/8.0
2. **Click**: "Download .NET SDK x64" (the big button)
3. **Run** the installer (dotnet-sdk-8.0.xxx-win-x64.exe)
4. **Restart** your terminal/PowerShell after installation

## Option 2: Using winget (Windows Package Manager)

Open PowerShell as Administrator and run:
```powershell
winget install Microsoft.DotNet.SDK.8
```

Then restart your terminal.

## Verify Installation

After installing, open a NEW PowerShell window and run:
```powershell
dotnet --version
```

You should see something like: `8.0.xxx`

## Then Continue

Once dotnet is installed:
```bash
cd C:\Users\olowo\Downloads\Code\NGLI\Standalone
BUILD.bat
RUN.bat
```

---

## Alternative: Pre-built EXE (No .NET needed)

If you don't want to install .NET, I can create a version that uses Python instead (you probably have Python installed already).

Let me know which you prefer:
1. Install .NET (better performance, industry standard)
2. Use Python version (no installation needed if you have Python)
