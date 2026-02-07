# NGLI 3D Organogram - Complete Setup Guide

## Prerequisites

- Unity Hub installed
- Unity 2022.3 LTS or newer
- SQLite3 command-line tool (for database creation)

## Step-by-Step Setup

### Part 1: Database Creation (5 minutes)

1. **Install SQLite** (if not already installed)
   ```bash
   # Windows (using winget)
   winget install SQLite.SQLite
   
   # Or download from: https://www.sqlite.org/download.html
   ```

2. **Create the Database**
   ```bash
   cd database
   sqlite3 ngli_structure.db < ngli_structure.sql
   ```
   
   Or on Windows, double-click `create_database.bat`

3. **Verify Database**
   ```bash
   sqlite3 ngli_structure.db "SELECT COUNT(*) FROM Companies;"
   # Should return: 20
   ```

### Part 2: Unity Project Setup (10 minutes)

1. **Create New Unity Project**
   - Open Unity Hub
   - Click "New Project"
   - Select "3D (Core)" template
   - Name: "NGLI_Organogram"
   - Location: Choose your preferred location
   - Click "Create Project"

2. **Import TextMeshPro**
   - Window > TextMeshPro > Import TMP Essential Resources
   - Click "Import"

3. **Install SQLite for Unity**
   
   **Method A: NuGet Package (Recommended)**
   - Download NuGetForUnity from: https://github.com/GlitchEnzo/NuGetForUnity
   - Install package
   - Search for "System.Data.SQLite"
   - Install

   **Method B: Manual DLL**
   - Download Mono.Data.Sqlite.dll
   - Create folder: `Assets/Plugins/`
   - Copy DLL to Plugins folder

4. **Copy Project Files**
   ```
   Copy from this repo:
   Unity/Assets/Scripts/*.cs → YourUnityProject/Assets/Scripts/
   database/ngli_structure.db → YourUnityProject/Assets/StreamingAssets/
   ```

### Part 3: Scene Setup (10 minutes)

1. **Setup Main Camera**
   - Select "Main Camera" in Hierarchy
   - Add Component > CameraController
   - Set Position: (0, 30, -50)
   - Set Rotation: (30, 0, 0)

2. **Create Organogram Manager**
   - Right-click Hierarchy > Create Empty
   - Name: "OrganogramManager"
   - Add Component > BubbleOrganogram
   - Add Component > DatabaseManager
   - In DatabaseManager, set Database Name: "ngli_structure.db"

3. **Setup Lighting**
   - Select Directional Light
   - Set Rotation: (50, -30, 0)
   - Set Intensity: 1.5

4. **Create UI Panel**
   - Right-click Hierarchy > UI > Canvas
   - Right-click Canvas > UI > Panel
   - Name panel: "InfoPanel"
   - Set Panel color: Semi-transparent black (0, 0, 0, 200)
   - Anchor: Middle-Right
   - Width: 400, Height: 600

5. **Add UI Text Elements**
   - Right-click InfoPanel > UI > TextMeshPro - Text
   - Create 3 text objects:
     - "CompanyNameText" (large, bold)
     - "CompanyTypeText" (medium, italic)
     - "DescriptionText" (small, wrapped)
   
6. **Add Close Button**
   - Right-click InfoPanel > UI > Button - TextMeshPro
   - Name: "CloseButton"
   - Position: Top-right of panel
   - Text: "X"

7. **Setup UI Manager**
   - Right-click Hierarchy > Create Empty
   - Name: "UIManager"
   - Add Component > UIManager
   - Drag UI elements to inspector slots:
     - Info Panel → InfoPanel
     - Company Name Text → CompanyNameText
     - Company Type Text → CompanyTypeText
     - Description Text → DescriptionText
     - Close Button → CloseButton

8. **Configure BubbleOrganogram**
   - Select OrganogramManager
   - In BubbleOrganogram component:
     - Division Radius: 15
     - Company Radius: 30
     - Bubble Size: 1
     - Division Bubble Size: 1.5
     - Root Bubble Size: 3
     - Orbit Speed: 5
     - Enable Rotation: ✓

### Part 4: Test Run (2 minutes)

1. **Press Play**
   - You should see:
     - Gold sphere in center (NGLI)
     - 4 colored division spheres orbiting
     - 16 company spheres orbiting divisions
     - White lines connecting hierarchy

2. **Test Controls**
   - WASD to move
   - Right-click + drag to look around
   - Scroll to zoom
   - Click a bubble to see info
   - ESC to close info panel

### Part 5: Build (Optional)

1. **Build Settings**
   - File > Build Settings
   - Platform: Windows/Mac/Linux
   - Click "Add Open Scenes"
   - Click "Build"
   - Choose output folder

2. *


2. **Copy Database**
   - Copy `database/ngli_structure.db` to build folder

## Troubleshooting

### Database Not Found
- Ensure `ngli_structure.db` is in `Assets/StreamingAssets/`
- Check DatabaseManager path in Unity Inspector

### No Bubbles Appearing
- Check Console for errors
- Verify database has 20 companies: `sqlite3 ngli_structure.db "SELECT COUNT(*) FROM Companies;"`
- Ensure OrganogramManager has both BubbleOrganogram and DatabaseManager components

### SQLite DLL Missing
- Download Mono.Data.Sqlite.dll
- Place in `Assets/Plugins/`
- Restart Unity

### UI Not Showing
- Verify UIManager has all references assigned
- Check Canvas is set to "Screen Space - Overlay"
- Ensure InfoPanel is child of Canvas

### Performance Issues
- Disable "Enable Rotation" in BubbleOrganogram
- Reduce bubble count in database
- Lower quality settings in Unity

## Advanced Customization

### Change Orbit Pattern
Edit `BubbleOrganogram.cs`, modify the angle calculation:
```csharp
// Spiral pattern instead of circle
float angle = (360f / divisions.Count) * i * Mathf.Deg2Rad;
float radius = divisionRadius + (i * 2); // Increases with each division
```

### Add Animation
In `BubbleOrganogram.cs` Update method:
```csharp
// Pulse animation
float scale = 1f + Mathf.Sin(Time.time * 2f) * 0.1f;
bubble.transform.localScale = Vector3.one * bubbleSize * scale;
```

### Custom Colors by Category
Edit SQL to use category-based colors:
```sql
-- Core = Orange shades
-- Service = Purple shades
-- Financial = Gold shades
-- Support = Green shades
```

## Next Steps

1. **Add More Data** - Extend database with revenue, employee count, etc.
2. **Advanced UI** - Show financial metrics, org charts within companies
3. **Search Function** - Filter/search companies by name or category
4. **Export** - Generate reports or screenshots
5. **VR Support** - Add VR camera rig for immersive experience

## Credits

- **Concept**: NGLI Strategic Planning
- **Database Design**: Based on Chaebol/Keiretsu models
- **Implementation**: Unity + C# + SQLite

---

**Total Setup Time**: ~30 minutes
**Difficulty**: Beginner-Intermediate
**Result**: Fully interactive 3D corporate organogram
