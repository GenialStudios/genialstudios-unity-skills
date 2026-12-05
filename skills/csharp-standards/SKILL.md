---
name: csharp-standards
description: Opinionated C# coding standards for Unity projects: explicit typing (no var), zero inline comments with external XML <include> docs, naming conventions, explicit Get/Set methods, System.Action events (no UnityEvent), concise flat control flow, KISS/DRY, and progressive overload chaining. Make sure to use this skill whenever writing, reviewing, or refactoring any Unity C# script.
---

# Unity C# Coding Standards

Enforce clean, self-documenting, and maintainable C# code across Unity projects.

## References

Read these reference implementations as needed:
- [references/code-purity-and-naming.cs](references/code-purity-and-naming.cs) — External XML `<include>` documentation, naming conventions, explicit types, C# `Action` events, and explicit `Get`/`Set` methods
- [references/concise-logic-and-dry.cs](references/concise-logic-and-dry.cs) — Early returns, ternaries, expression-bodied members, idempotent collection updates, and DRY delegation
- [references/overload-chaining.cs](references/overload-chaining.cs) — Progressive method and constructor overload chaining

---

## 1. Code Purity

Maintain a high signal-to-noise ratio by keeping `.cs` files strictly focused on executable logic.

- **Self-Documenting Code**: Intent must be clear through naming and structure.
- **Zero Comments**: Do not write inline or block comments (`//` or `/* */`) in `.cs` files. Remove existing comments when modifying code blocks.
- **Exceptions**: Only allowed for extremely complex algorithms or obscure engine workarounds that cannot be expressed through structure.

---

## 2. External XML Documentation

Separate technical contracts and architecture notes from source code files.

- **External Storage**: Detailed technical documentation (contracts, architecture notes, usage caveats) must live in external `.xml` files.
- **Reference via Include**: Use the `<include>` tag to link external XML documentation to code members.
- **Contract vs. Intent**: Never use documentation to explain *how the code works internally*; document only the *technical contract* via external XML.

```csharp
/// <include file='Docs/Abilities.xml' path='docs/members[@name="Dash"]/summary/*' />
public void Dash()
{
    if (!_canDash) return;
    StartDashAsync(destroyCancellationToken);
}
```

**→ Code: `references/code-purity-and-naming.cs`**

---

## 3. Explicit Typing

Always use explicit type declarations instead of the `var` keyword to ensure code is readable without IDE type inference.

- **No `var`**: Never use the `var` keyword for local variables, `foreach` iteration variables, `out` variables, or anywhere else.
- **Explicit Declaration**: Always declare the exact type of every variable explicitly.
- **No Exceptions**: Even for long generic type names, write the explicit type.

```csharp
PlayerController playerController = GetPlayerController();
List<InventoryItem> inventoryItems = new List<InventoryItem>();
foreach (InventoryItem inventoryItem in inventoryItems) { }
```

---

## 4. Naming Standards

Standardize the naming of all types and members to reflect clear architectural intent.

### Types (Classes, Structs, Interfaces, Enums)
- **PascalCase**: All types must use `PascalCase`.
- **Interfaces**: Always prefix with a capital `I` (e.g., `IInteractable`).
- **Naming Intent**: Use nouns or noun phrases that describe responsibility. Avoid verbs for class names.
- **Single Type Per File**: Each file must contain only one top-level type, matching the filename exactly.

### Methods
- **PascalCase**: All methods must use `PascalCase`.
- **Verb-Based**: Start method names with a verb (`CalculateSpeed`, `Initialize`).
- **Async Suffix**: Append `Async` to methods returning `Task`, `ValueTask`, or `Awaitable`.

### Events
- **PascalCase with `On` Prefix**: Always prefix event names with `On` (`OnPlayerDeath`).
- **Observer Pattern**: Use `System.Action` or `System.Action<T>` for inter-system communication so systems do not hold direct references to unrelated systems.

### Fields
- **Instance Fields**: Use `_camelCase` without an explicit `private` modifier (`float _moveSpeed;`).
- **Static Fields**: Use `s_camelCase`.
- **Constants**: Use `PascalCase` for `const` and `static readonly` fields.
- **No Hungarian Prefixes**: Never use `m_` or type-based prefixes.

### Variables
- **Local Variables**: Use `camelCase` for local variables and method parameters.
- **Boolean Flags**: Prefix boolean identifiers with `is`, `has`, or `can`.
- **Type-Matched Names**: Name variables identically or closely to their type to prevent ambiguity (`CharacterMovementStates _characterMovementStates;` instead of `CharacterMovementStates _player;`).

**→ Code: `references/code-purity-and-naming.cs`**

---

## 5. Explicit Accessor Methods

Expose internal state through explicit methods rather than public fields or C# properties.

