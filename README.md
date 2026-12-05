<div align="center">

<img src="assets/logo.svg" width="84" alt="GenialStudios Unity Standards Logo">

# GenialStudios Unity Standards

**Opinionated Unity 6+ engineering rules and modular C# skills for Antigravity**  
*Explicit C# · Awaitable Async · Zero-GC Pooling · Addressables · New Input System · Netcode (NGO) · NUnit · Safe Refactoring*

[![Unity](https://img.shields.io/badge/Unity-6%2B-222C37?logo=unity&logoColor=white)](https://unity.com)
[![Antigravity](https://img.shields.io/badge/Antigravity-Plugin-5d5bd6)](#quick-start)
[![Version](https://img.shields.io/badge/Version-0.2.0-0071C5)](plugin.json)
[![Built with AI-Assisted](https://img.shields.io/badge/Built%20with-AI--Assisted-7c3aed)](#about--support)
[![License: MIT](https://img.shields.io/badge/License-MIT-green.svg)](LICENSE)

[Skills](#whats-included) · [How It Works](#how-it-works) · [Quick Start](#quick-start) · [Layout](#repository-layout) · [Support](#about--support)

</div>

---

## What's Included

This Antigravity plugin bundles always-on engineering mandates (`rules/AGENTS.md`) and eight granular, self-contained skills with concrete C# reference implementations. Every skill focuses strictly on **code quality, architecture, and safety**—complementing the official Unity plugin (`unity-cli`, `unity-pipeline`, `build-multiplayer-game`, URP, UI, Physics) with zero duplication.

| Component | Type | Focus |
| --- | --- | --- |
| **`rules/AGENTS.md`** | Rule | Always-on summary of core mandates enforced in every session. |
| **`csharp-standards`** | Skill | Explicit typing (`no var`), zero inline comments, external XML `<include>` docs, explicit `Get`/`Set` methods, `System.Action` events, KISS/DRY, and overload chaining. |
| **`monobehaviour-architecture`** | Skill | Deterministic `MonoBehaviour` vertical layout, `ScriptableObject` data separation, component caching, thin physics callbacks, scene dividers, and Unity 6 `Awaitable` (no Coroutines). |
| **`memory-and-assets`** | Skill | Zero-allocation runtime loops (`StringBuilder` + `TMP_Text.SetText`), native `UnityEngine.Pool.ObjectPool<T>`, and async `Addressables` with deterministic release. |
| **`project-structure`** | Skill | `Assets/!_Project/` root isolation, folder taxonomy, `Runtime`/`Editor`/`Tests` `.asmdef` boundaries with unidirectional dependencies, and Prefab child hierarchy. |
| **`input-system`** | Skill | `com.unity.inputsystem` setup, state-driven `.inputactions` Action Maps, generated C# wrapper lifecycle, and runtime interactive rebinding with JSON persistence. |
| **`netcode-ngo`** | Skill | Code-level NGO standards: `OnNetworkSpawn`/`OnNetworkDespawn`, explicit `NetworkVariable<T>` permissions, reactive `OnValueChanged` syncing, and server-validated RPCs. |
| **`testing-standards`** | Skill | Deterministic NUnit Edit Mode and Play Mode tests using AAA structure, `Assert.That` constraints, `Awaitable` async tests, and isolated test `.asmdef` files. |
| **`refactoring-safety`** | Skill | Sacred Names policy (no unsolicited renames), `[SerializeField]` protection with `[FormerlySerializedAs]`, and pre-flight confirmation for structural refactors. |

---

## How It Works

```text
Antigravity Agent Session
  ├── genialstudios-unity (this plugin)
  │     ├── rules/AGENTS.md ──► Always-on C# & Unity 6+ guardrails
  │     └── skills/*        ──► Loaded on demand with C# reference implementations
  └── Official Unity Plugin (recommended companion)
        ├── unity-cli / unity-pipeline ──► Compile, console checks, scene/test automation
        └── build-multiplayer-game     ──► Topology, matchmaking, Relay & transport setup
```

> [!TIP]
> Pair this plugin with the official Unity plugin so your agent can compile scripts, read console errors, and run tests via `unity-cli` / `unity-pipeline` while strictly enforcing these code standards.

---

## Quick Start

### 1. Prerequisites

- Antigravity installed locally
- Unity 6+ project
- *(Recommended)* Official Unity plugin for Editor automation (`unity-cli` / `unity-pipeline`)

### 2. Install

Clone directly into your Antigravity plugins folder:

```bash
git clone https://github.com/GenialStudios/genialstudios-unity-skills.git \
  ~/.gemini/config/plugins/genialstudios-unity
```

*(On Windows PowerShell, clone into `$env:USERPROFILE\.gemini\config\plugins\genialstudios-unity`.)*

### 3. Customize for Your Studio *(Optional)*

`GenialStudios` is used as the default root namespace in `rules/AGENTS.md` and reference examples. If you adopt this plugin for another team or project, replace `GenialStudios` with your own root namespace consistently across your project rules or fork.

### 4. Verify

Start a new Antigravity session in any Unity project and confirm that **GenialStudios Unity Standards** (`v0.2.0`) is enabled with all eight skills discoverable.

---

## Repository Layout

```text
genialstudios-unity/
├── .antigravity-plugin/
│   └── plugin.json
├── assets/
│   └── logo.svg
├── rules/
│   └── AGENTS.md
├── skills/
│   ├── csharp-standards/
│   ├── input-system/
│   ├── memory-and-assets/
│   ├── monobehaviour-architecture/
│   ├── netcode-ngo/
│   ├── project-structure/
│   ├── refactoring-safety/
│   └── testing-standards/
├── LICENSE
├── plugin.json
└── README.md
```

---

## About & Support

Created and maintained by **GenialStudios** using **AI-assisted development** to keep Unity 6+ codebases clean, modular, and consistent across human and agent workflows. Issues, ideas, and pull requests are welcome.

Provided as-is under the [MIT License](LICENSE).
