# Development Setup Guide
## Lawn Care Simulator - Complete Environment Setup

---

## OVERVIEW

This guide will walk you through setting up your complete development environment for the Lawn Care Simulator, from a fresh Windows/Mac/Linux system to your first build.

**Time Required:** 2-4 hours
**Skill Level:** Intermediate (some programming experience recommended)

---

## STEP 1: INSTALL PREREQUISITES

### 1.1 Install Unity Hub

**Download:**
https://unity.com/download

**Installation:**
1. Run the installer
2. Accept the license agreement
3. Choose installation location (default is fine)
4. Complete installation

**Version:** Unity Hub 3.x (latest)

---

### 1.2 Install Unity Editor

**Via Unity Hub:**
1. Open Unity Hub
2. Click **Installs** tab
3. Click **Add** button
4. Select **Unity 2022.3 LTS** (Long Term Support)
5. Click **Continue**

**Add Modules:**
Select these modules for installation:
- [x] **Android Build Support**
  - [x] Android SDK & NDK Tools
  - [x] OpenJDK
- [x] **Documentation** (optional, recommended)
- [ ] iOS Build Support (only if you have a Mac)
- [ ] Windows Build Support (auto-included on Windows)

**Install Location:**
- Default: `C:\Program Files\Unity\Hub\Editor\2022.3.x`
- Ensure at least **10 GB free space**

**Download & Install Time:** 30-60 minutes

---

### 1.3 Install Visual Studio Code (Recommended) OR Visual Studio

**Option A: Visual Studio Code (Lightweight)**

**Download:**
https://code.visualstudio.com/

**Extensions to Install:**
1. **C#** (Microsoft) - Syntax highlighting, IntelliSense
2. **Unity Code Snippets** - Unity-specific snippets
3. **Debugger for Unity** - Debug Unity from VS Code
4. **GitLens** (optional) - Git integration

**Configure Unity to use VS Code:**
1. Unity → Edit → Preferences → External Tools
2. External Script Editor: Browse to VS Code executable
3. Click **Regenerate project files**

---

**Option B: Visual Studio 2022 Community (Full IDE)**

**Download:**
https://visualstudio.microsoft.com/vs/community/

**Workloads to Install:**
- [x] **Game development with Unity**
- [x] **.NET desktop development** (optional)

**Pros:**
- Powerful debugging
- Better IntelliSense
- Integrated Unity debugging

**Cons:**
- Larger install size (10+ GB)
- Slower startup

---

### 1.4 Install Git

**Download:**
https://git-scm.com/downloads

**Installation (Windows):**
1. Run installer
2. **Editor**: Use Visual Studio Code (or your preference)
3. **PATH environment**: Git from the command line and 3rd-party software
4. **Line endings**: Checkout Windows-style, commit Unix-style
5. **Terminal emulator**: Use MinTTY
6. Complete installation

**Verify Installation:**
```bash
git --version
# Should output: git version 2.x.x
```

**Configure Git:**
```bash
git config --global user.name "Your Name"
git config --global user.email "your.email@example.com"
```

---

### 1.5 Install Android Studio (for Android Development)

**Download:**
https://developer.android.com/studio

**Why Needed:**
- Android SDK Manager
- Device testing and debugging
- Logcat (view Android logs)

**Installation:**
1. Run installer
2. Choose **Standard** installation type
3. Accept licenses
4. Complete installation (downloads SDK components)

**Time:** 20-30 minutes

---

## STEP 2: CREATE UNITY PROJECT

### 2.1 Create New Project

1. Open **Unity Hub**
2. Click **Projects** tab
3. Click **New Project** button
4. Select **Universal Render Pipeline (URP)** template
5. **Project Name**: LawnCareSimulator
6. **Location**: Choose a development folder (e.g., `C:\Dev\LawnCareSimulator`)
7. Click **Create Project**

**First-time setup:** Unity will import all packages (5-10 minutes)

