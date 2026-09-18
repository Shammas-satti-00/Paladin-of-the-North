<img width="1094" height="609" alt="WhatsApp Image 2026-09-17 at 11 27 42 PM" src="https://github.com/user-attachments/assets/36457e28-6a7e-46f7-ae98-b56607c91de0" />

# Paladin of the North

> ⚠️ **⚠️ Active Prototype — This project is in ongoing development. Core systems (environment, combat, movement) are playable, with more content and polish being added over time.**

---

## Overview

**Paladin of the North** is a Unity 6 3D game project set in a rich Viking-themed environment. The game draws on Norse mythology and medieval Scandinavian aesthetics, featuring immersive water simulations, dynamic lighting, and a detailed Viking village built with high-quality assets.

The project is being developed with the **Universal Render Pipeline (URP 17)** and leverages Unity's latest **Render Graph API** for advanced rendering features.

---

## Features

- 🏔️ **Viking Village Environment** — Detailed terrain, buildings, and props from the Viking Village asset pack
- 🌊 **Boat Attack Water System** — Real-time ocean simulation with:
  - Gerstner wave simulation using Unity Jobs
  - Water FX render pass (foam, ripples, wakes)
  - Caustics rendering pass
  - Planar reflections
  - Buoyancy physics for floating objects
- 🎨 **URP 17 Render Graph** — Full migration to Unity 6's Render Graph API for rendering passes
- 💡 **Dynamic Lighting & Post Processing** — URP-based post processing pipeline with multiple quality presets
- 🎮 **Multiple Quality Presets** — From Mobile to PC and Beautiful render pipeline configurations

---

## Requirements

| Tool | Version |
|------|---------|
| Unity | 6000.0.17f1 (Unity 6) |
| Render Pipeline | Universal Render Pipeline (URP) 17.6.0 |
| Platform | PC / Windows (primary) |

---

## Project Structure

```
Assets/
├── Settings/               # URP pipeline assets (quality presets)
├── UI/                     # UI images and assets
└── Viking Village/
    ├── Boat Attack Water System/
    │   ├── Scripts/
    │   │   ├── BuoyantObject.cs          # Buoyancy physics for objects
    │   │   ├── GerstnerWavesJobs.cs      # GPU-accelerated wave simulation
    │   │   ├── LocalToWorldJob.cs        # Jobs for transform conversion
    │   │   ├── Water.cs                  # Core water manager
    │   │   ├── Data/                     # Water resource & settings data
    │   │   └── Rendering/
    │   │       ├── WaterSystemFeature.cs # URP Renderer Feature (Render Graph)
    │   │       └── PlanarReflections.cs  # Real-time planar reflections
    │   └── Shaders/                      # Water shaders
    ├── Materials/                        # Viking Village materials
    ├── Models/                           # 3D models (terrain, buildings, etc.)
    ├── Prefabs/                          # Prefabs (boats, buildings, etc.)
    └── Rendering/                        # Render pipeline assets

ProjectSettings/
Packages/
```

---

## Development Status

🚧 **Under Development** — This project is a work in progress.

### Current Progress
- [x] Project setup with Unity 6 and URP 17
- [x] Viking Village environment integration
- [x] Water system migration to URP 17 Render Graph API
- [x] Fixed all CS0115/CS0534 compilation errors from URP API breaking changes
- [x] Fixed deprecated `GetInstanceID()` → `GetHashCode()` for Unity 6 compatibility
- [ ] Gameplay mechanics (combat, exploration)
- [ ] Main character — Paladin of the North
- [ ] Quest / story system
- [ ] Audio & music
- [ ] Level design and level flow
- [ ] Mobile platform optimization

---

## URP 17 Migration Notes

This project was migrated from legacy URP to **URP 17 (Unity 6)** which introduced breaking changes to the `ScriptableRenderPass` API:

| Legacy API | URP 17 API |
|---|---|
| `OnCameraSetup()` | Removed — use `RecordRenderGraph()` |
| `Execute()` | Removed — use `SetRenderFunc` inside `RecordRenderGraph()` |
| `ConfigureTarget()` | Removed — use `builder.SetRenderAttachment()` |
| `ConfigureClear()` | Removed — use `context.cmd.ClearRenderTarget()` |
| `Object.GetInstanceID()` | Obsolete — use `GetHashCode()` for non-ECS |

---

## Getting Started

1. Clone this repository:
   ```bash
   git clone https://github.com/Shammas-satti-00/Paladin-of-the-North.git
   ```

2. Open the project in **Unity 6000.0.17f1** or later.

3. Wait for Unity to import all packages and assets.

4. Open the main scene and press **Play**.

> **Note:** The project uses the Universal Render Pipeline. If you see pink materials or rendering issues, ensure URP is correctly installed and your Graphics settings are pointing to the correct URP Asset.

---

## Developer

**Shammas Satti**
- GitHub: [@Shammas-satti-00](https://github.com/Shammas-satti-00)
- Email: shammassatti00@gmail.com

---

## License

This project is for educational and personal portfolio purposes.
Third-party assets (Viking Village, Boat Attack Water System) are used under their respective licenses from the Unity Asset Store.

---

*⚔️ The Paladin rides North — development continues...*
