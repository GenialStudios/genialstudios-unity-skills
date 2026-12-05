---
name: project-structure
description: Unity project directory layout (Assets/!_Project/ root isolation), asset and script folder taxonomy, Assembly Definition (.asmdef) creation/naming/unidirectional dependency rules, and Prefab child hierarchy conventions. Make sure to use this skill whenever creating folders, moving assets, adding scripts, configuring .asmdef files, or structuring Prefabs in Unity.
---

# Unity Project Organization, Assemblies, and Prefab Structure

Standards for maintaining a clean, modular Unity project directory structure, strict assembly boundaries, and consistent Prefab hierarchies.

## References

Read these reference templates as needed:
- [references/assembly-templates.md](references/assembly-templates.md) — Complete directory tree reference and JSON templates for Runtime, Editor, and Test `.asmdef` files under the `GenialStudios` namespace

---

## 1. Project Root Structure

Ensure all first-party project content is isolated from third-party assets.

1. **Root Isolation**: Place all custom project content inside a single `Assets/!_Project/` directory.
2. **Top Sorting**: The `!` prefix is mandatory so the folder sorts to the top of the Unity Project window.
3. **Third-Party Code**: Place external non-UPM plugins inside `Assets/Plugins/`. Never mix custom code with third-party code.
4. **Packages**: Use the `Packages/` folder for UPM packages, local packages, and scoped registries.

```text
Assets/
├── !_Project/         # All custom content here
├── Plugins/           # Third-party assets
└── TextMesh Pro/      # External package assets
```

---

## 2. Internal Asset Organization

Organize assets logically by type inside `Assets/!_Project/`.

1. **Type-Based Folders**: Group assets by category (`Art`, `Audio`, `Input`, `Prefabs`, `Scenes`, `ScriptableObjects`, `Scripts`).
2. **Descriptive Sub-Folders**: Create clear sub-folders within each category (`Art/Materials`, `Art/Textures`, `Audio/SFX`, `Audio/Music`).

---

## 3. Script Organization

Maintain strict separation between runtime production code, editor tooling, and automated tests.

1. **Runtime**: Place all production scripts under `Assets/!_Project/Scripts/Runtime/`.
2. **Editor**: Place all editor-only scripts under `Assets/!_Project/Scripts/Editor/` so they are excluded from player builds.
3. **Tests**: Place all test scripts under `Assets/!_Project/Scripts/Tests/` (`EditMode/` and `PlayMode/`).
4. **Namespace Alignment**: The folder hierarchy inside `Scripts/` must mirror the C# `namespace` hierarchy (`GenialStudios.<Module>`).

---

## 4. Assembly Definition Creation Policy

Use `.asmdef` files to minimize recompilation scope and enforce architectural boundaries.

1. **Mandatory Module Separation**: Every major domain module (`Core`, `Gameplay`, `UI`, `Input`, `Networking`) must have its own `.asmdef`.
2. **Contextual Root Placement**: Place each `.asmdef` file at the root of the module folder it governs.
3. **Editor Isolation**: Configure every `Editor/` `.asmdef` to target the `Editor` platform exclusively.
4. **Test Isolation**: Configure every `Tests/` `.asmdef` as a test assembly (`"optionalUnityReferences": ["TestAssemblies"]`).

---

## 5. Assembly Naming Standard

Ensure assembly names match the `GenialStudios` namespace hierarchy.

1. **Name Format**: Use `GenialStudios.<Module>` (or `<YourStudio>.<Module>` if adopting this plugin outside GenialStudios), such as `GenialStudios.Core`, `GenialStudios.Gameplay`, `GenialStudios.UI`.
2. **Filename Match**: The `.asmdef` filename must match the `"name"` field inside the JSON file (`GenialStudios.Core.asmdef`).
3. **Root Namespace**: Set `"rootNamespace"` inside the `.asmdef` to match the assembly name.

**→ Reference: `references/assembly-templates.md`**

---

## 6. Assembly Dependency Management

Enforce unidirectional dependency flow across assemblies.

1. **Unidirectional Flow**: High-level assemblies may reference low-level assemblies (`Gameplay` references `Core`), but low-level assemblies must never reference high-level assemblies (`Core` never references `Gameplay`).
2. **UI Isolation**: `UI` assemblies should reference `Core` or data/contract assemblies rather than deep `Gameplay` implementations.
3. **Editor Direction**: `Editor` assemblies may reference `Runtime` assemblies, never the reverse.
4. **Explicit Package References**: Declare external package assemblies (such as `Unity.InputSystem` or `Unity.Netcode.Runtime`) explicitly in the `"references"` array.

```text
GenialStudios.Core  ←  GenialStudios.Gameplay  ←  GenialStudios.UI
(Low level)                                       (High level)
```

---

## 7. Prefab Hierarchy Structure

Standardize the internal child hierarchy of Prefabs so component lookups and visual separation remain predictable.

1. **Root**: Holds the primary domain `MonoBehaviour` / `NetworkBehaviour` and `Rigidbody`.
2. **Model**: Child `GameObject` holding `MeshRenderer`, `SkinnedMeshRenderer`, and `Animator`.
3. **Colliders**: Child `GameObject` holding collision shapes (when not placed directly on Root).
4. **Effects**: Child `GameObject` holding `ParticleSystem` and visual effects.
5. **Audio**: Child `GameObject` holding `AudioSource` components.

```text
Player/ (Root)
├── Model/
├── Colliders/
├── Effects/
└── Audio/
```
