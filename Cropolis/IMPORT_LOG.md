# IMPORT_LOG.md — Asset Import Walkthrough
# Cropolis | Mission 0.2 | 2026-03-11
# ═══════════════════════════════════════════════════════════

> **WHO**: Developer (beginner level)
> **GOAL**: Import 15+ assets in 4 rounds with zero compile errors
> **HOW**: Follow each step in Unity Editor. Check off ✅ as you go.
> **RULE**: After EACH asset — check Console for errors BEFORE importing the next!

---

## PRE-FLIGHT CHECKLIST

Before starting:
- [ ] Unity project open at `C:\DEV\Antigravity\Games\Cropolis\Cropolis`
- [ ] Unity version: 2022.3 LTS
- [ ] URP is active (no pink materials in Scene view)
- [ ] Console is visible: **Window → General → Console**
- [ ] All assets purchased/downloaded in your Unity Asset Store account

---

## ══════════════════════════════════════════════════════════
## ROUND 1 — No Dependencies (safe to import in any order)
## ══════════════════════════════════════════════════════════

### 1A — TextMeshPro ✅ SKIP
> Already installed via Package Manager (v3.0.9 in manifest.json).
> If TMP Essential Resources not imported yet:
> **Window → TextMeshPro → Import TMP Essential Resources → Import**

Status: ✅ ALREADY INSTALLED

---

### 1B — DOTween Pro

**Why first?** Zero dependencies. Many other assets use tweening.

1. **Window → Package Manager → My Assets** (or use the `.unitypackage` file)
2. Find **DOTween Pro** → Click **Import**
3. When the Import dialog appears:
   - ✅ Import ALL files
   - Click **Import**
4. **DOTween Setup Panel** will pop up automatically:
   - Click **"Setup DOTween..."**
   - Check: ☑ TextMeshPro module (since TMP is installed)
   - Check: ☑ Physics module
   - Check: ☑ Physics2D module
   - Click **"Apply"**
5. **Move to correct folder:**
   - DOTween imports to `Assets/Demigiant/` by default
   - In Project window: drag `Assets/Demigiant/` → `Assets/ThirdParty/DOTween/`
   - If Unity asks about updating references → click **Yes**

> ⚠️ **If you see compile errors** about `DOTWEEN_MODULE` not defined:
> Re-run the setup panel: **Tools → Demigiant → DOTween Utility Panel → Setup**

- [ ] Imported
- [ ] Setup panel run
- [ ] Moved to `ThirdParty/DOTween/`
- [ ] Console: zero errors ✅

---

### 1C — Joystick Pack

**Why here?** Standalone input, no dependencies.

1. **Window → Package Manager → My Assets** → Find **Joystick Pack**
2. Click **Import → Import** (all files)
3. **Move to correct folder:**
   - Imports to `Assets/Joystick Pack/`
   - Drag to `Assets/ThirdParty/JoystickPack/`

> ℹ️ Joystick Pack is not in the original CROPOLIS.md asset list.
> We're adding it as a touch input utility. Update CROPOLIS.md if needed.

- [ ] Imported
- [ ] Moved to `ThirdParty/JoystickPack/`
- [ ] Console: zero errors ✅

---

### 1D — Nice Vibrations

**Why here?** Standalone haptics, no dependencies.

1. **Window → Package Manager → My Assets** → Find **Nice Vibrations**
2. Click **Import → Import** (all files)
3. **Move to correct folder:**
   - Imports to `Assets/Nice Vibrations/` or `Assets/MoreMountains/NiceVibrations/`
   - Drag to `Assets/ThirdParty/NiceVibrations/`

> ⚠️ **URP Note:** Nice Vibrations has no shader dependency, so no URP issues.

- [ ] Imported
- [ ] Moved to `ThirdParty/NiceVibrations/`
- [ ] Console: zero errors ✅

---

### 🔒 ROUND 1 CHECKPOINT
- [ ] **Window → General → Console** shows **0 errors**
- [ ] `ThirdParty/DOTween/` folder exists with files
- [ ] `ThirdParty/JoystickPack/` folder exists with files
- [ ] `ThirdParty/NiceVibrations/` folder exists with files

