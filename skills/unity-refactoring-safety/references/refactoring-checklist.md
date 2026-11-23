# Refactoring Pre-Flight Checklist and Serialization Safety

## Pre-Flight Checklist

Before executing a refactor across existing Unity scripts or assets:

- [ ] **Identifier Check**: Does the change rename any existing class, method, field, or file? If yes, has the user explicitly approved the rename?
- [ ] **Serialization Check**: Is any target field marked with `[SerializeField]`? If yes, will scenes/prefabs lose data without `[FormerlySerializedAs]`?
- [ ] **`.meta` File Preservation**: If moving or renaming a file or folder inside `Assets/`, are the matching `.meta` files moved/renamed alongside the asset so GUIDs remain intact?
- [ ] **Assembly Boundary Check**: Does moving a script change its namespace or `.asmdef` membership?

---

## Preserving Serialized Data During Approved Field Renames

When the user explicitly approves renaming a `[SerializeField]` field and wants to preserve existing Inspector values in scenes and prefabs, apply `[FormerlySerializedAs]`:

```csharp
using UnityEngine;
using UnityEngine.Serialization;

namespace GenialStudios.Gameplay.Movement
{
    public class CharacterMotor : MonoBehaviour
    {
        [FormerlySerializedAs("speed")]
        [SerializeField] float _moveSpeed = 6f;

        public float GetMoveSpeed() => _moveSpeed;
    }
}
```

