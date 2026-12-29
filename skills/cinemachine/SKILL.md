---
name: cinemachine
description: Standards for configuring and programming Unity 6 Cinemachine 3.x (com.unity.cinemachine / Unity.Cinemachine): CinemachineBrain on Camera.main, priority-driven CinemachineCamera state rigs, CinemachineFollow and CinemachineRotationComposer, automatic smooth exploration follow vs soft-locked frontal gameplay station framing, focus/victory cameras, .asmdef wiring, and GenialStudios C# purity (explicit types, no var, no inline comments, Get/Set accessors, System.Action). Make sure to use this skill whenever implementing, refactoring, or debugging 3D/2D game cameras, smooth camera transitions, automatic turning follow cameras, or Cinemachine rigs in Unity 6+.
---

# Unity 6 Cinemachine 3 Standards

Complete guidelines for building smooth, priority-driven camera systems with Unity 6 Cinemachine 3 (`com.unity.cinemachine`, namespace `Unity.Cinemachine`) following GenialStudios engineering standards. Never reinvent smooth camera blending by hand when Cinemachine 3 provides deterministic blending, damping, and composition.

## References

Read the reference implementation as needed:
- [references/cinemachine-rig-controller.cs](references/cinemachine-rig-controller.cs) — Priority-based Cinemachine 3 rig controller combining automatic smooth exploration follow, soft-locked frontal gameplay framing, media/POI focus, and celebration cameras

---

## 1. Package & Assembly Setup (Cinemachine 3 Only)

1. **Cinemachine 3 API Only**: Target `com.unity.cinemachine` `3.x` exclusively.
   - Use `using Unity.Cinemachine;` and `using Unity.Cinemachine.TargetTracking;` (for `BindingMode`).
   - **Never** use legacy Cinemachine 2 namespaces or components (`using Cinemachine;`, `CinemachineVirtualCamera`, `CinemachineTransposer`, `CinemachineComposer`).
2. **Assembly Definition Reference**: Add `"Unity.Cinemachine"` to the `references` array in every Runtime or Editor `.asmdef` that creates or controls Cinemachine cameras.
3. **Single Brain on Main Camera**:
   - Place one `CinemachineBrain` component on `Camera.main`.
   - Set `UpdateMethod = CinemachineBrain.UpdateMethods.LateUpdate` for `CharacterController`-driven avatars so camera evaluation runs cleanly after avatar motion.
   - Configure a smooth default blend such as `new CinemachineBlendDefinition(CinemachineBlendDefinition.Styles.EaseInOut, 0.75f)`.
   - If a project shares `Camera.main` with legacy camera scripts in older standalone scenes, toggle `CinemachineBrain.enabled` explicitly when entering/exiting Cinemachine-driven scenes so there is never contention over `Camera.main.transform`.

---

## 2. Priority-Driven Multi-Camera Architecture

Model distinct camera intents as separate `CinemachineCamera` GameObjects and let `CinemachineBrain` blend between them via `Priority.Value` rather than manually lerping `Camera.main.transform`.

| Camera Role | Suggested `Priority.Value` | Components | Purpose |
| :--- | :---: | :--- | :--- |
| Exploration Follow | `10` | `CinemachineCamera` + `CinemachineFollow` + `CinemachineRotationComposer` | Automatically follows and gently aligns behind the player as they traverse multi-axis (X/Y/Z) courses |
| Gameplay Station (Soft-Lock) | `20` | `CinemachineCamera` + `CinemachineFollow` + `CinemachineRotationComposer` | Smoothly blends into a clear frontal view of puzzles, questions, or interactive props while preserving subtle horizontal parallax |
| Inspection / Media Focus | `30` | `CinemachineCamera` | Smoothly frames a diegetic screen, NPC dialogue, or clue board without jarring cuts |
| Victory / Celebration | `35` | `CinemachineCamera` | Frames goal flagpoles, rewards, or level-clear animations |

1. **Zero Manual `Q`/`R` Camera Friction by Default**: For accessible 3D platformers and educational worlds, drive exploration camera yaw smoothly from avatar travel direction or course tangent instead of forcing manual camera rotation keys.
2. **Soft-Locked Frontal Framing at Interactive Stations**: When the player enters an activity arena that requires reading text, comparing options, or plugging cables, raise the Station `CinemachineCamera` priority above Exploration (`20 > 10`). Use a dedicated anchor Transform centered on the station with gentle clamped X parallax (e.g., `±1.1m` following the player's horizontal position) so the shot feels alive in 3D while never hiding prompts or answers.
3. **Clean Exit**: Reset conditional camera priorities back to `0` when the player leaves a station or closes focus so `CinemachineBrain` automatically blends back to Exploration (`10`).

---

## 3. Core Cinemachine 3 Component Patterns

1. **Targeting (`CameraTarget`)**:
   - Assign `TrackingTarget` and `LookAtTarget` via the `CameraTarget` struct on `CinemachineCamera.Target` (`CustomLookAtTarget = true` whenever `LookAtTarget != TrackingTarget`).
   - Always copy the struct, assign its fields, and write it back to `camera.Target` (since `CameraTarget` is a value type).
2. **Position Tracking (`CinemachineFollow`)**:
   - Use `TrackerSettings.BindingMode = BindingMode.LazyFollow` for accessible 1-stick (`WASD`/Arrows without a right camera stick) 3D platformer exploration so Cinemachine natively curves behind the player as they walk/turn and smoothly eases backward on `S`, paired with generous `PositionDamping` (e.g., `new Vector3(1.05f, 0.90f, 1.05f)`).
   - Use `TrackerSettings.BindingMode = BindingMode.WorldSpace` for fixed/soft-locked frontal station framing (`CM_StationFrontal`) so prompts and answers remain rock-steady while the player moves laterally.
3. **Aim Composition (`CinemachineRotationComposer`)**:
   - Use `TargetOffset` (e.g., `new Vector3(0f, 1.35f, 0f)`) so the camera aims slightly above the avatar's feet rather than the ground plane.
   - Use light `Damping` (e.g., `new Vector2(0.35f, 0.35f)`) so rapid jumps do not cause vertical camera nausea.
4. **Lens Settings**:
   - Copy `LensSettings lens = cam.Lens;`, set `lens.FieldOfView`, and write `cam.Lens = lens;` back.

---

## 4. GenialStudios C# & Performance Checklist

- Explicit types everywhere (never `var`), zero inline comments (`//` or `/* */`).
- Cache all `CinemachineCamera`, `CinemachineFollow`, `CinemachineRotationComposer`, and anchor `Transform` references at initialization — zero `GetComponent` or allocations in `Update` / `LateUpdate`.
- Expose camera state queries and commands through explicit `Get...()` / `Set...()` methods and `System.Action` events (never `UnityEvent`).
- Never use `StartCoroutine` for timed camera holds; use Unity 6 `Awaitable.WaitForSecondsAsync(..., destroyCancellationToken)`.

**→ Code: `references/cinemachine-rig-controller.cs`**
