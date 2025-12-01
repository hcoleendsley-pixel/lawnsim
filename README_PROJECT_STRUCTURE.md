# Unity Project Structure - Lawn Care Simulator
## Complete Setup Guide and File Organization

---

## PROJECT CREATION

### Step 1: Create New Unity Project

1. Open **Unity Hub**
2. Click **New Project**
3. Select **Universal Render Pipeline (URP)** template
4. Project Name: **LawnCareSimulator**
5. Location: Choose your development folder
6. Unity Version: **2022.3 LTS** (Long Term Support)
7. Click **Create Project**

### Step 2: Configure for Android

1. **File → Build Settings**
2. Select **Android** platform
3. Click **Switch Platform**
4. **Player Settings** button:
   - Company Name: [Your Company]
   - Product Name: Lawn Care Simulator
   - Package Name: com.[yourcompany].lawncares simulator
   - Version: 0.1.0
   - Minimum API Level: **Android 8.0 'Oreo' (API 26)**
   - Target API Level: **Automatic (highest installed)**
   - Scripting Backend: **IL2CPP**
   - Target Architectures: **ARM64** (required for Google Play)

---

## FOLDER STRUCTURE

```
Assets/
├── _Project/                          # Main project files
│   ├── Scenes/                        # Unity scenes
│   │   ├── MainMenu.unity
│   │   ├── Gameplay.unity
│   │   ├── Tutorial.unity
│   │   └── Testing.unity              # For development testing
│   │
│   ├── Scripts/                       # All C# scripts
│   │   ├── Core/                      # Core game systems
│   │   │   ├── GameManager.cs         # Singleton game controller
│   │   │   ├── TimeSystem.cs          # Tick-based time management
│   │   │   ├── SaveManager.cs         # Save/load functionality
│   │   │   └── EventSystem.cs         # Global event bus
│   │   │
│   │   ├── Simulation/                # Simulation logic
│   │   │   ├── Data/                  # Data classes
│   │   │   │   ├── GrassCellState.cs
│   │   │   │   ├── SoilCellState.cs
│   │   │   │   ├── WeatherState.cs
│   │   │   │   ├── GrassSpeciesData.cs
│   │   │   │   └── WeedSpeciesData.cs
│   │   │   │
│   │   │   ├── Systems/               # Simulation systems
│   │   │   │   ├── PlantGrowthSystem.cs
│   │   │   │   ├── WeatherSystem.cs
│   │   │   │   ├── SoilSystem.cs
│   │   │   │   ├── LightingSystem.cs
│   │   │   │   ├── WeedSystem.cs
│   │   │   │   └── TimeLapseSystem.cs
│   │   │   │
│   │   │   ├── Grids/                 # Grid management
│   │   │   │   ├── LawnGrid.cs
│   │   │   │   ├── SoilGrid.cs
│   │   │   │   └── GridUtilities.cs
│   │   │   │
│   │   │   └── Calculators/           # Math/calculation utilities
│   │   │       ├── GrowthCalculator.cs
│   │   │       ├── SunPositionCalculator.cs
│   │   │       ├── EVapotranspirationCalculator.cs
│   │   │       └── ShadowCalculator.cs
│   │   │
│   │   ├── Rendering/                 # Visualization
│   │   │   ├── GrassRenderer.cs       # Instanced grass rendering
│   │   │   ├── SoilRenderer.cs
│   │   │   ├── LODManager.cs          # Level of detail
│   │   │   └── CameraController.cs
│   │   │
│   │   ├── UI/                        # User interface
│   │   │   ├── MainMenuUI.cs
│   │   │   ├── GameplayUI.cs
│   │   │   ├── TimeLapseUI.cs
│   │   │   ├── ToolSelectionUI.cs
│   │   │   ├── StatsDisplayUI.cs
│   │   │   └── TutorialUI.cs
│   │   │
│   │   ├── Input/                     # Input handling
│   │   │   ├── TouchController.cs
│   │   │   └── InputManager.cs
│   │   │
│   │   ├── Actions/                   # User actions
│   │   │   ├── BaseAction.cs
│   │   │   ├── WaterAction.cs
│   │   │   ├── MowAction.cs
│   │   │   ├── FertilizeAction.cs
│   │   │   ├── HerbicideAction.cs
│   │   │   └── ActionExecutor.cs
│   │   │
│   │   └── Utilities/                 # Helper scripts
│   │       ├── Singleton.cs           # Generic singleton pattern
│   │       ├── ObjectPool.cs          # Object pooling
│   │       ├── MathUtils.cs
│   │       └── DebugTools.cs
│   │
│   ├── Prefabs/                       # Reusable game objects
│   │   ├── UI/
│   │   │   ├── ButtonStandard.prefab
│   │   │   ├── Popup.prefab
│   │   │   └── ToolButton.prefab
│   │   ├── Effects/
│   │   │   ├── WaterParticles.prefab
│   │   │   ├── GrassClippings.prefab
│   │   │   └── FertilizerSpread.prefab
│   │   └── Objects/
│   │       ├── Tree.prefab
│   │       └── Sprinkler.prefab
│   │
│   ├── Materials/                     # Unity materials
│   │   ├── Grass_Healthy.mat
│   │   ├── Grass_Stressed.mat
│   │   ├── Soil.mat
│   │   └── Water.mat
│   │
│   ├── Shaders/                       # Custom shaders
│   │   ├── Grass.shadergraph
│   │   ├── Soil.shadergraph
│   │   └── InstancedGrass.shader      # HLSL shader for grass
│   │
│   ├── Textures/                      # Images/textures
│   │   ├── Grass/
│   │   │   ├── grass_blade.png
│   │   │   ├── grass_texture.png
│   │   │   └── grass_normal.png
│   │   ├── Soil/
│   │   │   ├── soil_dry.png
│   │   │   ├── soil_wet.png
│   │   │   └── soil_normal.png
│   │   ├── UI/
│   │   │   ├── icons/
│   │   │   └── backgrounds/
│   │   └── Effects/
│   │       ├── water_droplet.png
│   │       └── grass_clipping.png
│   │
│   ├── Models/                        # 3D models
│   │   ├── lawn_mower.fbx
│   │   ├── tree_oak.fbx
│   │   ├── sprinkler.fbx
│   │   └── tools/
│   │       ├── watering_can.fbx
│   │       └── spreader.fbx
│   │
│   ├── Audio/                         # Sound effects & music
│   │   ├── SFX/
│   │   │   ├── mower_running.wav
│   │   │   ├── water_spray.wav
│   │   │   └── ui_click.wav
│   │   └── Music/
│   │       ├── menu_theme.ogg
│   │       └── gameplay_ambient.ogg
│   │
│   └── Resources/                     # Runtime-loadable assets
│       ├── Data/                      # JSON data files
│       │   ├── GrassSpecies/
│       │   │   ├── kentucky_bluegrass.json
│       │   │   ├── bermuda_grass.json
│       │   │   ├── tall_fescue.json
│       │   │   ├── perennial_ryegrass.json
│       │   │   └── fine_fescue.json
│       │   │
│       │   ├── WeedSpecies/
│       │   │   ├── dandelion.json
│       │   │   ├── crabgrass.json
│       │   │   └── clover.json
│       │   │
│       │   ├── ClimateRegions/
│       │   │   ├── cool_season_north.json
│       │   │   ├── warm_season_south.json
│       │   │   └── transition_zone.json
│       │   │
│       │   ├── Fertilizers/
│       │   │   ├── fertilizers.json
│       │   │   └── herbicides.json
│       │   │
│       │   └── Challenges/
│       │       └── challenges.json
│       │
│       └── Localization/              # Future: multiple languages
│           └── en-US.json
│
├── Plugins/                           # Third-party plugins & Android libs
│   └── Android/
│       └── (Android-specific libraries)
│
├── StreamingAssets/                   # Files copied as-is to build
│   └── (Large data files if needed)
│
├── Settings/                          # Project settings
│   ├── URP-HighQuality.asset          # URP renderer settings
│   ├── URP-MediumQuality.asset
│   └── URP-LowQuality.asset
│
└── Editor/                            # Editor-only scripts
    ├── SpeciesDataEditor.cs           # Custom editor for species data
    ├── LawnGridEditor.cs              # Visual grid editor
    └── BuildAutomation.cs             # Automated build scripts

Packages/                              # Package Manager dependencies
├── manifest.json                      # Package list
└── packages-lock.json

ProjectSettings/                       # Unity project settings
├── ProjectSettings.asset
├── QualitySettings.asset
├── TagManager.asset
└── (other settings)
```

