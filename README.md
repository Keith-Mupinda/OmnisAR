# OmnisAR

**OmnisAR** is an **Augmented Reality (AR) based informational system** that addresses the limits of traditional learning by offering an AR platform with interactive educational content and real-time environmental information—improving both academic learning and the overall campus experience.

Built in **Unity** with **AR Foundation**, **Vuforia Engine**, and **Firebase**, the project uses **Git LFS** for large assets and targets **Android (ARCore)** and **iOS (ARKit)**.

---

## The problem

Traditional learning and campus life face well-known limitations:

- **Complex concepts** — Many students struggle to understand and retain difficult material when it is delivered only through lectures and static materials.
- **Visual-heavy subjects** — Disciplines such as medicine, manufacturing, and IT are hard to grasp from 2D textbooks and slides; spatial and hands-on understanding is often missing.
- **Low interactivity** — Without interaction and practical application, engagement drops and retention suffers.
- **Campus navigation** — Large university campuses make it difficult to find subject-related facilities, labs, and resources.

OmnisAR is designed to tackle these issues by bringing learning and wayfinding into an AR layer over the real world.

---

## Objectives

OmnisAR pursues three main goals:

1. **Interactive 3D learning repository** — Provide a growing set of interactive 3D learning experiences for multiple courses and disciplines (e.g. medicine, manufacturing, IT), so learners can explore and manipulate concepts in AR.
2. **Live campus navigation** — Implement real-time navigation for school and campus, helping users locate buildings, labs, and facilities from their current position.
3. **Interactive information overlay** — Deliver contextual, interactive information over the physical environment so that places and objects can be identified and explained in AR.

Together, these objectives define OmnisAR as an AR informational system for education and campus life.

---

## Features

- **AR object placement** — Place and manipulate 3D models in the real world via plane detection
- **Touch gestures** — One-finger drag to move; two-finger pinch/rotate to scale and rotate AR objects
- **Multi-scene navigation** — Home screen, classroom-style scenes (Class, Class2), and subject-specific scenes (e.g. Jet Turbine, Lungs, Chemistry)
- **Vuforia Engine** — Image/target-based AR capabilities
- **Firebase** — Analytics and other Firebase services (configurable)
- **GLTFast** — Fast glTF/GLB model loading for 3D assets
- **Cross-platform XR** — ARCore (Android) and ARKit (iOS) via AR Foundation

In practice, this supports the three objectives above: subject-specific scenes (e.g. Lungs, Jet Turbine, Chemistry) form the 3D learning repository; the Navigation scene supports campus wayfinding; and InfoOverlay and AR overlays deliver contextual information in real time.

---

## Prerequisites

