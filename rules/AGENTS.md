# GenialStudios Unity Engineering Mandates

Always enforce these engineering standards when writing, reviewing, or refactoring Unity 6+ C# code, scenes, prefabs, assemblies, or tests:

1. **C# Coding Standards (`csharp-standards`)**:
   - Never use `var`; always write explicit type declarations.
   - Do not write inline or block comments (`//` or `/* */`) in `.cs` files; rely on self-documenting names and external XML `<include>` files for contracts.
   - Use `_camelCase` for private instance fields (without an explicit `private` keyword), `s_camelCase` for static fields, and `PascalCase` for constants.
   - Expose state via explicit `Get...()` and `Set...()` methods rather than public fields or C# properties.
   - Never use `UnityEvent`; use `System.Action` or `System.Action<T>` prefixed with `On`.
   - Use `GenialStudios` as the default root namespace matching the folder hierarchy (teams adopting this plugin may substitute their own studio root namespace consistently).

2. **MonoBehaviour Architecture (`monobehaviour-architecture`)**:
   - Never use legacy Coroutines (`StartCoroutine`, `IEnumerator`); use Unity 6 `Awaitable` with `destroyCancellationToken` and the `Async` method suffix.
   - Do not use visual layout attributes (`[Header]`, `[Space]`, `[Tooltip]`).
   - Cache component references in `Awake` or `Start`, keep physics callbacks thin, and store shared tuning data in `ScriptableObject` assets.

3. **Memory, Pooling, and Assets (`memory-and-assets`)**:
   - Avoid per-frame heap allocations; pre-allocate and reuse collections and `StringBuilder` (`TMP_Text.SetText`).
   - Use `UnityEngine.Pool.ObjectPool<T>` for frequently spawned objects and load/release runtime assets asynchronously via Addressables (never `Resources.Load`).

4. **Project Organization (`project-structure`)**:
   - Isolate all first-party project assets under `Assets/!_Project/`.
   - Maintain strict `.asmdef` separation (`Runtime`, `Editor`, `Tests`) with unidirectional dependencies.

5. **Domain Standards (`input-system`, `cinemachine`, `netcode-ngo`, `testing-standards`)**:
   - Use the New Input System with generated C# classes exclusively; never use legacy `UnityEngine.Input`.
   - Use Unity 6 Cinemachine 3 (`Unity.Cinemachine`, `CinemachineBrain` + priority `CinemachineCamera` rigs) for dynamic 3D/2D camera follow, smooth blends, and station framing rather than manual camera-lerp scripts; never use legacy Cinemachine 2 (`CinemachineVirtualCamera`).
   - For Netcode for GameObjects, initialize in `OnNetworkSpawn`, clean up in `OnNetworkDespawn`, declare explicit `NetworkVariable` permissions, and validate server authority on all RPCs. Defer network topology, Relay, and session setup to the official Unity plugin (`build-multiplayer-game`).
   - Structure Edit Mode and Play Mode tests using the AAA pattern, NUnit `Assert.That` constraints, and `Awaitable` async tests.

6. **Refactoring Safety (`refactoring-safety`)**:
   - Treat existing identifiers and `[SerializeField]` fields as sacred: never rename existing classes, methods, fields, or files without explicit user approval (and `[FormerlySerializedAs]` when preserving serialized data).
   - Before refactoring complex or legacy code, lock in current behavior with characterization tests (`testing-standards`) and verify complexity reduction before/after with `lizard` (target CCN `≤ 10`, max nesting `≤ 3`, named constants, guard clauses, lookup tables, and DRY helpers).

7. **Editor Verification**:
   - After C# edits, verify compilation and console errors using the official Unity plugin (`unity-cli` / `unity-pipeline`) when available, preserving `.meta` files and GUIDs on any asset move or deletion.