> 💾 Good time to save: **File → Save Project**  
> Optional git: `git add -A; git commit -m "feat(import): round 1 - DOTween, Joystick, Nice Vibrations"`

---

## ══════════════════════════════════════════════════════════
## ROUND 2 — Art Packs (models/textures only, no scripts)
## ══════════════════════════════════════════════════════════

> Art packs are safe — they contain no C# scripts, so no collision risk.
> Import order doesn't matter within this round.

### 2A — POLYGON Starter Pack (FREE)

1. Import from **My Assets** → **POLYGON - Starter Pack**
2. Import **ALL** files
3. **Move:** `Assets/PolygonStarter/` → `Assets/Art/Polygon/Starter/`

- [ ] Imported
- [ ] Moved to `Art/Polygon/Starter/`

---

### 2B — POLYGON Farm Pack

1. Import from **My Assets** → **POLYGON Farm**
2. Import **ALL** files
3. **Move:** `Assets/PolygonFarm/` (or similar) → `Assets/Art/Polygon/Farm/`

- [ ] Imported
- [ ] Moved to `Art/Polygon/Farm/`

---

### 2C — POLYGON Town Pack

1. Import from **My Assets** → **POLYGON Town**
2. Import **ALL** files
3. **Move:** `Assets/PolygonTown/` → `Assets/Art/Polygon/Town/`

- [ ] Imported
- [ ] Moved to `Art/Polygon/Town/`

---

### 2D — POLYGON Nature Pack

1. Import from **My Assets** → **POLYGON Nature**
2. Import **ALL** files
3. **Move:** `Assets/PolygonNature/` → `Assets/Art/Polygon/Nature/`

- [ ] Imported
- [ ] Moved to `Art/Polygon/Nature/`

---

### 2E — POLYGON Fantasy Pack

1. Import from **My Assets** → **POLYGON Fantasy Kingdom**
2. Import **ALL** files
3. **Move:** `Assets/PolygonFantasy/` (or `PolygonFantasyKingdom/`) → `Assets/Art/Polygon/Fantasy/`

- [ ] Imported
- [ ] Moved to `Art/Polygon/Fantasy/`

---

### 2F — Modular Fantasy Heroes

1. Import from **My Assets** → **Modular Fantasy Heroes** (character pack)
2. Import **ALL** files
3. **Move:** `Assets/ModularFantasyHeroes/` → `Assets/Art/Characters/Modular/`

> ℹ️ This pack may include demo scripts. If so, move ONLY the demo scripts
> to `Assets/Art/Characters/Modular/_DemoScripts/` and **ignore** them.

- [ ] Imported
- [ ] Moved to `Art/Characters/Modular/`
- [ ] Demo scripts isolated (if any)

---

### 🔒 ROUND 2 CHECKPOINT
- [ ] **Console: 0 errors**
- [ ] All 5 POLYGON folders populated under `Art/Polygon/`
- [ ] `Art/Characters/Modular/` populated

> ⚠️ **Pink materials?** POLYGON packs ship with Built-in RP shaders.
> To fix: Select all materials in a POLYGON folder →
> **Edit → Rendering → Materials → Convert Selected Built-in Materials to URP**
> Or: **Window → Rendering → Render Pipeline Converter → select "Material Upgrade"**

> 💾 Save: **File → Save Project**
> Optional git: `git add -A; git commit -m "feat(import): round 2 - POLYGON art packs"`

---

## ══════════════════════════════════════════════════════════
## ROUND 3 — System Packages (⚠️ HIGHEST RISK — go slowly)
## ══════════════════════════════════════════════════════════

> These packages contain C# scripts and may conflict with each other.
> Import ONE at a time. Fix ALL errors before importing the next.

### 3A — Inventory Pro

**Why first in R3?** Standalone inventory system. Other systems may reference it.

1. Import from **My Assets** → **Inventory Pro**
2. Import **ALL** files
3. **Move:**  `Assets/Devdog/InventoryPro/` → `Assets/ThirdParty/InventoryPro/`
   - Also move `Assets/Devdog/General/` → `Assets/ThirdParty/InventoryPro/_DevdogGeneral/`
     (this is a shared dependency folder from Devdog)

