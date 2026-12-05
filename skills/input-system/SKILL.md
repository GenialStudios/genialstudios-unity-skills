---
name: input-system
description: Standards for configuring and programming Unity's New Input System (com.unity.inputsystem), including Active Input Handling setup, state-driven .inputactions Action Maps, generated C# wrapper lifecycle, and runtime interactive rebinding with JSON persistence. Make sure to use this skill whenever implementing player controls, Action Maps, input readers, or control rebinding in Unity.
---

# Unity New Input System Standards

Complete guidelines for setting up and programming Unity's New Input System (`UnityEngine.InputSystem`) using generated C# classes and interactive runtime rebinding.

## References

Read these reference implementations as needed:
- [references/generated-input-controller.cs](references/generated-input-controller.cs) — Type-safe input reader using the generated C# wrapper class, lifecycle wiring, and explicit getters
- [references/interactive-rebinding.cs](references/interactive-rebinding.cs) — Runtime control rebinding workflow with `PerformInteractiveRebinding`, cleanup, and JSON persistence

---

## 1. Project Setup

Configure the project to use the New Input System exclusively.

1. **New Input System Only**: Legacy `UnityEngine.Input` calls (`Input.GetKey`, `Input.GetAxis`) are strictly forbidden.
2. **Package and Player Settings**:
   - Install `com.unity.inputsystem` via Package Manager.
   - Set **Active Input Handling** to **Input System Package (New)** in `Project Settings -> Player`.
3. **No Mixed Mode**: Avoid setting Active Input Handling to `Both` unless actively migrating legacy scripts.
4. **Scripting Define Verification**: Confirm `ENABLE_INPUT_SYSTEM` is active in the project's scripting define symbols.

---

## 2. Input Action Assets

Organize `.inputactions` assets into clear, state-driven Action Maps.

1. **Asset Location**: Place the primary `.inputactions` asset inside `Assets/!_Project/Input/`.
2. **Action Maps**: Separate actions by context:
   - `Gameplay`: Character movement, camera look, and combat/interaction actions.
   - `UI`: Navigation, submit, and cancel actions.
   - `Menu`: Pause, inventory, and system shortcuts.
3. **Naming Convention**: Use `PascalCase` for all Action Maps and Actions.

```text
PlayerInputActions
├── Gameplay
│   ├── Move (Value, Vector2)
│   ├── Jump (Button)
│   └── Fire (Button)
├── UI
│   ├── Navigate (Value, Vector2)
│   └── Submit (Button)
```

---

## 3. Generated C# Input Classes

Consume input through the generated C# wrapper class rather than string-based action lookups or `SendMessage`.

1. **Enable Code Generation**: Check **Generate C# Class** on the `.inputactions` asset importer.
2. **Single Instance**: Hold a single instance of the generated class (`PlayerInputActions _playerInputActions;`).
3. **Lifecycle Management**:
   - Instantiate the wrapper in `Awake`.
   - Enable Action Maps and subscribe to action callbacks (`performed`, `canceled`) in `OnEnable`.
   - Unsubscribe from all callbacks and disable Action Maps in `OnDisable`.
4. **Explicit Accessors**: Expose continuous input values (such as movement vectors) via explicit `Get...()` methods.

**→ Code: `references/generated-input-controller.cs`**

---

## 4. Runtime Control Rebinding

Use the interactive rebinding API with deterministic operation cleanup and JSON override persistence.

1. **Interactive Rebind API**: Use `InputActionRebindingExtensions.PerformInteractiveRebinding()`.
2. **Disable Before Rebinding**: Disable the target `InputAction` before starting the rebind operation, and re-enable it upon completion or cancellation.
3. **Operation Cleanup**: Always call `Dispose()` on the `RebindingOperation` inside both `OnComplete` and `OnCancel` callbacks.
4. **JSON Persistence**: Save custom bindings with `SaveBindingOverridesAsJson()` and restore them with `LoadBindingOverridesFromJson()`.

**→ Code: `references/interactive-rebinding.cs`**
