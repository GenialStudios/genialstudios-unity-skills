---
name: netcode-ngo
description: Code-level standards for Unity Netcode for GameObjects (NGO): NetworkBehaviour spawn/despawn lifecycle, explicit NetworkVariable permissions, reactive OnValueChanged syncing, server authority guards, and RPC parameter validation. Complements the official Unity plugin's build-multiplayer-game skill without duplicating matchmaking, Relay, or transport setup. Make sure to use this skill whenever writing or reviewing NetworkBehaviour scripts, NetworkVariables, or RPCs.
---

# Unity Netcode for GameObjects (NGO) Standards

Code-level gameplay networking rules for `Unity.Netcode` (`NetworkBehaviour`, `NetworkVariable<T>`, and RPC authority). For network topology, sessions, matchmaking, Relay, or connection troubleshooting, defer to the official Unity plugin's `build-multiplayer-game` skill so responsibilities never overlap.

## References

Read this reference implementation as needed:
- [references/network-health-controller.cs](references/network-health-controller.cs) — Complete `NetworkBehaviour` implementation showing `OnNetworkSpawn`, `OnNetworkDespawn`, `IsOwner`, `IsServer`, `NetworkVariable<int>` permissions, reactive `OnValueChanged` syncing, and server-validated RPCs

---

## 1. `NetworkBehaviour` Lifecycle

Initialize and clean up network state inside NGO's network lifecycle callbacks.

1. **Network Spawn and Despawn**: Use `OnNetworkSpawn` for network-dependent initialization and `OnNetworkDespawn` for cleanup instead of `Awake` or `OnDestroy`.
2. **Ownership Separation**: Check `IsOwner` to isolate local player responsibilities (input reading, local camera binding) from remote proxy representations.
3. **Callback Unsubscription**: Always unsubscribe from `NetworkVariable.OnValueChanged` and custom network callbacks inside `OnNetworkDespawn`.

**→ Code: `references/network-health-controller.cs`**

---

## 2. `NetworkVariable` Permissions

Declare explicit read and write permissions on every `NetworkVariable<T>`.

1. **Explicit Permission Arguments**: Always pass both `NetworkVariableReadPermission` and `NetworkVariableWritePermission` to the `NetworkVariable<T>` constructor.
2. **Server-Authoritative Writes**: Default to `NetworkVariableWritePermission.Server` for gameplay state (health, score, inventory, phase).

---

## 3. `NetworkVariable` Reactivity

Drive visual and UI updates reactively through `OnValueChanged` rather than polling in `Update`.

1. **Subscribe on Spawn**: Subscribe to `_networkVariable.OnValueChanged` inside `OnNetworkSpawn`.
2. **Initial State Sync**: Immediately invoke the handler method inside `OnNetworkSpawn` (`HandleValueChanged(0, _networkVariable.Value)`) so freshly spawned and late-joining clients synchronize their initial state.

**→ Code: `references/network-health-controller.cs`**

---

## 4. Server Authority

Enforce server authority across all state-mutating network operations.

1. **Protected State Mutations**: Guard direct server mutations with `if (!IsServer) return;`.
2. **Authoritative Ownership**: Never allow clients to directly overwrite authoritative state (health, currency, inventory, phase).

---

## 5. RPC Validation

Validate and restrict Remote Procedure Calls by direction.

1. **Server RPC Validation**: Validate all parameters received from clients inside `[Rpc(SendTo.Server)]` / `[ServerRpc]` methods (range checks, cooldown verification, ownership checks) before mutating state.
2. **Presentation-Only Client RPCs**: Restrict `[Rpc(SendTo.ClientsAndHost)]` / `[ClientRpc]` methods to non-authoritative visual effects, audio cues, and UI notifications.

**→ Code: `references/network-health-controller.cs`**
