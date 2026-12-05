---
name: memory-and-assets
description: Optimize Unity 6+ runtime memory, eliminate Garbage Collector (GC) spikes, implement native UnityEngine.Pool object pooling, and load/release assets asynchronously with Unity Addressables. Make sure to use this skill whenever spawning frequent objects (projectiles, VFX, enemies), updating dynamic UI text in Update, optimizing frame allocations, or loading runtime assets — even if the user only mentions lag, GC spikes, pooling, or Resources.Load.
---

# Unity Memory Optimization, Pooling, and Addressables

Eliminate per-frame heap allocations, recycle frequently spawned objects with Unity's native pool API, and manage runtime asset lifetimes deterministically with Addressables.

## References

Read these reference implementations as needed:
- [references/memory-and-pooling.cs](references/memory-and-pooling.cs) — Zero-allocation `StringBuilder` TMP updates and native `UnityEngine.Pool.ObjectPool<T>` spawner
- [references/addressables-loading.cs](references/addressables-loading.cs) — Async `Addressables.LoadAssetAsync<T>` with `Awaitable` and deterministic `OnDestroy` release

---

## 1. Zero-Allocation Runtime Loops

Per-frame heap allocations trigger Garbage Collector (GC) spikes that cause visible frame drops.

1. **Pre-Allocate Collections**: Initialize `List<T>` and `Dictionary<TKey, TValue>` with an explicit capacity in `Awake` when the upper bound is known.
2. **Reuse Instead of Reallocate**: Call `Clear()` on cached collections rather than allocating new instances inside `Update` or `FixedUpdate`.
3. **Cache `StringBuilder`**: Keep a reusable `StringBuilder` field for dynamic HUD/debug strings.
4. **Zero-GC Text Updates**: Pass the cached `StringBuilder` directly to `TMP_Text.SetText(_stringBuilder)` instead of calling `.ToString()` or concatenating strings with `+` each frame.

**→ Code: `references/memory-and-pooling.cs`**

---

## 2. Native Object Pooling (`UnityEngine.Pool`)

Frequent `Instantiate` and `Destroy` calls fragment memory and spike CPU time. Use Unity's built-in pooling API instead of writing custom queue/list pools (YAGNI / DRY).

1. **Standard Interfaces**: Type pool references as `IObjectPool<T>` backed by `ObjectPool<T>`.
2. **Explicit Lifecycle Callbacks**: Wire `createFunc`, `actionOnGet`, `actionOnRelease`, and `actionOnDestroy`.
3. **Self-Return Pattern**: Give pooled instances a reference to their `IObjectPool<T>` and call `_pool.Release(this)` instead of `Destroy(gameObject)`.
4. **Bounded Capacity**: Define explicit `defaultCapacity` and `maxSize` constants to prevent unbounded memory growth.

**→ Code: `references/memory-and-pooling.cs`**

---

## 3. Asynchronous Asset Management (`Addressables`)

`Resources/` bloats startup memory and build load times because Unity indexes every asset inside it at launch.

1. **No `Resources.Load`**: Never place runtime-loaded assets in `Resources/` or call `Resources.Load`.
2. **Async Loading with `Awaitable`**: Await `Addressables.LoadAssetAsync<T>` inside an `async Awaitable` method.
3. **Validate Handle Status**: Check `_assetHandle.Status == AsyncOperationStatus.Succeeded` before returning or consuming `_assetHandle.Result`.
4. **Deterministic Release**: Retain the `AsyncOperationHandle<T>` and release it in `OnDestroy` (`if (_assetHandle.IsValid()) Addressables.Release(_assetHandle);`) to prevent memory leaks.

**→ Code: `references/addressables-loading.cs`**
