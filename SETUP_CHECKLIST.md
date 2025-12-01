# 🚀 YOUR PERSONALIZED SETUP CHECKLIST

## Current Status

✅ **Git**: Installed (v2.51.1.windows.1)
❌ **Unity Hub**: Not installed
❌ **Unity Editor**: Not installed
❌ **VS Code**: Not installed
❌ **Android Studio**: Unknown

---

## INSTALLATION ORDER

Follow these steps in order. Check off each as you complete it.

### STEP 1: Install Unity Hub (15 minutes)

**Why**: Unity Hub manages Unity installations and projects

1. [✓] Go to: https://unity.com/download
2. [✓] Click "Download Unity Hub"
3. [✓] Run the installer
4. [✓] Accept license agreement
5. [✓] Complete installation (use default settings)
6. [✓] Launch Unity Hub

**Verification**: Unity Hub opens successfully

---

### STEP 2: Install Unity Editor 2022.3 LTS (30-60 minutes)

**Why**: The actual game engine where you'll build the game

1. [ ] In Unity Hub, click **"Installs"** tab (left sidebar)
2. [ ] Click **"Install Editor"** button
3. [ ] Select **"Unity 2022.3 LTS"** (look for "LTS" badge)
4. [ ] Click **"Continue"**
5. [ ] **Add Modules** - Check these boxes:
   - [x] Android Build Support
     - [x] Android SDK & NDK Tools
     - [x] OpenJDK
   - [x] Documentation
   - [ ] iOS Build Support (skip unless you have a Mac)
6. [ ] Click **"Continue"**
7. [ ] Accept licenses
8. [ ] Click **"Install"**
9. [ ] Wait for download & installation (grab coffee ☕)

**Download Size**: ~6 GB
**Time**: 30-60 minutes depending on internet speed

**Verification**: Unity 2022.3.x appears in Unity Hub Installs list

---

### STEP 3: Install Visual Studio Code (10 minutes)

**Why**: Code editor for writing C# scripts

1. [✓] Go to: https://code.visualstudio.com/
2. [✓] Click "Download for Windows"
3. [✓] Run the installer
4. [✓ ] Check these options during install:
   - [x] Add "Open with Code" to context menu
   - [x] Add to PATH
5. [✓ ] Complete installation
6. [ ✓] Launch VS Code

**Verification**: VS Code opens

**Install Extensions:**

1. [ ] Click Extensions icon (left sidebar, or Ctrl+Shift+X)
2. [ ] Search and install:
   - [ ] "C#" by Microsoft
   - [ ] "Unity Code Snippets" by Kleber Silva
   - [ ] "C# Dev Kit" by Microsoft (optional, helpful)

---

### STEP 4: Create Your Unity Project (5 minutes)

1. [ ] Open Unity Hub
2. [ ] Click **"Projects"** tab
3. [ ] Click **"New Project"** button (top-right)
4. [ ] Select **"3D (URP)"** template (Universal Render Pipeline)
5. [ ] **Project Name**: `LawnCareSimulator`
6. [ ] **Location**: Choose a folder (e.g., `C:\Dev\LawnCareSimulator`)
   - ⚠️ Use a path without spaces if possible
   - ⚠️ Avoid OneDrive/Dropbox folders
7. [ ] Click **"Create Project"**
8. [ ] Wait for Unity to open (first time: 5-10 minutes)

**Verification**: Unity Editor opens with empty scene

---

### STEP 5: Configure Project for Android (5 minutes)

**In Unity Editor:**

1. [ ] **File → Build Settings**
2. [ ] Select **"Android"** in platform list
3. [ ] Click **"Switch Platform"** (wait 2-3 minutes)
4. [ ] Click **"Player Settings"** button
5. [ ] In Inspector (right panel):
   - [ ] **Company Name**: Your name or company
   - [ ] **Product Name**: Lawn Care Simulator
   - [ ] **Other Settings** section:
     - [ ] **Minimum API Level**: Android 8.0 'Oreo' (API 26)
     - [ ] **Scripting Backend**: IL2CPP
     - [ ] **Target Architectures**: ARM64 ✓ (uncheck ARMv7)
6. [ ] Close Build Settings

**Verification**: Build Settings shows "Android" as current platform

---

### STEP 6: Install Unity Packages (10 minutes)

**In Unity Editor:**

1. [ ] **Window → Package Manager**
2. [ ] Install these packages (click each, then "Install"):

   **Essential:**

   - [ ] **TextMeshPro** - Better text rendering
     - After install, click "Import TMP Essentials" popup
   - [ ] **Input System** - Modern input handling
   - [ ] **Cinemachine** - Camera control

   **Performance:**

   - [ ] **Burst** - Fast math operations
   - [ ] **Collections** - High-performance collections
   - [ ] **Mathematics** - Optimized math library

3. [ ] Close Package Manager

**Verification**: All packages show "Installed" status

---

### STEP 7: Set Up Project Folders (5 minutes)

**Create folder structure:**

In Unity Project window (bottom):

1. [ ] Right-click **Assets** → Create → Folder
2. [ ] Name it: `_Project`
3. [ ] Right-click `_Project` → Create → Folder for each:

   - [ ] `Scenes`
   - [ ] `Scripts`
   - [ ] `Prefabs`
   - [ ] `Materials`
   - [ ] `Resources`