---

## REQUIRED UNITY PACKAGES

### Install via Package Manager (Window → Package Manager)

**Essential:**
1. **Universal RP** (included in template)
2. **TextMeshPro** - Better text rendering
3. **Input System** - Modern input handling
4. **Cinemachine** - Camera management
5. **Unity UI** - UI framework

**Performance:**
6. **Burst** - SIMD compiler for math-heavy code
7. **Collections** - High-performance collections
8. **Jobs** - Multi-threading system
9. **Mathematics** - Optimized math library

**Mobile:**
10. **Mobile Notifications** - Push notifications
11. **In-App Purchasing** - IAP support (if monetizing)

**Testing:**
12. **Test Framework** - Unit testing
13. **Performance Testing Extension** - Performance benchmarks

**Optional:**
14. **ProBuilder** - 3D modeling in Unity (for prototyping)
15. **Shader Graph** - Visual shader creation

---

## INITIAL SETUP CHECKLIST

### Graphics Settings

1. **Edit → Project Settings → Graphics**
   - Scriptable Render Pipeline: Select URP asset
   - Tier Settings: Configure for mobile

2. **Edit → Project Settings → Quality**
   - Delete excess quality levels, keep 3:
     - Low (for old devices)
     - Medium (default)
     - High (for flagships)
   - Set Medium as default for Android

