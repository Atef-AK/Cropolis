# PHASE0_SETUP.md — Unity Editor Manual Steps
# Cropolis | Mission 0.1 | 2026-03-11
# ═══════════════════════════════════════════════════════════

> **WHO**: Developer (beginner level)
> **WHEN**: After ARIA creates project scaffolding
> **TIME**: ~15 minutes

---

## STEP 0 — Create Unity Project (if not done yet)

> ⚠️ If you already have a Unity project open at this path, **skip to Step 1**.

1. Open **Unity Hub**
2. Click **"New project"** (top-right button)
3. Select template: **3D (URP)** — Universal Render Pipeline
   - If you don't see "3D (URP)", click "Download" next to it first
4. Set **Project name**: `Cropolis`
5. Set **Location**: `C:\DEV\Antigravity\Games\` (so the full path becomes `C:\DEV\Antigravity\Games\Cropolis`)
   - ⚠️ Unity Hub may try to create a *subfolder* called Cropolis inside this path. Since the folder already exists, make sure it uses the EXISTING folder.
6. **Editor Version**: Select **2022.3 LTS** (any 2022.3.x patch)
7. Click **"Create project"**
8. Wait for Unity to initialize (~2-5 minutes)

---

## STEP 1 — Verify URP Renderer

1. Menu: **Edit → Project Settings → Graphics**
2. Confirm **Scriptable Render Pipeline Settings** shows a URP asset (not "None")
   - If it shows "None":
     1. Right-click in Project window → **Create → Rendering → URP Asset (with Universal Renderer)**
     2. Drag the created asset into the **Scriptable Render Pipeline Settings** field
3. Menu: **Edit → Project Settings → Quality**
4. For each quality level, ensure the **Render Pipeline Asset** field is set to a URP asset

✅ **Checkpoint**: In Scene view, objects should render with URP lighting (no pink/magenta materials).

---

## STEP 2 — Configure Player Settings for Android

Menu: **Edit → Project Settings → Player**

### 2A — Company & Bundle ID
| Setting | Value |
|---------|-------|
| Company Name | `YourStudioName` ← replace with your studio |
| Product Name | `Cropolis` |

Click the **Android tab** (🤖 icon):

| Setting | Path | Value |
|---------|------|-------|
| Package Name | Other Settings → Identification | `com.yourstudio.cropolis` |
| Minimum API Level | Other Settings → Identification | `Android 8.0 'Oreo' (API level 26)` |
| Target API Level | Other Settings → Identification | `API level 34` (or "Automatic (highest installed)") |

### 2B — Scripting Backend
| Setting | Path | Value |
|---------|------|-------|
| Scripting Backend | Other Settings → Configuration | `IL2CPP` |
| Api Compatibility Level | Other Settings → Configuration | `.NET Standard 2.1` |
| Target Architectures | Other Settings → Configuration | ☑ `ARM64` only (uncheck ARMv7) |

### 2C — Graphics APIs
1. Other Settings → Rendering → **Uncheck** "Auto Graphics API"
2. Add/reorder so the list is:
   1. **Vulkan**
   2. **OpenGLES3**
3. Remove OpenGLES2 if present (click it → click the `-` button)

### 2D — Texture Compression
| Setting | Path | Value |
|---------|------|-------|
| Texture Compression Format | Other Settings → Rendering | `ASTC` |

✅ **Checkpoint**: Player Settings Android tab shows IL2CPP, ARM64, Vulkan+GLES3, ASTC.

---

## STEP 3 — Install Packages via Package Manager

Menu: **Window → Package Manager**

For each package below, install it:
1. Click the **"+"** dropdown (top-left) → **"Add package by name..."** (or find in Unity Registry)
2. Search and install each one:

| # | Package | Registry Name | Notes |
|---|---------|--------------|-------|
| 1 | **Cinemachine** | `com.unity.cinemachine` | Camera system |
| 2 | **TextMeshPro** | `com.unity.textmeshpro` | Advanced text rendering |
| 3 | **ProBuilder** | `com.unity.probuilder` | Level prototyping |
| 4 | **Input System** | `com.unity.inputsystem` | New input (touch) |
| 5 | **Addressables** | `com.unity.addressables` | Async asset loading |
| 6 | **2D Sprite** | `com.unity.2d.sprite` | UI sprite support |

> 💡 **When prompted about Input System**: Unity asks "Do you want to enable the new Input System?"
> Click **"Yes"** — Unity will restart. This is normal.

### After Input System restart:
Menu: **Edit → Project Settings → Player → Other Settings → Configuration**
Set **Active Input Handling** to: **Both** (allows old + new input during development)

✅ **Checkpoint**: Window → Package Manager shows all 6 packages installed.

---

## STEP 4 — Import TextMeshPro Essentials

After TMP installs, Unity may prompt you. If not:
1. Menu: **Window → TextMeshPro → Import TMP Essential Resources**
2. Click **"Import"** in the popup

✅ **Checkpoint**: `Assets/TextMesh Pro/` folder appears in Project window.

---

## STEP 5 — Verify Folder Structure

1. In the **Project window**, expand `Assets/`
2. You should see all these folders:
   ```
   Assets/
   ├── Scripts/Core/          (5 C# scripts visible)
   ├── Scripts/Farming/
   ├── Scripts/City/
   ├── Scripts/Multiplayer/
   ├── Scripts/Blockchain/
   ├── Scripts/Contest/
   ├── Scripts/Economy/
   ├── Scripts/UI/
   ├── ThirdParty/            (10 subfolders)
   ├── Art/Polygon/           (5 subfolders)
   ├── Art/Characters/Modular/
   ├── UI/MobileKit/
   ├── Scenes/
   ├── Prefabs/{Farming,City,Characters,UI}
   ├── Materials/
   ├── Animations/
   ├── Audio/{Music,SFX}
   ├── Resources/
   ├── StreamingAssets/
   ├── Plugins/Android/
   ├── Editor/
   └── Addressables/
   ```

3. Open `Assets/Scripts/Core/GameManager.cs` — confirm no compile errors in Console

✅ **Checkpoint**: Console window (Window → General → Console) shows **zero errors**.

---

## STEP 6 — Git Commit

If ARIA hasn't already committed (check terminal), do it manually:

```bash
cd C:\DEV\Antigravity\Games\Cropolis
git add -A
git commit -m "feat: initialize Cropolis project — Phase 0 Mission 0.1"
```

✅ **Checkpoint**: `git log --oneline -1` shows the commit.

---

## ✅ MISSION 0.1 COMPLETE

**You are now ready for Mission 0.2: Asset Import + URP Pipeline**

All Unity Editor steps above must be completed before proceeding.
The `contracts/` folder with 13 Move stubs is ready for Phase 4.