4. [ ] Inside **Scripts** folder, create subfolders:

   - [ ] `Core`
   - [ ] `Simulation`
   - [ ] `UI`

5. [ ] Inside **Simulation** folder, create:
   - [ ] `Data`
   - [ ] `Systems`
   - [ ] `Grids`

**Your structure should look like:**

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
      UI/
    Prefabs/
    Materials/
    Resources/
```

---

### STEP 8: Import Starter Code (10 minutes)

**Copy the C# scripts I created:**

1. [ ] Open File Explorer
2. [ ] Navigate to: `C:\Users\hayde\Unity_Project\Scripts\`
3. [ ] Copy files to your Unity project:

**Core scripts:**

- [ ] Copy `Core\GameManager.cs` → `[YourProject]\Assets\_Project\Scripts\Core\`
- [ ] Copy `Core\TimeSystem.cs` → `[YourProject]\Assets\_Project\Scripts\Core\`

**Data scripts:**

- [ ] Copy `Simulation\Data\GrassCellState.cs` → `[YourProject]\Assets\_Project\Scripts\Simulation\Data\`
- [ ] Copy `Simulation\Data\SoilCellState.cs` → `[YourProject]\Assets\_Project\Scripts\Simulation\Data\`
- [ ] Copy `Simulation\Data\GrassSpeciesData.cs` → `[YourProject]\Assets\_Project\Scripts\Simulation\Data\`

**System scripts:**

- [ ] Copy `Simulation\Systems\PlantGrowthSystem.cs` → `[YourProject]\Assets\_Project\Scripts\Simulation\Systems\`

**Grid scripts:**

- [ ] Copy `Simulation\Grids\LawnGrid.cs` → `[YourProject]\Assets\_Project\Scripts\Simulation\Grids\`

4. [ ] Switch back to Unity - it will auto-import and compile
5. [ ] Check Console window (bottom) - you'll see errors (expected!)

---

### STEP 9: Create Missing Scripts (10 minutes)

**We need to create placeholder scripts that are referenced:**

In Unity:

1. [ ] **Create SoilGrid.cs**:

   - Right-click `Scripts/Simulation/Grids` → Create → C# Script
   - Name: `SoilGrid`
   - Double-click to open in VS Code
   - Replace contents with the code below

2. [ ] **Create WeatherSystem.cs**:

   - Right-click `Scripts/Simulation/Systems` → Create → C# Script
   - Name: `WeatherSystem`

3. [ ] **Create LightingSystem.cs**
4. [ ] **Create WeedSystem.cs**
5. [ ] **Create GrassRenderer.cs**
6. [ ] **Create SaveManager.cs** (in Core folder)

**I'll provide the code for each in the next step!**

---

### STEP 10: First Scene Setup (10 minutes)

1. [ ] **File → New Scene**
2. [ ] **File → Save As**: `Assets/_Project/Scenes/Gameplay`

**Create hierarchy:**

3. [ ] Right-click Hierarchy → Create Empty

   - Name: `GameManager`
   - Add Component: **GameManager** script

4. [ ] Right-click GameManager → Create Empty (as child)

   - Name: `TimeSystem`
   - Add Component: **TimeSystem** script

5. [ ] Create another child: `LawnGrid`

   - Add Component: **LawnGrid** script
   - In Inspector, set:
     - Grid Width: 10
     - Grid Height: 10
     - Cell Size: 1
     - Start Mature: ✓ (for testing)

6. [ ] Wire up references in GameManager:

   - Select GameManager
   - Drag TimeSystem → Time System field
   - Drag LawnGrid → Lawn Grid field

7. [ ] **File → Save** (Ctrl+S)

---

### STEP 11: First Test Run! (2 minutes)

1. [ ] Click **Play** button (top center ▶)
2. [ ] Watch Console window
3. [ ] You should see: "=== Game Manager Initialization ==="

**If you see errors**: That's okay! We'll fix them together.

**If you see the initialization message**: 🎉 SUCCESS! The simulation is running!

4. [ ] Click **Play** again to stop

---

## NEXT STEPS AFTER SETUP

Once you complete all steps above, we'll:

1. Implement the missing placeholder scripts
2. Create your first grass species (Kentucky Bluegrass)
3. Watch grass grow in real-time
4. Test the time-lapse system
5. Build to Android device

---

## TROUBLESHOOTING

### "Scripts have compilation errors"

- Check Console for specific errors
- Make sure all files were copied correctly
- Verify namespaces match: `LawnCareSimulator.Core` and `LawnCareSimulator.Simulation`

### "Unity Hub won't open Unity"

- Right-click Unity version → "Show in Explorer"
- Check if files exist
- Try reinstalling Unity 2022.3 LTS

### "Android platform missing"

- Edit → Preferences → External Tools
- Check Android SDK path is set
- Reinstall Android Build Support module

---

## 📞 READY TO START?

Tell me when you've completed each step and I'll help with the next one!

Or if you run into any issues, describe what you're seeing and I'll help troubleshoot.

Let's build this simulator! 🌱