| Requirement | Version / Notes |
|-------------|-----------------|
| **Unity** | **6000.0.31f1** (Unity 6) — [Download](https://unity.com/download) |
| **Git LFS** | Required for cloning (see below) |
| **Android** | Android SDK, ARCore support on device |
| **iOS** | Xcode (Mac), ARKit-capable device |

---

## Repository Setup (Git LFS)

This repository uses **Git LFS** for large files (scenes, models, videos, Vuforia/Firebase binaries). You **must** have Git LFS installed and pull LFS objects when cloning.

### 1. Install Git LFS

- **Windows**: [Git LFS downloads](https://git-lfs.github.com/) or `winget install GitHub.GitLFS`
- **macOS**: `brew install git-lfs`
- **Linux**: `sudo apt install git-lfs` (Debian/Ubuntu) or equivalent

Then run once per machine:

```bash
git lfs install
```

### 2. Clone the repository

**Option A — Fresh clone (recommended)**

```bash
git clone https://github.com/Keith-Mupinda/OmnisAR.git
cd OmnisAR
git lfs pull
```

**Option B — If you already cloned without LFS**

```bash
cd OmnisAR
git lfs install
git lfs pull
```

LFS tracks (among others): `.unity` scenes, `.fbx`, `.wav`, `.mp4`, `.tgz` (e.g. Vuforia package), `.bundle`/`.so` (e.g. Firebase plugins), and other large binaries. Without `git lfs pull`, these files will be small pointer files and the project will not open or build correctly.

---

## Unity Project Setup

### 1. Open the project in Unity

1. Launch **Unity Hub**.
2. **Add** → select the `OmnisAR` folder (the one containing `Assets`, `Packages`, `ProjectSettings`).
3. Unity will detect **Unity 6000.0.31f1**. Use that version (or the same major/minor if you have a different patch).
4. Open the project. The first open may take a few minutes while Unity imports assets and resolves packages.

### 2. Package resolution

- **Vuforia Engine** is included as a local package: `com.ptc.vuforia.engine` (from `com.ptc.vuforia.engine-11.0.4.tgz`). It is tracked by LFS; ensure LFS has been pulled so the `.tgz` is present under `Packages`.
- If the Package Manager shows errors, use **Window → Package Manager**, then **Refresh** or **Resolve**.
- **External Dependency Manager** (EDM4U) may run and resolve Android/iOS dependencies; accept and let it finish.

### 3. Vuforia Engine license (required for build)

Vuforia requires a free license key for development and deployment:

1. Create an account and app at [Vuforia Developer Portal](https://developer.vuforia.com/).
2. In Unity: **Vuforia Engine → Configuration** (or **Edit → Project Settings → Vuforia**).
3. Paste your **App License Key** and save.

Without a valid key, Vuforia-based features may not work in builds.

### 4. Firebase (optional)

The project includes Firebase (e.g. Analytics). If you use Firebase features:

- Replace the placeholder config with your own:
  - **Android**: `Assets/StreamingAssets/google-services.json` (and `Assets/GoogleJSON/google-services.json` if used).
  - **Desktop**: `Assets/StreamingAssets/google-services-desktop.json` (if used).
- Get these from [Firebase Console](https://console.firebase.google.com/) → Project Settings → Your apps.
- **External Dependency Manager** will use these when resolving Android dependencies.

### 5. Scenes and build settings

Main scenes under `Assets/Scenes/` include:

- `HomeScreen` — Entry point
- `Class`, `Class2` — Classroom flows
- `JetTurbine`, `Lungs` — Interactive 3D learning (manufacturing/engineering, anatomy)
- `Navigation` — Campus wayfinding and live navigation
- `InfoOverlay` — Interactive information overlay in AR

To build: **File → Build Settings** → add the scenes you need, set the correct platform (Android/iOS), then **Build** or **Build And Run**.

---

## Building for Device

### Android

1. **File → Build Settings** → **Android** → **Switch Platform** (if needed).
2. **Player Settings** (e.g. **Edit → Project Settings → Player**):
   - Set **Minimum API Level** to a level that supports ARCore (typically API 24+).
   - Under **XR Plug-in Management**, enable **ARCore** for Android.
3. Connect an ARCore-supported device with USB debugging, or use an emulator with an ARCore-supported system image.
4. **Build And Run** and install the APK.

### iOS

1. **File → Build Settings** → **iOS** → **Switch Platform**.
2. Under **XR Plug-in Management**, enable **ARKit** for iOS.
3. Build an Xcode project, open it in Xcode on a Mac, then build and run on an ARKit-capable device (ARKit does not run in the simulator for camera AR).

---

## Project Structure (summary)

```
OmnisAR/
├── Assets/
│   ├── Scripts/           # C# scripts (AR placement, manipulation, UI, chemistry, etc.)
│   ├── Scenes/            # Unity scenes (learning, navigation, info overlay)
│   ├── Prefabs/           # 3D models, AR prefabs (e.g. anatomy, chemistry, drone)
│   ├── Firebase/          # Firebase SDK and plugins (some binaries via LFS)
│   ├── UI/                # UI art and prefabs
│   ├── Materials/, Animations/, etc.
│   └── StreamingAssets/   # google-services.json and other runtime assets
├── Packages/
│   ├── manifest.json      # Unity packages (AR Foundation, Vuforia, Input System, etc.)
│   └── com.ptc.vuforia.engine-11.0.4.tgz   # Vuforia (LFS)
├── ProjectSettings/
└── .gitattributes         # LFS rules for large files
```

---

## Key dependencies (from `Packages/manifest.json`)

- **AR Foundation** 6.0.5, **ARCore** 6.0.5, **ARKit** 6.0.5
- **Vuforia Engine** 11.0.4 (local `.tgz` package, LFS)
- **Unity Input System** 1.11.2
- **GLTFast** 6.12.1
- **Timeline**, **UGUI**, **Visual Scripting**, **Collab Proxy**, etc.

---

## Troubleshooting

| Issue | What to try |
|-------|---------------------|
| **Missing or empty large files** | Run `git lfs pull` and ensure Git LFS is installed (`git lfs install`). |
| **Vuforia errors in build** | Add a valid Vuforia App License Key (Vuforia Engine → Configuration). |
| **Firebase / Google Play resolution errors** | Ensure `google-services.json` is present if you use Firebase; run **Assets → External Dependency Manager → Resolve**. |
| **AR not working on device** | Enable ARCore/ARKit in **XR Plug-in Management** for the correct platform; use a supported device and OS version. |
| **Wrong Unity version** | Use **Unity 6000.0.31f1** (or same 6000.0.x) as in `ProjectSettings/ProjectVersion.txt`. |

---

## License and repository

- **Repository**: [https://github.com/Keith-Mupinda/OmnisAR](https://github.com/Keith-Mupinda/OmnisAR)
- Third-party assets (e.g. Vuforia, Firebase, Joystick Pack, store assets) follow their own licenses; check their terms for distribution and use.

---

## Contributing

1. Clone with Git LFS (`git clone` then `git lfs pull`).
2. Open in Unity 6000.0.31f1, resolve packages, and add your Vuforia key (and Firebase config if needed).
3. Create a branch, make changes, and open a Pull Request.

If you add new large binary types (e.g. new model or video formats), consider adding them to `.gitattributes` with `filter=lfs diff=lfs merge=lfs -text` so they are stored in LFS.
