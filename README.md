# NGLI 3D Organogram

A lightweight 3D interactive visualization of the Next Generational Leap Industries (NGLI) corporate structure.

## Features

- **3D Bubble Visualization** - Companies displayed as colored spheres in 3D space
- **Hierarchical Layout** - Root (NGLI) at center, divisions orbiting, companies orbiting divisions
- **Interactive** - Click any bubble to see detailed company information
- **Smooth Navigation** - WASD movement, mouse look, scroll zoom
- **High Performance** - No physics engine, pure math-based positioning
- **SQLite Backend** - Easy to update company structure

## Quick Start

### 1. Create Database
```bash
cd database
# Windows
create_database.bat

# Mac/Linux
chmod +x create_database.sh
./create_database.sh
```

### 2. Open in Unity
- Unity 2022.3 LTS or newer
- Open the project folder
- Open `Scenes/MainScene`
- Press Play

### 3. Controls
- **WASD** - Move camera
- **Q/E** - Move up/down
- **Right-click + Drag** - Look around
- **Scroll** - Zoom in/out
- **Left-click bubble** - Show company info
- **ESC** - Close info panel
- **Shift** - Fast movement

## Project Structure

```
NGLI/
├── database/
│   ├── ngli_structure.sql      # Database schema + data
│   ├── ngli_structure.db       # Generated SQLite database
│   └── create_database.bat     # Database creation script
├── Unity/
│   └── Assets/
│       ├── Scripts/
│       │   ├── BubbleOrganogram.cs    # Main visualization logic
│       │   ├── CameraController.cs    # Camera movement
│       │   ├── CompanyData.cs         # Data model
│       │   ├── DatabaseManager.cs     # SQLite interface
│       │   ├── BubbleInteraction.cs   # Click handling
│       │   └── UIManager.cs           # Info panel
│       └── StreamingAssets/
│           └── ngli_structure.db      # Copy database here
└── SETUP_GUIDE.md                     # Detailed setup instructions
```

## Company Structure

### Root
- **NGLI** - Next Generational Leap Industries (Holding Company)

### Core Industrial Division (4 companies)
- **AfriVolt Systems** - Energy & Power
- **Titan Assembly** - Manufacturing
- **Verde Harvest** - Agriculture
- **Apex Engineering** - Infrastructure

### Service & Technology Division (3 companies)
- **Nexus Connectivity** - Telecommunications
- **Vitalis Health** - Healthcare
- **NGLI Institute** - R&D

### Financial & Legal Division (2 companies)
- **Private Bank** - Treasury & Investment
- **Legal & Audit** - Professional Services

### Support & Security Division (6 companies)
- **Aegis Defense** - Security & Intelligence
- **Velocity Logistics** - Supply Chain
- **Vanguard Procurement** - Global Sourcing
- **Estate One** - Real Estate
- **Synapse Systems** - IT & Cybersecurity
- **Echo Brandworks** - Marketing & Media

## Customization

### Add New Companies
Edit `database/ngli_structure.sql` and add:
```sql
INSERT INTO Companies (Name, ShortName, Type, Category, ParentID, Description, ColorHex) VALUES
('New Company', 'NewCo', 'Company', 'Core', 2, 'Description here', '#FF0000');
```

Then recreate the database and copy to Unity's StreamingAssets folder.

### Change Colors
Update the `ColorHex` column in the database (standard hex colors: #RRGGBB)

### Adjust Layout
In Unity, select `OrganogramManager` and modify:
- `Division Radius` - Distance of divisions from center
- `Company Radius` - Distance of companies from divisions
- `Bubble Size` - Size of company bubbles
- `Orbit Speed` - Rotation speed

## Performance

- **Target FPS**: 60+ (easily achievable)
- **No physics engine** - Pure mathematical positioning
- **Optimized rendering** - Minimal draw calls
- **Lightweight database** - <100KB

## Requirements

- Unity 2022.3 LTS or newer
- SQLite3 (for database creation)
- TextMeshPro (included in Unity)
- Mono.Data.Sqlite.dll (for Unity SQLite support)

## Build

1. File > Build Settings
2. Add current scene
3. Select platform (Windows/Mac/Linux)
4. Click Build
5. Executable will be ~50MB

## License

Proprietary - NGLI Internal Use

## Vision

This organogram represents a vertically integrated conglomerate inspired by South Korean Chaebols and Japanese Keiretsu models, adapted for the African economic landscape. The circular economy design ensures internal synergy and reduced external dependency.
