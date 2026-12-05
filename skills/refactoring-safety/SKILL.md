---
name: refactoring-safety
description: Guardrails for safe Unity refactoring: Sacred Names policy (no unsolicited renames), [SerializeField] serialization protection with [FormerlySerializedAs], namespace/folder move approval, and pre-flight impact summaries. Make sure to use this skill before renaming types, methods, serialized fields, or files, moving classes across namespaces, or running multi-file refactors in Unity.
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
