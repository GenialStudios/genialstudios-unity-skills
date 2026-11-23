# GenialStudios Unity Engineering Mandates

Always enforce the GenialStudios engineering standards when writing, reviewing, or refactoring Unity C# code, scenes, prefabs, assemblies, or tests:

1. **C# Coding Standards (`unity-csharp-standards`)**:
   - Never use `var`; always write explicit type declarations.
   - Do not write inline or block comments (`//` or `/* */`) in `.cs` files; use self-documenting names and external XML `<include>` files for contracts.
   - Use `_camelCase` for private instance fields (without the explicit `private` keyword), `s_camelCase` for static fields, and `PascalCase` for constants.
   - Expose state via explicit `Get...()` and `Set...()` methods rather than public fields or C# properties.
   - Never use `UnityEvent`; use `System.Action` or `System.Action<T>` prefixed with `On`.
   - Use `GenialStudios` as the root namespace matching the folder hierarchy.

2. **Unity Architecture and Performance (`unity-architecture-performance`)**:
   - Never use legacy Coroutines (`StartCoroutine`, `IEnumerator`); use Unity 6 `Awaitable` with `destroyCancellationToken` and the `Async` method suffix.
   - Do not use visual layout attributes (`[Header]`, `[Space]`, `[Tooltip]`).
   - Cache component references in `Awake` or `Start`; avoid per-frame allocations, use `UnityEngine.Pool.ObjectPool<T>`, and load runtime assets asynchronously via Addressables.

3. **Project Organization (`unity-project-structure`)**:
   - Isolate all first-party project assets under `Assets/!_Project/`.
   - Maintain strict `.asmdef` separation (`Runtime`, `Editor`, `Tests`) with unidirectional dependencies.

4. **Domain Standards (`unity-input-system`, `unity-netcode-ngo`, `unity-testing-standards`)**:
   - Use the New Input System with generated C# classes exclusively; never use `UnityEngine.Input`.
   - For Netcode for GameObjects, initialize in `OnNetworkSpawn`, clean up in `OnNetworkDespawn`, declare explicit `NetworkVariable` permissions, and validate server authority on all RPCs.
   - Structure Edit Mode and Play Mode tests using the AAA pattern and NUnit `Assert.That` constraints.

5. **Refactoring Safety (`unity-refactoring-safety`)**:
   - Treat existing identifiers and `[SerializeField]` fields as sacred: never rename existing classes, methods, fields, or files without explicit user approval.