---

### 2.2 Configure Project Settings

**Go to: Edit → Project Settings**

#### Graphics Settings
1. **Quality**:
   - Delete excess quality levels
   - Keep: Low, Medium, High
   - Set **Medium** as default
2. **Graphics**:
   - Scriptable Render Pipeline: Select URP asset
3. **Player → Android**:
   - Minimum API Level: **Android 8.0 'Oreo' (API 26)**
   - Target API Level: **Automatic (highest installed)**
   - Scripting Backend: **IL2CPP**
   - Target Architectures: [x] **ARM64** (required for Google Play)

#### Input Settings
1. **Input System Package**:
   - Window → Package Manager
   - Search: "Input System"
   - Install

---

### 2.3 Set Up Folder Structure

**Create folder structure:**

Right-click in Project window → Create → Folder

```
Assets/
  _Project/
    Scenes/
    Scripts/
      Core/
      Simulation/
        Data/
        Systems/
        Grids/
        Calculators/
      Rendering/
      UI/
      Input/
      Actions/
      Utilities/
    Prefabs/
    Materials/
    Shaders/
    Textures/
    Models/
    Audio/
    Resources/
      Data/
        GrassSpecies/
        WeedSpecies/
        ClimateRegions/
```

---

## STEP 3: INSTALL UNITY PACKAGES

### 3.1 Via Package Manager (Window → Package Manager)

**Install these packages:**

1. **Universal RP** (should be pre-installed)
2. **TextMeshPro**
   - Unity Registry → TextMeshPro → Install
   - Import TMP Essentials when prompted
3. **Cinemachine**
   - Unity Registry → Cinemachine → Install
4. **Input System**
   - Unity Registry → Input System → Install
5. **Burst**
   - Unity Registry → Burst → Install
6. **Collections**
   - Unity Registry → Collections → Install
7. **Mathematics**
   - Unity Registry → Mathematics → Install

---

### 3.2 Firebase SDK (Analytics & Crashlytics)

**Download:**
https://firebase.google.com/download/unity

1. Download **Firebase Unity SDK**
2. Unzip the package
3. In Unity: Assets → Import Package → Custom Package
4. Import these packages:
   - `FirebaseAnalytics.unitypackage`
   - `FirebaseCrashlytics.unitypackage`
   - `FirebaseAuth.unitypackage` (optional, for user accounts)

**Firebase Setup:**
1. Go to https://console.firebase.google.com
2. Create a new project
3. Add Android app
4. Download `google-services.json`
5. Place in: `Assets/StreamingAssets/google-services.json`

---

## STEP 4: IMPORT STARTER CODE

### 4.1 Copy Provided Scripts

From the provided code files, copy into your Unity project:

**Core Scripts:**
- `TimeSystem.cs` → `Assets/_Project/Scripts/Core/`
- `GameManager.cs` → `Assets/_Project/Scripts/Core/`

**Data Classes:**
- `GrassCellState.cs` → `Assets/_Project/Scripts/Simulation/Data/`
- `SoilCellState.cs` → `Assets/_Project/Scripts/Simulation/Data/`
- `GrassSpeciesData.cs` → `Assets/_Project/Scripts/Simulation/Data/`

**Systems:**
- `PlantGrowthSystem.cs` → `Assets/_Project/Scripts/Simulation/Systems/`

**Grids:**
- `LawnGrid.cs` → `Assets/_Project/Scripts/Simulation/Grids/`

**Wait for Unity to compile** (watch bottom-right status bar)

---

### 4.2 Fix Compilation Errors

You'll see errors because some referenced classes don't exist yet. Create placeholder scripts:

**Create: `SoilGrid.cs`**
```csharp
using UnityEngine;

namespace LawnCareSimulator.Simulation
{
    public class SoilGrid : MonoBehaviour
    {
        private SoilCellState[,] cells;

        public void Initialize()
        {
            // TODO: Implement
        }

        public SoilCellState GetCell(int x, int y)
        {
            // TODO: Implement
            return null;
        }

        public SoilCellState[,] GetAllCells()
        {
            return cells;
        }

        public void UpdateTick(int tick)
        {
            // TODO: Implement
        }
    }
}
```

