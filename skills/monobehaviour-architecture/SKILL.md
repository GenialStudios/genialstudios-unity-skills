---
name: monobehaviour-architecture
description: Design and review Unity 6+ MonoBehaviour components with clean vertical layout, strict Inspector serialization, ScriptableObject data separation, cached component lookups, decoupled physics callbacks, scene root dividers, and Awaitable async workflows (no Coroutines). Make sure to use this skill whenever creating, structuring, or reviewing a MonoBehaviour, ScriptableObject, async Unity method, or scene hierarchy — even if the user only asks to write a gameplay script.
---

# MonoBehaviour Architecture Standards

Keep Unity 6+ `MonoBehaviour` scripts predictable, decoupled, and free of legacy Coroutine or Inspector-attribute clutter.

## References

Read this reference implementation when writing or reviewing components:
- [references/monobehaviour-layout.cs](references/monobehaviour-layout.cs) — Canonical vertical member ordering, `[RequireComponent]`, `[SerializeField]` encapsulation, and `Awaitable` with `destroyCancellationToken`

---

## 1. Serialization and Data Separation

Keep configuration data decoupled from runtime instances so designers can tune values without editing prefabs or scripts.

- **Data-Driven (`ScriptableObject`)**: Store shared configuration data (stats, speeds, IDs, tuning tables) in `ScriptableObject` assets rather than duplicating values across `MonoBehaviour` instances.
- **Encapsulation**: Apply `[SerializeField]` to private fields (`_camelCase`). Expose state via explicit `Get...()` / `Set...()` methods instead of public fields.
- **No Layout Attributes**: Omit `[Header]`, `[Space]`, and `[Tooltip]` in `.cs` files to keep source files focused on behavior rather than Inspector chrome.
- **Fail-Fast Inspector Contract**: Treat `[SerializeField]` references as required wiring — avoid defensive `null` checks that hide broken scene/prefab bindings.
- **Serialization Stability**: Warn the user before renaming any `[SerializeField]` field so existing scene and prefab data is not silently reset.

---

## 2. Component Caching and Thin Physics Callbacks

Lookup calls (`GetComponent`, `Find`, `CompareTag`) allocate or traverse hierarchies unnecessarily when repeated every frame.

- **Trust `[RequireComponent]`**: Do not null-check components guaranteed by `[RequireComponent(typeof(T))]`.
- **Cache Once**: Cache self-components in `Awake` and external references in `Start`. Never call `GetComponent`, `Find`, or `CompareTag` inside `Update`, `FixedUpdate`, or `LateUpdate`.
- **Thin Physics Callbacks**: Keep business logic out of `OnTriggerEnter` and `OnCollisionEnter`; use them solely to dispatch `System.Action` events or state transitions.

---

## 3. Lifecycle and Vertical Member Order

Consistent ordering makes every script immediately scannable across the codebase.

- **Event Wiring**: Subscribe to C# events in `OnEnable` and unsubscribe in `OnDisable` so disabled objects never leak callbacks.
- **Update Separation**:
  - `Update`: Frame-dependent logic (input reads, visual interpolation).
  - `FixedUpdate`: Physics simulation (`Rigidbody` forces and velocity).
  - `LateUpdate`: Camera tracking and post-movement adjustments.
- **Same-Type Grouping**: Group related serialized fields of the same type on one line (`[SerializeField] float _minSpeed, _maxSpeed;`).
- **Vertical Order**:
  1. Serialized fields (`[SerializeField]`)
  2. Private fields
  3. Explicit getters and setters (`Get...`, `Set...`)
  4. Unity lifecycle methods (`Awake` → `OnEnable` → `Start` → `Update` → `FixedUpdate` → `LateUpdate` → `OnDisable` → `OnDestroy`)
  5. Custom public and private methods

**→ Code: `references/monobehaviour-layout.cs`**

---

## 4. Scene Hierarchy Dividers

Group root GameObjects in every scene under three empty divider objects so scenes stay navigable as they grow:
- `--- SYSTEMS ---`
- `--- LEVEL ---`
- `--- DYNAMIC ---`

---

## 5. Asynchronous Workflows (`Awaitable`)

Unity 6 `Awaitable` provides zero-overhead, main-thread async/await with proper exception propagation and cancellation, replacing legacy Coroutines.

- **No Coroutines**: Never use `StartCoroutine` or `IEnumerator` for gameplay timing or async flows.
- **Cancellation Safety**: Always pass `destroyCancellationToken` to `Awaitable` calls so pending tasks terminate cleanly when the `GameObject` is destroyed.
- **`Async` Suffix**: Append `Async` to every asynchronous method name.

**→ Code: `references/monobehaviour-layout.cs`**
