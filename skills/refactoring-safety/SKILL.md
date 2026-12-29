---
name: refactoring-safety
description: Guardrails and disciplined workflow for safe Unity refactoring: Sacred Names policy (no unsolicited renames), [SerializeField] serialization protection with [FormerlySerializedAs], characterization safety nets, code-smell refactoring techniques (rename, named constants, DRY extract, guard clauses, lookup tables, decompose conditional), and before/after cyclomatic complexity metrics with lizard. Make sure to use this skill before renaming types, methods, serialized fields, or files, moving classes across namespaces, or running refactors in Unity.
---

# Unity Refactoring and Agent Safety Policies

Strict guardrails to prevent broken Inspector references, unintended symbol renames, and unapproved architectural changes.

## References

Read this reference guide as needed:
- [references/refactoring-checklist.md](references/refactoring-checklist.md) — Pre-flight verification checklist and safe `[FormerlySerializedAs]` migration pattern for serialized fields

---

## 1. Sacred Names Policy

Treat existing identifiers in the project as sacred to preserve compilation and serialization stability.

1. **No Unsolicited Renames**: Never rename an existing class, struct, interface, field, property, method, or file without explicit permission from the user.
2. **No Automatic Style Renaming**: Do not rename existing identifiers merely to make them conform to naming conventions unless the user explicitly asks to rename them.
3. **Casing and Prefix Protection**: Never add or remove underscores (`_`), change casing (`PascalCase` / `camelCase`), or append suffixes to existing symbols without approval.
4. **Violation Reporting**: When you spot an identifier that violates naming standards, point it out to the user and wait for explicit confirmation before renaming it.

---

## 2. Serialized Field Stability

Protect scene and prefab data stored by Unity's serializer.

1. **Serialization Risk**: Renaming a `[SerializeField]` field resets its configured value across all scenes, prefabs, and `ScriptableObject` assets.
2. **Explicit Warning**: Always warn the user before renaming any serialized field and use `[FormerlySerializedAs("oldName")]` when preserving existing serialized data is required.

**→ Reference: `references/refactoring-checklist.md`**

---

## 3. Structural Refactoring

Ensure architectural alignment before executing multi-file changes.

1. **Multi-System Scope**: Propose changes that touch multiple scripts, `.asmdef` boundaries, or core data structures before applying edits.
2. **Namespace Moves**: Do not move classes across namespaces or folders without explicit confirmation.
3. **Third-Party Name Collisions**: Resolve type name collisions with external packages (such as `Unity.InputSystem`) using namespaces or `using` aliases rather than renaming project classes.

---

## 4. Confirmation Workflow

1. **Impact Summary**: Present a concise summary stating *what* will change and *why* before executing destructive or multi-file structural actions.
2. **Explicit Approval**: Wait for user confirmation before performing broad refactors, file moves, or deletions.

---

## 5. Code Smells and Core Refactoring Techniques

Always establish a passing test baseline (plus characterization tests from `testing-standards` for uncovered logic) before applying any structural refactor.

| Code Smell | Refactoring Technique | Unity / C# Application |
| :--- | :--- | :--- |
| Opaque or abbreviated names (`a`, `t`, `q`, `camTr`) | **Rename Intentionally** | Rename local variables, parameters, and private helpers freely so intent is self-evident; require user approval + `[FormerlySerializedAs]` before renaming public APIs or `[SerializeField]` fields |
| Unexplained numeric or string literals | **Replace Magic Value with Named Constant / `[SerializeField]`** | Promote gameplay tuning values to `[SerializeField]` and fixed math/protocol/UI limits to `const` or `static readonly` (`PascalCase`) |
| Duplicated logic across branches or classes | **Extract Method / Helper (DRY)** | Consolidate repeated blocks into one private helper or shared static/domain service |
| Deeply nested `if` / loops (nesting > 3) | **Guard Clauses (Early Return)** | Invert preconditions and return/continue early so the happy path stays flat with zero `else` after `return` |
| Long `if/else if` or `switch` mapping chains | **Replace Conditional Chain with Lookup Table** | Use `static readonly Dictionary<TKey, TValue>`, `HashSet<T>`, or `Dictionary<string, Func<...>>` factory maps |
| Long compound boolean expressions | **Decompose Conditional** | Extract a verb/predicate method (`HasPoseChanged`, `IsWithinBounds`) whose name states the business rule |
| Long functions (> 40–60 NLOC) or God MonoBehaviours | **Extract Method / Extract Cohesive Class** | Split orchestration from pure calculation/validation helpers so `MonoBehaviour` stays thin and Edit Mode testable |
| Long parameter lists (> 4–5 parameters) | **Introduce Parameter Object** | Group cohesive arguments into a `readonly struct` or typed config object |

---

## 6. Complexity Measurement (Before vs. After)

Measure complexity objectively before and after refactoring to verify real structural improvement.

- **Lightweight C# Tool (`lizard`)**: Use Python `lizard` (`python -m pip install lizard`) as the C# equivalent of `radon`. It parses `.cs` files directly without needing a Unity build and reports **Cyclomatic Complexity (CCN)**, **NLOC**, **parameter count**, and **token count** per function and file.
- **Optional Roslyn Analyzers**: For compile-time enforcement in `.csproj`/`.editorconfig`, pair with Microsoft Code Analysis rules `CA1502` (Cyclomatic Complexity), `CA1505` (Maintainability Index), and `CA1506` (Class Coupling).

### Recommended Thresholds

| Metric | Healthy Target | Watch | Refactor Priority |
| :--- | :---: | :---: | :---: |
| Cyclomatic Complexity (CCN) per method | `1–10` | `11–15` | `> 15` |
| Method length (NLOC) | `≤ 40` | `41–60` | `> 60` |
| Max nesting depth | `≤ 2` | `3` | `≥ 4` |
| Parameters per method | `≤ 4` | `5` | `≥ 6` |

### Measurement Loop
1. Run `lizard` baseline on `Assets/!_Project/` (excluding `Tests/`) to rank hotspots by CCN and NLOC.
2. Run existing Edit Mode / Play Mode tests and add characterization tests for target hotspots.
3. Refactor one hotspot at a time in small atomic commits, re-running tests after each file.
4. Re-run `lizard` and compare baseline vs. post-refactor CCN, NLOC, and nesting depth.

**→ Reference: `references/refactoring-checklist.md`**
