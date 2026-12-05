# Project Directory Tree and `.asmdef` Templates

## Recommended `Assets/!_Project/` Layout

```text
Assets/!_Project/
├── Art/
│   ├── Materials/
│   ├── Meshes/
│   └── Textures/
├── Audio/
│   ├── Music/
│   └── SFX/
├── Input/
│   └── PlayerInputActions.inputactions
├── Prefabs/
├── Scenes/
├── ScriptableObjects/
└── Scripts/
    ├── Runtime/
    │   ├── Core/
    │   │   └── GenialStudios.Core.asmdef
    │   ├── Gameplay/
    │   │   └── GenialStudios.Gameplay.asmdef
    │   └── UI/
    │       └── GenialStudios.UI.asmdef
    ├── Editor/
    │   └── GenialStudios.Editor.asmdef
    └── Tests/
        ├── EditMode/
        │   └── GenialStudios.Tests.EditMode.asmdef
        └── PlayMode/
            └── GenialStudios.Tests.PlayMode.asmdef
```

---

## Runtime Assembly Template (`GenialStudios.Gameplay.asmdef`)

```json
{
    "name": "GenialStudios.Gameplay",
    "rootNamespace": "GenialStudios.Gameplay",
    "references": [
        "GenialStudios.Core",
        "Unity.InputSystem",
        "Unity.Netcode.Runtime"
    ],
    "includePlatforms": [],
    "excludePlatforms": [],
    "allowUnsafeCode": false,
    "overrideReferences": false,
    "precompiledReferences": [],
    "autoReferenced": true,
    "defineConstraints": [],
    "versionDefines": [],
    "noEngineReferences": false
}
```

---

## Editor Assembly Template (`GenialStudios.Editor.asmdef`)

```json
{
    "name": "GenialStudios.Editor",
    "rootNamespace": "GenialStudios.Editor",
    "references": [
        "GenialStudios.Core",
        "GenialStudios.Gameplay"
    ],
    "includePlatforms": [
        "Editor"
    ],
    "excludePlatforms": [],
    "allowUnsafeCode": false,
    "overrideReferences": false,
    "precompiledReferences": [],
    "autoReferenced": true,
    "defineConstraints": [],
    "versionDefines": [],
    "noEngineReferences": false
}
```

---

## Edit Mode Test Assembly Template (`GenialStudios.Tests.EditMode.asmdef`)

```json
{
    "name": "GenialStudios.Tests.EditMode",
    "rootNamespace": "GenialStudios.Tests.EditMode",
    "references": [
        "UnityEngine.TestRunner",
        "UnityEditor.TestRunner",
        "GenialStudios.Core",
        "GenialStudios.Gameplay"
    ],
    "includePlatforms": [
        "Editor"
    ],
    "excludePlatforms": [],
    "allowUnsafeCode": false,
    "overrideReferences": true,
    "precompiledReferences": [
        "nunit.framework.dll"
    ],
    "autoReferenced": false,
    "defineConstraints": [
        "UNITY_INCLUDE_TESTS"
    ],
    "versionDefines": [],
    "noEngineReferences": false
}
```

