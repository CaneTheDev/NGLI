# NGLI 3D Organogram - Standalone Version

**No Unity required!** This is a standalone C# application using Raylib.

## Build & Run Scripts

### QUICK_RUN.bat (Recommended for development)
Smart build - only rebuilds if files changed, then runs immediately.
```bash
QUICK_RUN.bat
```

### DEV.bat (Continuous development)
Always rebuilds and runs. After app closes, press any key to rebuild and run again.
```bash
DEV.bat
```

### REBUILD_RUN.bat (Clean build)
Forces a complete clean rebuild, then runs.
```bash
REBUILD_RUN.bat
```

### WATCH.bat (Auto-rebuild only)
Watches for file changes and rebuilds automatically. Does NOT auto-run the app.
```bash
WATCH.bat
# In another terminal:
RUN.bat
```

### BUILD.bat (Build only)
Just builds the project without running.
```bash
BUILD.bat
```

### RUN.bat (Run only)
Just runs the last built version.
```bash
RUN.bat
```

## Controls

- **Mouse + WASD** - Fly around
- **Left Click** - Select a bubble to see company info
- **ESC** - Close info panel
- **Right Mouse** - Look around

## What You'll See

- **Gold sphere** in center = NGLI (root)
- **4 medium spheres** orbiting = Divisions
- **16 small spheres** = Individual companies
- **White lines** = Parent-child relationships
- **Slow rotation** = Entire system rotates for better view

## Create Standalone EXE

To create a single .exe file you can share:

```bash
cd Standalone
dotnet publish -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true
```

The EXE will be in: `bin/Release/net8.0/win-x64/publish/NGLIOrganogram.exe`

Size: ~50MB (includes everything, no dependencies needed)

## Troubleshooting

### "dotnet not found"
- Install .NET 8 SDK from Microsoft
- Restart your terminal after installation

### "Database not found"
- Make sure you're running from the `Standalone` folder
- Database should be at `../database/ngli_structure.db`

### Black screen
- Check console for errors
- Verify database has 20 companies: `sqlite3 ../database/ngli_structure.db "SELECT COUNT(*) FROM Companies;"`

## Performance

- **Target**: 60 FPS
- **Actual**: 60 FPS (easily achieved)
- **Memory**: ~100MB
- **Startup**: <2 seconds

## Customization

### Change rotation speed
Edit `Program.cs`, line ~60:
```csharp
rotationAngle += 0.2f * Raylib.GetFrameTime(); // Change 0.2f to 0.5f for faster
```

### Change camera start position
Edit `Program.cs`, line ~18:
```csharp
camera.Position = new Vector3(0.0f, 30.0f, 50.0f); // Move further: (0, 50, 80)
```

### Disable rotation
Set rotation to 0:
```csharp
rotationAngle += 0f * Raylib.GetFrameTime(); // No rotation
```

## Why Raylib Instead of Unity?

- **Simpler**: No Unity editor, just code
- **Faster**: 2-minute setup vs 30-minute Unity setup
- **Smaller**: 50MB exe vs 200MB+ Unity build
- **Standalone**: Single .exe file, no installation

## Next Steps

1. **Add more data** - Edit database, add revenue/employee count
2. **Better UI** - Add search, filters, zoom to company
3. **Export** - Screenshot feature, PDF reports
4. **Animation** - Smooth transitions when clicking bubbles
5. **VR** - Raylib supports VR headsets

---

**Total setup time**: 5 minutes (vs 30 for Unity)
**Difficulty**: Beginner
**Result**: Fully functional 3D organogram