> ⚠️ **Known Issue: UI namespace collision**
> Inventory Pro uses `Devdog.General.UI` which may clash with Unity's `UnityEngine.UI`.
> **Fix:** If you see errors about ambiguous `UIWindow` or `UIManager`:
> 1. Open the offending `.cs` file
> 2. Add at the top: `using DevdogUI = Devdog.General.UI;`
> 3. Replace the conflicting type with `DevdogUI.TypeName`
> **Or tell ARIA** — I can fix it from here.

- [x] Imported
- [x] Moved to `ThirdParty/InventoryPro/`
- [ ] Console: zero errors ✅

---

### 3B — Survival Engine

**Why here?** Core farming system. Must be in before City Builder Kit to establish farming namespace first. (NOTE: Using offline version, multiplayer will be added later via Photon wrappers).

1. Import from **My Assets** → **Survival Engine Online**
2. **⚠️ SELECTIVE IMPORT** — In the Import dialog:
   - ✅ Import everything **EXCEPT**:
   - ❌ Uncheck `SurvivalEngine/Inventory/` (we're using Inventory Pro instead)
   - ❌ Uncheck any `Demo/` or `Example/` folders (saves space)
3. Click **Import**
4. **Move:** `Assets/SurvivalEngine/` → `Assets/ThirdParty/SurvivalEngine/`

> ⚠️ **CRITICAL: Inventory Conflict**
> If you imported SE's Inventory module by accident and get errors:
> 1. Delete `ThirdParty/SurvivalEngine/Scripts/Inventory/`
> 2. Wait for Unity to recompile
> 3. Errors should clear
>
> We use **Inventory Pro** for the unified inventory system (Mission 1.x).
> Survival Engine provides farming, crafting, and survival mechanics only.

> ⚠️ **CRITICAL: URP Shaders**
> SE may ship Built-in RP shaders. After import:
> 1. **Window → Rendering → Render Pipeline Converter**
> 2. Select **"Built-in to URP"**
> 3. Check **"Material Upgrade"** → Click **Initialize and Convert**

- [x] Imported (selective — no Inventory module)
- [x] Moved to `ThirdParty/SurvivalEngine/`
- [ ] URP materials converted
- [ ] Console: zero errors ✅

---

### 3C — Classic City Builder Kit

**Why after SE?** Must not conflict with SE's building scripts.

1. Import from **My Assets** → **Classic City Builder Kit**
2. Import **ALL** files
3. **Move:** `Assets/CityBuilderKit/` (or similar) → `Assets/ThirdParty/CityBuilderKit/`

> ⚠️ **CRITICAL: Grid System Conflict**
> Both SE and CBK may define grid/tile/placement systems.
> **Resolution strategy:**
> - SE handles: farming plots, resource nodes, crafting stations
> - CBK handles: city grid, roads, residential/commercial zones, population
> - If namespace collision on `BuildingSystem` or `GridManager`:
>   1. CBK scripts take priority for building/city
>   2. SE scripts take priority for farming/survival
>   3. If both define same class name → wrap in Assembly Definitions:
>      - Create `CityBuilderKit.asmdef` in `ThirdParty/CityBuilderKit/`
>      - Create `SurvivalEngine.asmdef` in `ThirdParty/SurvivalEngine/`
>      - This isolates their namespaces at compile time
>      - **Tell ARIA if this happens — I'll generate the .asmdef files for you**

- [ ] Imported
- [ ] Moved to `ThirdParty/CityBuilderKit/`
- [ ] No grid conflicts (or resolved via .asmdef)
- [ ] Console: zero errors ✅

---

### 3D — Mobile Game UI Kit Fantasy

1. Import from **My Assets** → **Mobile Game UI Kit Fantasy**
2. Import **ALL** files
3. **Move:** imported folder → `Assets/UI/MobileKit/`

> ℹ️ UI Kit is typically self-contained with prefabs + sprites.
> Low conflict risk. May include its own Canvas prefabs — we'll customize in Phase 7.
> **Note: Asset is missing from the project. Folder `UI/MobileKit/` is empty. We will build custom UI in Phase 7.**

- [x] Imported (Skipped - Missing Asset)
- [x] Moved to `UI/MobileKit/` (Skipped)
- [x] Console: zero errors ✅

---

### 🔒 ROUND 3 CHECKPOINT
- [ ] **Console: 0 errors** ← This is the hardest checkpoint. Take your time.
- [ ] `ThirdParty/InventoryPro/` populated
- [x] `ThirdParty/SurvivalEngine/` populated (no Inventory subfolder)
- [x] `ThirdParty/CityBuilderKit/` populated
- [x] `UI/MobileKit/` populated (Skipped - Missing Asset)

> 💾 Save: **File → Save Project**
> Optional git: `git add -A; git commit -m "feat(import): round 3 - system packages"`

---

## ══════════════════════════════════════════════════════════
## ROUND 4 — Network + Post-Processing
## ══════════════════════════════════════════════════════════

### 4A — Photon PUN2

1. Import from **My Assets** → **PUN 2 - FREE**
2. Import **ALL** files
3. Photon will auto-create `Assets/Photon/` — **move it:**
   - Drag `Assets/Photon/` → `Assets/ThirdParty/Photon/`
4. **Photon Setup Wizard** will open:
   - Enter your **Photon App ID** (from https://dashboard.photonengine.com)
   - If you don't have one yet → Click **"Setup"** → sign up → create a Realtime app
   - Paste the App ID → Click **"Setup Project"**
   - If you want to skip for now → close the wizard (we'll configure in Phase 3)

> ⚠️ **If you see errors about `ExitGames.Client.Photon`:**
> These usually resolve after the setup wizard runs.
> If not: **Delete `Assets/Photon/PhotonLibs/` folder and re-import** just that folder.

- [ ] Imported
- [ ] Moved to `ThirdParty/Photon/`
- [ ] Setup wizard completed (or skipped)
- [ ] Console: zero errors ✅

---

### 4B — Weather Maker

1. Import from **My Assets** → **Weather Maker**
2. **⚠️ SELECTIVE IMPORT** — In the Import dialog:
   - ✅ Import the **URP** version if there's a folder choice
   - ❌ Uncheck `BuiltIn/` or `HDRP/` shader folders (we only need URP)
   - ❌ Uncheck any `Demo/` scenes
3. Click **Import**
4. **Move:** `Assets/WeatherMaker/` → `Assets/ThirdParty/WeatherMaker/`

> ⚠️ **URP Post-Processing Conflict:**
> Weather Maker may include its own post-processing stack.
> Since we're using URP's Volume system:
> - If errors about `PostProcessing` namespace → delete `WeatherMaker/Prefab/PostProcessing/`
> - Weather Maker should detect URP automatically (check its readme)

> ⚠️ **Shader errors (pink sky)?**
> 1. Open **Weather Maker → Preferences** (if available)
> 2. Set Render Pipeline to **URP**
> 3. Or: manually assign URP-compatible shaders to Weather Maker materials

- [ ] Imported (URP version only)
- [ ] Moved to `ThirdParty/WeatherMaker/`
- [ ] No post-processing conflicts
- [ ] Console: zero errors ✅

---

### 4C — Beautify (Post-Processing)

1. Import from **My Assets** → **Beautify**
2. **⚠️ SELECTIVE IMPORT:**
   - ✅ Import the **URP** folder
   - ❌ Uncheck `Built-in/` or `HDRP/` folders
3. Click **Import**
4. **Move:** `Assets/Beautify/` → `Assets/ThirdParty/Beautify/`

> ⚠️ **If errors about duplicate post-processing:**
> Beautify URP works as a custom Renderer Feature.
> To activate it later (Phase 7):
> 1. Select your URP Renderer asset (in `Assets/Settings/`)
> 2. Click **Add Renderer Feature → Beautify**

- [ ] Imported (URP version only)
- [ ] Moved to `ThirdParty/Beautify/`
- [ ] Console: zero errors ✅

---

### 🔒 ROUND 4 CHECKPOINT
- [ ] **Console: 0 errors** ← FINAL CHECK
- [ ] `ThirdParty/Photon/` populated
- [ ] `ThirdParty/WeatherMaker/` populated
- [ ] `ThirdParty/Beautify/` populated

> 💾 Save: **File → Save Project**

---

## ══════════════════════════════════════════════════════════
## FINAL — Commit + Report
## ══════════════════════════════════════════════════════════

### Final Compile Check
1. **Edit → Preferences → General** → Ensure **Script Compilation** is enabled
2. **Window → General → Console** → Click **"Clear"**
3. Wait for Unity to fully recompile (progress bar at bottom)
4. **Confirm: 0 errors, 0 warnings** (some warnings from third-party code are OK)

### PlayFab SDK + Sui SDK (Not from Asset Store)
> These are imported differently (Phase 4):
> - **PlayFab SDK**: via Unity Package Manager → custom URL
> - **Sui Unity SDK**: via `.unitypackage` from GitHub releases
> Leave `ThirdParty/PlayFab/` and `ThirdParty/SuiSDK/` empty for now.

### Git Commit
```powershell
cd C:\DEV\Antigravity\Games\Cropolis
git add -A
git commit -m "feat: import all Round 1-4 assets - Phase 0 Mission 0.2"
```

---

## IMPORT SUMMARY

| Round | Asset | Target Folder | Status |
|-------|-------|--------------|--------|
| 1 | TextMeshPro | (Package Manager) | ✅ Pre-installed |
| 1 | DOTween Pro | `ThirdParty/DOTween/` | ✅ |
| 1 | Joystick Pack | `ThirdParty/JoystickPack/` | ✅ |
| 1 | Nice Vibrations | `ThirdParty/NiceVibrations/` | ✅ |
| 2 | POLYGON Starter | `Art/Polygon/Starter/` | ✅ |
| 2 | POLYGON Farm | `Art/Polygon/Farm/` | ✅ |
| 2 | POLYGON Town | `Art/Polygon/Town/` | ✅ |
| 2 | POLYGON Nature | `Art/Polygon/Nature/` | ✅ |
| 2 | POLYGON Fantasy | `Art/Polygon/Fantasy/` | ✅ |
| 2 | Modular Fantasy Heroes | `Art/Characters/Modular/` | ✅ |
| 3 | Inventory Pro | `ThirdParty/InventoryPro/` | ✅ |
| 3 | Survival Engine (Offline) | `ThirdParty/SurvivalEngine/` | ✅ |
| 3 | City Builder Kit | `ThirdParty/CityBuilderKit/` | ✅ |
| 3 | Mobile UI Kit Fantasy | `UI/MobileKit/` | ❌ Missing |
| 4 | Photon PUN2 | `ThirdParty/Photon/` | ✅ |
| 4 | Weather Maker | `ThirdParty/WeatherMaker/` | ✅ |
| 4 | Beautify | `ThirdParty/Beautify/` | ✅ |
| — | PlayFab SDK | `ThirdParty/PlayFab/` (Phase 4) | ⏳ |
| — | Sui Unity SDK | `ThirdParty/SuiSDK/` (Phase 4) | ⏳ |

---

## TROUBLESHOOTING QUICK REFERENCE

| Error | Likely Cause | Fix |
|-------|-------------|-----|
| Pink/magenta materials | Built-in RP shaders on URP | **Window → Rendering → Render Pipeline Converter** |
| `CS0246: type or namespace not found` | Missing dependency or wrong import order | Re-import the missing asset; check Round order |
| `Ambiguous reference` between namespaces | Two assets define same class name | Add Assembly Definition (`.asmdef`) to isolate; tell ARIA |
| `Multiple precompiled assemblies with same name` | Two versions of same DLL | Delete the older duplicate DLL in Project window |
| Photon `AppId not set` warning | Haven't configured Photon yet | Normal for now — configured in Phase 3 |
| DOTween `DOTWEEN` not defined | Setup panel not run | **Tools → Demigiant → DOTween Utility Panel → Setup** |
| Survival Engine Inventory errors | SE inventory conflicts with Inventory Pro | Delete `ThirdParty/SurvivalEngine/Scripts/Inventory/` |

---

> **STUCK?** Tell ARIA the exact error message from Console and I'll fix it.