**Create: `WeatherSystem.cs`**
```csharp
using UnityEngine;

namespace LawnCareSimulator.Simulation
{
    public class WeatherSystem : MonoBehaviour
    {
        private float currentTemperatureC = 20f;

        public void Initialize()
        {
            // TODO: Implement
        }

        public void UpdateTick(int tick)
        {
            // TODO: Implement
        }

        public float GetCurrentTemperature()
        {
            return currentTemperatureC;
        }

        public void GenerateNextDayWeather()
        {
            // TODO: Implement
        }
    }
}
```

**Create: `LightingSystem.cs`, `WeedSystem.cs`, `GrassRenderer.cs`, `SaveManager.cs`**
(Similar placeholder structure)

---

## STEP 5: CREATE FIRST SCENE

### 5.1 Create Gameplay Scene

1. **File → New Scene**
2. **Save As**: `Assets/_Project/Scenes/Gameplay.unity`

---

### 5.2 Add Core Objects

**Create GameManager:**
1. Hierarchy → Right-click → Create Empty
2. Name: "GameManager"
3. Add Component → **GameManager** (your script)

**Create TimeSystem:**
1. GameManager → Right-click → Create Empty (child)
2. Name: "TimeSystem"
3. Add Component → **TimeSystem**

**Create Simulation Systems:**
1. GameManager → Create Empty → "SimulationSystems"
2. Under SimulationSystems, create:
   - "LawnGrid" + `LawnGrid` component
   - "SoilGrid" + `SoilGrid` component
   - "PlantGrowthSystem" + `PlantGrowthSystem` component
   - "WeatherSystem" + `WeatherSystem` component
   - "LightingSystem" + `LightingSystem` component

**Wire Up References:**
1. Select GameManager
2. In Inspector, drag components to reference fields:
   - TimeSystem → TimeSystem
   - LawnGrid → LawnGrid
   - Etc.

---

### 5.3 Add Camera

1. Select Main Camera
2. Position: (5, 10, -5)
3. Rotation: (45, 0, 0)
4. This gives a nice top-down view of the lawn

---

### 5.4 Add Lighting

1. Window → Rendering → Lighting
2. Environment tab:
   - Skybox Material: Default-Skybox
   - Sun Source: Directional Light
