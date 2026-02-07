# NGLI 3D Organogram

Interactive 3D visualization of the Next Generational Leap Industries corporate structure.

## Quick Setup (Unity)

### 1. Create the Database

```bash
# Navigate to database folder
cd database

# Create the SQLite database
sqlite3 ngli_structure.db < ngli_structure.sql
```

### 2. Unity Setup

1. **Create New Unity Project**
   - Open Unity Hub
   - Create new 3D project (Core or URP)
   - Name it "NGLI_Organogram"

2. **Copy Scripts**
   - Copy all files from `Unity/Assets/Scripts/` to your Unity project's `Assets/Scripts/` folder

3. **Install SQLite for Unity**
   - Download `Mono.Data.Sqlite.dll` 
   - Place in `Assets/Plugins/`
   - Or use Unity Package Manager to install SQLite

4. **Copy Database**
   - Create `Assets/StreamingAssets/` folder
   - Copy `database/ngli_structure.db` to `StreamingAssets/`

5. **Setup Scene**
   - Create empty GameObject named "OrganogramManager"
   - Attach `BubbleOrganogram.cs` script
   - Attach `DatabaseManager.cs` script
   - Create Canvas with UI panel (for company info)
   - Create GameObject named "UIManager" with `UIManager.cs`
   - Link UI elements in inspector

6. **Setup Camera**
   - Select Main Camera
   - Attach `CameraController.cs`
   - Position at (0, 30, -50)
   - Rotate to look at origin

### 3. Controls

- **WASD** - Move camera
- **Q/E** - Move up/down
- **Shift** - Fast movement
- **Right Mouse** - Free look
- **Scroll** - Zoom
- **Left Click** - Select bubble (show info)
- **ESC** - Close info panel

## Structure

```
NGLI (Root - Gold Sun)
├── Core Industrial Division (Orange)
│   ├── AfriVolt Systems (Energy)
│   ├── Titan Assembly (Manufacturing)
│   ├── Verde Harvest (Agriculture)
│   └── Apex Engineering (Infrastructure)
├── Service & Technology Division (Purple)
│   ├── Nexus Connectivity (Telecoms)
│   ├── Vitalis Health (Healthcare)
│   └── NGLI Institute (R&D)
├── Financial & Legal Division (Gold)
│   ├── Private Bank (Treasury)
│   └── Legal & Audit
└── Support & Security Division (Green)
    ├── Aegis Defense (Security)
    ├── Velocity Logistics
    ├── Vanguard Procurement
    ├── Estate One (Real Estate)
    ├── Synapse Systems (IT)
    └── Echo Brandworks (Marketing)
```

## Performance

- **No Physics Engine** - Pure math positioning
- **GPU Instancing** - All bubbles rendered in minimal draw calls
- **Target: 60+ FPS** with 20 companies
- **Lightweight** - ~5MB executable (without Unity runtime)

## Customization

Edit `BubbleOrganogram.cs`:
- `divisionRadius` - Distance of divisions from center
- `companyRadius` - Distance of companies from divisions
- `orbitSpeed` - Rotation speed
- `bubbleSize` - Size of company bubbles

## Database Schema

See `database/ngli_structure.sql` for full structure.

Add new companies:
```sql
INSERT INTO Companies (Name, ShortName, Type, Category, ParentID, Description, ColorHex) 
VALUES ('New Company', 'NewCo', 'Company', 'Core', 2, 'Description', '#FF0000');
```

## Next Steps

- Add search functionality
- Implement zoom-to-company feature
- Add synergy lines (show inter-company relationships)
- Export to WebGL for browser viewing
- Add financial data visualization (revenue as bubble size)
