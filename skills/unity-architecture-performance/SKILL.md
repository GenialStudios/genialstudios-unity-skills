---
name: unity-architecture-performance
description: Unity MonoBehaviour architecture, Inspector serialization rules, Awaitable async patterns, GC memory optimization, UnityEngine.Pool object pooling, and Addressables async asset management. Use when designing Unity components, optimizing runtime memory/GC, pooling objects, or loading assets asynchronously.
---

# Unity Architecture and Performance Standards

Guidelines for clean `MonoBehaviour` architecture, zero-allocation runtime loops, native object pooling, and asynchronous asset loading in Unity 6+.

## References

Read these reference implementations as needed:
- [references/monobehaviour-layout.cs](references/monobehaviour-layout.cs) — Canonical `MonoBehaviour` vertical ordering, `[RequireComponent]`, `[SerializeField]` encapsulation, and `Awaitable` with `destroyCancellationToken`
- [references/memory-and-pooling.cs](references/memory-and-pooling.cs) — Zero-allocation `StringBuilder` UI updates and native `UnityEngine.Pool.ObjectPool<T>` setup
- [references/addressables-loading.cs](references/addressables-loading.cs) — Asynchronous asset loading and lifecycle release using `Addressables` and `Awaitable`

---

## 1. Serialization Standards

Keep configuration data decoupled and Inspector bindings strict.

- **Data-Driven (`ScriptableObject`)**: Store shared configuration data (speeds, base stats, IDs) in `ScriptableObject` assets rather than `MonoBehaviour` instances to support runtime balancing.
- **Encapsulation**: Apply `[SerializeField]` to private fields. Never expose public fields for data.
- **No Layout Attributes**: Do not use `[Header]`, `[Space]`, or `[Tooltip]` in `.cs` files.
- **Inspector Commitment**: Do not write defensive `null` checks for fields marked with `[SerializeField]`; treat Inspector assignment as a required contract.
- **Inspector Stability**: Warn the user before renaming any `[SerializeField]` field so serialized scene/prefab data is not lost.

---

## 2. Component Management

Cache references during initialization and keep physics callbacks thin.

- **No Defensive Checks**: Do not null-check components guaranteed by `[RequireComponent(typeof(T))]`; let missing dependencies fail fast.
- **Reference Caching**: Cache self-components in `Awake` and external references in `Start`. Never call `GetComponent`, `Find`, or `CompareTag` inside `Update`, `FixedUpdate`, or `LateUpdate`.
- **Decoupled Physics Callbacks**: Keep business logic out of `OnTriggerEnter` and `OnCollisionEnter`; use those callbacks only to dispatch events or state transitions.

---

## 3. Unity Lifecycle Callbacks

Assign responsibilities to the appropriate Unity lifecycle methods.

- **Event Subscription**: Subscribe to C# events in `OnEnable` and unsubscribe in `OnDisable`.
- **Update Loop Separation**:
  - `Update`: Frame-dependent logic (input polling, visual interpolation).
  - `FixedUpdate`: Physics simulation (`Rigidbody` forces and velocity).
  - `LateUpdate`: Camera tracking and post-movement adjustments.

---

## 4. Class Vertical Layout

Follow a deterministic vertical structure across all `MonoBehaviour` classes.

- **Same-Type Field Grouping**: Group related serialized fields of the same type on a single line (`[SerializeField] float _minSpeed, _maxSpeed;`).
- **Vertical Member Ordering**:
  1. Serialized Fields (`[SerializeField]`)
  2. Private Fields
  3. Explicit Getters and Setters (`Get...`, `Set...`)
  4. Unity Lifecycle Methods (`Awake` -> `OnEnable` -> `Start` -> `Update` -> `FixedUpdate` -> `LateUpdate` -> `OnDisable` -> `OnDestroy`)
  5. Custom Public and Private Methods

**→ Code: `references/monobehaviour-layout.cs`**

---

## 5. Scene Hierarchy Organization

Organize scene root objects into clear top-level dividers:
- `--- SYSTEMS ---`
- `--- LEVEL ---`
- `--- DYNAMIC ---`

---

## 6. Asynchronous Operations (`Awaitable`)

Use Unity 6 `Awaitable` exclusively for asynchronous workflows on the main thread.

- **`Awaitable` Only**: Legacy Coroutines (`StartCoroutine`, `IEnumerator`) are strictly forbidden.
- **Cancellation Token**: Always pass `destroyCancellationToken` to asynchronous calls so pending tasks cancel cleanly when the `GameObject` is destroyed.
- **`Async` Suffix**: Append `Async` to every asynchronous method name.

**→ Code: `references/monobehaviour-layout.cs`**

---

## 7. Memory Optimization

Minimize Garbage Collector (GC) pressure by eliminating per-frame heap allocations.

1. **Collection Pre-Allocation**: Initialize `List<T>` and `Dictionary<TKey, TValue>` with an explicit capacity in `Awake`.
2. **Collection Reuse**: Call `Clear()` on existing collections instead of allocating new collections during `Update`.
3. **`StringBuilder` Reuse**: Use a cached `StringBuilder` for dynamic text formatting.
4. **Zero-Allocation Text Updates**: Pass `StringBuilder` directly to `TMP_Text.SetText(_stringBuilder)` instead of calling `.ToString()` or `+` concatenation in `Update`.

**→ Code: `references/memory-and-pooling.cs`**

---

## 8. Native Object Pooling (`UnityEngine.Pool`)

Use Unity's built-in `UnityEngine.Pool` API for frequently spawned objects.

1. **Standard Pool Interface**: Use `IObjectPool<T>` and `ObjectPool<T>` rather than custom queue/list pools.
2. **Lifecycle Callbacks**: Configure `createFunc`, `actionOnGet`, `actionOnRelease`, and `actionOnDestroy`.
3. **Self-Return**: Pooled instances must call `_pool.Release(this)` instead of `Destroy(gameObject)`.
4. **Capacity Bounds**: Specify appropriate `defaultCapacity` and `maxSize` values.

**→ Code: `references/memory-and-pooling.cs`**

---

## 9. Asynchronous Asset Management (`Addressables`)

Load runtime assets asynchronously via Unity Addressables.

1. **No `Resources.Load`**: Never use the `Resources/` folder for runtime asset loading.
2. **Async Loading**: Await `Addressables.LoadAssetAsync<T>` using `Awaitable`.
3. **Handle Validation**: Verify `_handle.Status == AsyncOperationStatus.Succeeded` before consuming the loaded asset.
4. **Deterministic Release**: Store the `AsyncOperationHandle<T>` and call `Addressables.Release(_handle)` in `OnDestroy`.

**→ Code: `references/addressables-loading.cs`**