3. **URP Asset Settings:**
   - Create 3 URP assets (Right-click → Create → Rendering → URP Asset)
   - **URP-LowQuality:**
     - Render Scale: 0.75
     - Shadow Distance: 20
     - Soft Shadows: Off
     - MSAA: Off
   - **URP-MediumQuality:**
     - Render Scale: 1.0
     - Shadow Distance: 50
     - Soft Shadows: On
     - MSAA: 2x
   - **URP-HighQuality:**
     - Render Scale: 1.0
     - Shadow Distance: 100
     - Soft Shadows: On
     - MSAA: 4x

### Android Settings

1. **Edit → Project Settings → Player → Android**
   - **Other Settings:**
     - Color Space: Linear (better visuals)
     - Auto Graphics API: Off
     - Graphics APIs: OpenGL ES3 (remove Vulkan for now)
     - Multithreaded Rendering: On
     - Scripting Backend: IL2CPP
     - API Compatibility Level: .NET Standard 2.1
     - Target Architectures: ARM64 ✓ (required for Google Play)

   - **Publishing Settings:**
     - Create new keystore (for release builds)
     - Min SDK: API 26 (Android 8.0)
     - Target SDK: Automatic

   - **Optimization:**
     - Managed Stripping Level: Medium (reduces app size)
     - Optimize Mesh Data: On

### Version Control (.gitignore)

Create `.gitignore` file in project root:

```gitignore
# Unity generated
[Ll]ibrary/
[Tt]emp/
[Oo]bj/
[Bb]uild/
[Bb]uilds/
[Ll]ogs/
[Uu]ser[Ss]ettings/

# Unity cache
*.pidb
*.log
*.dwlt

# Visual Studio cache
.vs/
*.csproj
*.unityproj
*.sln
*.suo
*.tmp
*.user
*.userprefs

# OS generated
.DS_Store
Thumbs.db

# Large binary files (use Git LFS)
*.psd
*.blend
*.fbx
*.wav
*.mp3
```

Initialize Git:
```bash
git init
git add .
git commit -m "Initial Unity project setup"
```

---

## DEVELOPMENT WORKFLOW

### Daily Workflow