- **No Public Data Fields**: Use `[SerializeField]` on private fields for Inspector exposure.
- **Method-Based Access**: Use explicit `Get...()` and `Set...()` methods instead of C# properties (`{ get; set; }`).
- **Side Effects in Setters**: All logic triggered by a state change (events, UI updates) must execute inside the `Set...()` method.
- **ReadOnly Exemption**: Public `const` or `static readonly` fields do not require getters.

**→ Code: `references/code-purity-and-naming.cs`**

---

## 6. Namespace Standards

Group all classes under a namespace that reflects both the studio root and the module folder hierarchy.

- **Studio Root**: Use `GenialStudios` (or `GenialStudios.<ProjectName>`) as the default root namespace — external adopters may substitute their own studio or project root namespace consistently across the codebase.
- **Domain Grouping**: Group related functionality by domain (`GenialStudios.Gameplay`, `GenialStudios.UI`).
- **Folder Alignment**: Namespaces must mirror the folder path under `Assets/!_Project/Scripts/`.

```csharp
namespace GenialStudios.Gameplay.Elevators { }
namespace GenialStudios.UI.Views { }
```

---

## 7. Concise Logic Patterns

Minimize vertical noise and nesting by favoring flat control flow and direct expressions.

### Boolean Assignments
- **Direct Assignment**: Assign boolean expressions directly (`_navMeshAgent.enabled = isMoving;`).

### Ternary Expressions
- **Concise Ternaries**: Use `?:` for conditional value selection (`float speed = isOnLadder ? _ladderSpeed : _normalSpeed;`).
- **Null Coalescing**: Combine `??` and `?.` for compact null handling.

### Inlining
- **No Single-Use Locals**: If a temporary value is read only once, inline it directly into the consuming call.
- **Inline Guard Conditions**: Call validation methods directly inside `if` conditions (`if (IsValid(data)) Process(data);`).
- **Idempotent Collection Updates**: When syncing a collection item to a condition, call `Remove(item)` before checking the condition to `Add(item)`.

### Flow Control
- **Early Return**: Exit methods immediately when guard conditions fail. Keep the main execution path at indentation level zero.
- **No `else` After `return`**: Never write an `else` block after `return`, `break`, or `continue`.

### Expression-Bodied Members
- **Mandatory Arrow Syntax**: Use `=>` for any method, constructor, or accessor consisting of a single statement or expression.

**→ Code: `references/concise-logic-and-dry.cs`**

---

## 8. No Magic Numbers

Eliminate hardcoded numeric or string literals inside executable logic.

- **Inspector Configuration**: Extract gameplay tuning values (speeds, distances, durations, limits) to `[SerializeField]` fields.
- **Named Constants**: Define non-configurable fixed values (math ratios, buffer sizes, layer/tag/scene names) as `const` or `static readonly` fields.

```csharp
[SerializeField] float _detectionDistance = 5f;
[SerializeField] float _checkInterval = 0.5f;

if (Vector3.Distance(playerPosition, transform.position) < _detectionDistance)
{
    await Awaitable.WaitForSecondsAsync(_checkInterval, destroyCancellationToken);
}
```

---

## 9. No UnityEvents

Never use `UnityEvent` or `UnityEvent<T>`.

- **Standard C# Actions Only**: Use `System.Action` or `System.Action<T>` for all event broadcasting.
- **Code-Driven Wiring**: Subscribe in `OnEnable` and unsubscribe in `OnDisable` instead of wiring callbacks in the Unity Inspector.

```csharp
public event Action OnPlayerEntered;

void OnEnable() => _triggerZone.OnPlayerEntered += HandlePlayerEntered;
void OnDisable() => _triggerZone.OnPlayerEntered -= HandlePlayerEntered;
```

---

## 10. Don't Repeat Yourself (DRY)

Every piece of domain logic must have a single authoritative implementation.

1. **Single Source of Truth**: Extract repeated logic into a shared method, utility class, or system.
2. **Centralized Ownership**: Assign one owner class per behavior; other classes call the owner rather than duplicating its steps.
3. **Scene Hubs**: When dynamic prefabs and scene objects share a workflow, place the coordinating method on the scene-level controller.

**→ Code: `references/concise-logic-and-dry.cs`**

---

## 11. Progressive Overload Chaining

Chain method and constructor overloads step-by-step through each abstraction layer.

1. **Single Canonical Implementation**: Only the overload accepting the richest parameter/data type contains the implementation body.
2. **Step-by-Step Delegation**: Each convenience overload delegates to the immediate next abstraction level (`primitive -> value object -> composite data`) without skipping intermediate overloads.
3. **Constructor Chaining**: Convenience constructors must delegate via `: this(...)`.

**→ Code: `references/overload-chaining.cs`**