3. Directional Light:
   - Rotation: (50, -30, 0)
   - Intensity: 1
   - Color: Light yellow (#FFFACD)

---

### 5.5 Add Test Plane (Temporary)

1. Hierarchy → 3D Object → Plane
2. Name: "GroundPlane"
3. Scale: (1, 1, 1) - represents 10x10m lawn

This visualizes where the lawn will be. Later, we'll replace with actual grass rendering.

---

## STEP 6: TEST FIRST RUN

### 6.1 Press Play!

1. Click the **Play** button (top center)
2. Check Console (Ctrl+Shift+C) for errors
3. You should see initialization logs:
   ```
   === Game Manager Initialization ===
   ✓ Lawn Grid initialized
   ✓ Soil Grid initialized
   ...
   ```

**If you see errors**: Read them carefully, fix issues, try again.

---

### 6.2 Verify Simulation is Running

1. While playing, select **LawnGrid** in Hierarchy
2. In Inspector, watch the grid cells update (if you added debug logging)
3. Time should be advancing (check TimeSystem debug info)

**Stop Play Mode** when satisfied.

---

## STEP 7: VERSION CONTROL SETUP

### 7.1 Initialize Git Repository

**Open Terminal/Command Prompt in project folder:**

```bash
cd C:\Dev\LawnCareSimulator
git init
```

---

### 7.2 Create .gitignore

Create file: `.gitignore` in project root:

```gitignore
# Unity generated
[Ll]ibrary/
[Tt]emp/
[Oo]bj/
[Bb]uild/
[Bb]uilds/
[Ll]ogs/
[Uu]ser[Ss]ettings/

# Visual Studio cache
.vs/
*.csproj
*.sln
*.suo

# OS generated
.DS_Store
Thumbs.db
```

---

### 7.3 Make First Commit

```bash
git add .
git commit -m "Initial Unity project setup with core scripts"
```

---

### 7.4 (Optional) Push to GitHub

1. Create repository on GitHub.com
2. Copy repository URL
3. Add remote and push:

```bash
git remote add origin https://github.com/yourusername/lawn-care-simulator.git
git branch -M main
git push -u origin main
```

---

## STEP 8: ANDROID BUILD SETUP

### 8.1 Configure Android SDK in Unity

1. **Edit → Preferences → External Tools**
2. **Android SDK**: Should auto-detect
   - If not: Browse to Android Studio SDK location
   - Default: `C:\Users\[YourName]\AppData\Local\Android\Sdk`
3. **Android NDK**: Should be installed via Unity Hub
4. **JDK**: Use OpenJDK installed with Unity

---

### 8.2 Create Keystore (for Release Builds)

**Via Unity:**
1. Edit → Project Settings → Player → Android
2. Publishing Settings → Keystore Manager
3. Create New:
   - Keystore Password: [Choose strong password]
   - Alias: [Your app name]
   - Alias Password: [Choose password]
   - Validity: 25 years
   - Country: US (or your country)

**IMPORTANT**: **Back up this keystore file!** You cannot update your app without it.

---

### 8.3 Test Build to Android

**Connect Android device via USB:**
1. Enable Developer Mode on device (Google your device model)
2. Enable USB Debugging
3. Connect via USB
4. Device should appear in Unity: File → Build Settings → Run Device

**Build and Run:**
1. File → Build Settings
2. Platform: Android
3. Add Open Scenes (adds Gameplay scene)
4. Click **Build and Run**
5. Choose filename: `LawnCareSim_v0.1.apk`
6. Unity builds and installs on device

**First build time:** 10-20 minutes (subsequent builds: 2-5 min)

---

## STEP 9: DEVELOPMENT TOOLS

### 9.1 Unity Profiler

**Enable in build:**
1. File → Build Settings
2. ☑ **Development Build**
3. ☑ **Autoconnect Profiler**
4. Build and Run

**Use Profiler:**
1. Window → Analysis → Profiler
2. With game running on device, view:
   - CPU usage
   - Memory usage
   - Rendering stats
   - Custom markers

---

### 9.2 Android Logcat

**Install Android Logcat Package:**
1. Window → Package Manager
2. Unity Registry → **Android Logcat** → Install

**Use:**
1. Window → Analysis → Android Logcat
2. With device connected, view real-time logs
3. Filter by "Unity" to see Debug.Log() statements

---

### 9.3 Frame Debugger

**Use:**
1. Window → Analysis → Frame Debugger
2. Click **Enable**
3. Step through each draw call
4. See exactly what's being rendered

Useful for optimizing grass rendering later.

---

## STEP 10: RECOMMENDED WORKFLOW

### Daily Development Routine

1. **Pull latest code** (if using Git with team)
   ```bash
   git pull origin main
   ```

2. **Open Unity** via Unity Hub

3. **Create feature branch** (if adding new feature)
   ```bash
   git checkout -b feature/grass-growth-ui
   ```

4. **Work in Unity**
   - Make changes
   - Test in Editor (Play Mode)
   - Save often (Ctrl+S)

5. **Test on device** periodically
   - Build and Run
   - Check performance

6. **Commit changes** (end of day or feature complete)
   ```bash
   git add .
   git commit -m "Implement grass growth UI with real-time feedback"
   ```

7. **Push to remote**
   ```bash
   git push origin feature/grass-growth-ui
   ```

---

## TROUBLESHOOTING

### Issue: "Assembly has reference to non-existent assembly"

**Solution:**
- Missing package or script
- Check Package Manager for missing packages
- Verify all scripts compile without errors

---

### Issue: "Android SDK not found"

**Solution:**
1. Open Android Studio
2. Tools → SDK Manager
3. Ensure SDK Platform 26+ is installed
4. Note SDK location
5. Unity → Edit → Preferences → External Tools
6. Set Android SDK path

---

### Issue: Build fails with "Unable to merge android manifests"

**Solution:**
- Conflicting plugins
- Check Plugins/Android folder
- Remove duplicate AndroidManifest.xml files
- Or manually merge manifests

---

### Issue: App crashes immediately on device

**Solution:**
1. Check Android Logcat for error
2. Common causes:
   - Missing AndroidManifest permissions
   - IL2CPP stripping too aggressive (Edit → Project Settings → Player → Other → Managed Stripping Level: Low)
   - Incompatible SDK version

---

### Issue: "DLL not found" errors

**Solution:**
- Restart Unity
- Reimport all assets (Assets → Reimport All)
- Delete Library folder, let Unity regenerate

---

## PERFORMANCE TIPS

### Editor Performance
- Use **Low** quality setting in Editor
- Disable **Scene View Effects** for faster iteration
- Use **Maximize on Play** for larger viewport

### Build Performance
- **Development builds** are slower - only use for testing
- **IL2CPP** backend is faster than Mono for release
- **Strip Engine Code** in Player Settings (reduces size)

---

## NEXT STEPS

### Week 1 Tasks
- [x] Complete setup
- [ ] Implement WeatherSystem
- [ ] Implement SoilGrid fully
- [ ] Create first grass species ScriptableObject
- [ ] Test full simulation loop (plant seed → mature grass)

### Week 2 Tasks
- [ ] Implement basic grass rendering
- [ ] Create UI for watering tool
- [ ] Create UI for time-lapse
- [ ] Test time-lapse with 7-day progression

### Week 3-4 Tasks
- [ ] Implement mowing mechanic
- [ ] Implement fertilizer system
- [ ] Create tutorial
- [ ] Begin alpha testing with 3-5 friends

---

## LEARNING RESOURCES

### Unity Tutorials
- **Unity Learn**: https://learn.unity.com
- **Brackeys (YouTube)**: Classic Unity tutorials
- **Code Monkey (YouTube)**: Advanced C# patterns

### C# Programming
- **Microsoft C# Docs**: https://docs.microsoft.com/en-us/dotnet/csharp/
- **C# Yellow Book** (free PDF): Great C# primer

### Game Design
- **Extra Credits (YouTube)**: Game design fundamentals
- **Game Maker's Toolkit**: Analysis of mechanics

### Lawn Care Science
- **Penn State Extension**: https://extension.psu.edu/turfgrass
- **Purdue Turf Tips**: Research-backed lawn care

---

## HELP & SUPPORT

### Official Unity Support
- **Unity Forums**: https://forum.unity.com
- **Unity Answers**: https://answers.unity.com
- **Unity Discord**: https://discord.gg/unity

### Project-Specific
- **GitHub Issues**: [Your repo]/issues
- **Email**: [Your email]

---

## CONCLUSION

You're now set up for development! 🎉

**Quick Checklist:**
- [x] Unity 2022.3 LTS installed
- [x] Visual Studio Code or Visual Studio installed
- [x] Android SDK configured
- [x] Project created with starter code
- [x] First scene set up
- [x] Test build successful
- [x] Git repository initialized

**You're ready to build the most realistic lawn care simulator!**

Good luck, and remember: **Every great lawn starts with a single blade of grass.** 🌱

---

**Last Updated:** 2025-10-25
**Version:** 1.0
**Status:** COMPLETE SETUP GUIDE