1. **Open Unity Hub** → Open Project
2. **Pull latest changes** (if using version control)
3. **Create/switch to feature branch**: `git checkout -b feature/grass-growth`
4. **Work in Unity** - make changes
5. **Test in Unity Editor** - Play mode
6. **Commit changes**: `git commit -m "Implement basic grass growth"`
7. **Push to remote**: `git push origin feature/grass-growth`

### Testing Workflow

**Editor Testing:**
- **Play Mode**: Quick iteration
- **Scene View**: Visual debugging
- **Inspector**: Tweak parameters in real-time

**Device Testing:**
1. **File → Build Settings**
2. **Build and Run** (device connected via USB)
3. Enable **Developer Mode** on Android device
4. Enable **USB Debugging**
5. Unity builds and installs directly

**Performance Profiling:**
1. **Window → Analysis → Profiler**
2. Build Development Build with Autoconnect Profiler
3. Run on device
4. Analyze CPU/GPU/Memory usage

---

## QUICK START GUIDE

### Create Your First Scene

1. **Create Gameplay Scene:**
   - File → New Scene
   - Save as `Assets/_Project/Scenes/Gameplay.unity`

2. **Setup Main Camera:**
   - Tag as "MainCamera"
   - Add `CameraController.cs` script

3. **Create Lawn Grid:**
   - Create Empty GameObject: "LawnGrid"
   - Add `LawnGrid.cs` script
   - Set grid dimensions (10x10 for testing)

4. **Create Managers:**
   - Create Empty GameObject: "GameManager"
   - Add `GameManager.cs` script
   - Add child objects:
     - "TimeSystem" with `TimeSystem.cs`
     - "WeatherSystem" with `WeatherSystem.cs`
     - "PlantGrowthSystem" with `PlantGrowthSystem.cs`

5. **Create UI:**
   - Right-click Hierarchy → UI → Canvas
   - Rename to "GameplayUI"
   - Add `GameplayUI.cs` script
   - Canvas Scaler: Scale with Screen Size (1920x1080 reference)

### Build and Test

1. **File → Build Settings**
2. Add **Gameplay** scene to build
3. **Platform**: Android
4. **Build and Run** (if device connected)
   OR
5. **Build** to APK file and install manually

---

## PERFORMANCE TARGETS

### Frame Rate
- **Editor**: 60+ FPS (for development comfort)
- **Low-end device**: 30 FPS minimum
- **Mid-range device**: 60 FPS target
- **High-end device**: 60 FPS locked

### Memory
- **Total RAM usage**: <500 MB
- **Managed heap**: <100 MB
- **Texture memory**: <150 MB

### App Size
- **Download size**: <100 MB (150 MB max)
- **Installed size**: <200 MB

### Battery
- **Drain rate**: <10% per 30 min session

---

## COMMON ISSUES & SOLUTIONS

### Issue: Build fails with "SDK not found"
**Solution:**
1. Unity → Edit → Preferences → External Tools
2. Android SDK path: Point to Android SDK folder
3. NDK path: Install via Unity Hub → Installs → Add Modules

### Issue: App crashes on startup
**Solution:**
1. Check Logcat: Window → Analysis → Android Logcat
2. Common causes:
   - Missing AndroidManifest.xml permissions
   - IL2CPP build errors (check console)
   - Incompatible API level

### Issue: Grass rendering is slow
**Solution:**
1. Enable GPU Instancing on grass material
2. Use LOD system
3. Reduce vertex count on grass mesh
4. Profile with Unity Profiler to find bottleneck

### Issue: Touch input not working
**Solution:**
1. Ensure Input System package is installed
2. Check EventSystem exists in scene (auto-created with Canvas)
3. Verify touch scripts are on active GameObjects

---

## NEXT STEPS

1. ✓ Create Unity project with URP template
2. ✓ Configure for Android
3. ✓ Set up folder structure
4. ✓ Install required packages
5. → Start implementing core scripts (see next documents)
6. → Create test scene
7. → Build first prototype

---

**Last Updated:** 2025-10-25
**Unity Version:** 2022.3 LTS
**Status:** READY FOR DEVELOPMENT
