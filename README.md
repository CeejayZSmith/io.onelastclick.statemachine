# State Machine - [Full Documentation Here](https://docs.onelastclick.io/packages/state-machine/start-here/getting-started/)

A small, lightweight **finite state machine** framework for Unity.  
Define states and transitions once as a reusable blueprint, then run cheap per-instance logic with support for data, shared context, and configuration.

## Overview

`OneLastClick.StateMachine` lets you describe a state machine as an immutable blueprint and drive it either from a `MonoBehaviour` (`BaseStateMachineInstanceMonoBehaviour`) or manually with `StateMachineFactory`. States receive a mutable `struct` of data by `ref`, reducing allocations.

The three type parameters map to three distinct roles:

- **`TData`** — per-instance mutable data that changes over time (passed by `ref`).
- **`TContext`** — per-instance references that do not change (e.g. a `Rigidbody` or other component).
- **`TConfig`** — configuration intended to be shared between many instances.

## Features

- 🧱 **Blueprint based** state machines that can be built once and shared across many instances.
- 📦 **Typed data, context, and config** (`TData`, `TContext`, `TConfig`) with sensible defaults (`NoData`, `NoContext`, `NoConfig`).
- 🔁 **Instant transitions** with a configurable per-tick iteration cap to guard against infinite loops.
- 🎮 **MonoBehaviour integration** via `BaseStateMachineInstanceMonoBehaviour<TData, TContext, TConfig>`.
- 📤 **Graph exporting** to **DOT** and **Mermaid** for visualising your state machine.

## Available shapes

Ergonomic variants are provided for the common combinations. Each has a matching runtime, blueprint, and builder:

| Shape | Runtime | Blueprint | Builder |
|---|---|---|---|
| No inputs | `StateMachine` | `StateMachineBlueprint` | `StateMachineBuilder` |
| Data | `StateMachine<TData>` | `StateMachineBlueprint<TData>` | `StateMachineBuilder<TData>` |
| Data + Config | `StateMachineWithConfig<TData, TConfig>` | `StateMachineBlueprintWithConfig<TData, TConfig>` | `StateMachineWithConfigBuilder<TData, TConfig>` |
| Full | `StateMachine<TData, TContext, TConfig>` | `StateMachineBlueprint<TData, TContext, TConfig>` | `StateMachineBuilder<TData, TContext, TConfig>` |

For any other combination (for example data + context, or context only), use the full three-parameter types and pass an empty struct (such as `NoContext` or `NoConfig`) for the parts you do not need.

### Example (no inputs)

Define a state:

```csharp
using OneLastClick.StateMachine;

public class IdleState : State
{
    protected override void OnEnterInternal()
    {
    }

    protected override void OnLogicInternal()
    {
    }
}
```

Build a blueprint:

```csharp
StateMachineBuilder builder = new StateMachineBuilder();
builder.AddState<IdleState>();
builder.AddState<RunState>();
builder.SetStartState<IdleState>();
builder.AddTransition<IdleState, RunState>(() => Input.GetKey(KeyCode.W));

StateMachineBlueprint blueprint = builder.Build();
```

`AddState` and `AddTransition` return metadata builders (`StateMetadataBuilder` and `TransitionMetadataBuilder`) rather than the `StateMachineBuilder`, so they are called as separate statements. You can chain `.WithName(...)` / `.WithDescription(...)` on the returned value to annotate states and transitions for graph exporting:

```csharp
builder.AddState<IdleState>()
    .WithName("Idle")
    .WithDescription("Waiting for input");

builder.AddTransition<IdleState, RunState>(() => Input.GetKey(KeyCode.W))
    .WithName("Start running");
```

Run it:

```csharp
StateMachine instance = StateMachineFactory.Create(blueprint);

instance.OnLogic();
```

### Example (data + config)

```csharp
public struct PlayerData
{
    public int Health;
}

public class AliveState : StateWithConfig<PlayerData, PlayerConfig>
{
    protected override void OnLogicInternal(ref PlayerData data, in PlayerConfig config)
    {
        data.Health -= config.DamagePerTick;
    }
}

StateMachineWithConfigBuilder<PlayerData, PlayerConfig> builder =
    new StateMachineWithConfigBuilder<PlayerData, PlayerConfig>();
builder.AddState<AliveState>();
builder.SetStartState<AliveState>();

StateMachineBlueprintWithConfig<PlayerData, PlayerConfig> blueprint = builder.Build();

StateMachineWithConfig<PlayerData, PlayerConfig> instance =
    StateMachineFactory.Create(blueprint, new PlayerData { Health = 100 }, sharedConfig);

instance.OnLogic();
```

Or extend `StateMachineInstanceMonoBehaviour` / `BaseStateMachineInstanceMonoBehaviour<TData, TContext, TConfig>` for automatic updates when attached to a `GameObject`.

### Exporting graphs

```csharp
using OneLastClick.StateMachine.Exporting;

StateMachineGraph graph = StateMachineGraphBuilder.Build(blueprint);
string dot = DotStateMachineGraphExporter.Export(graph);
string mermaid = MermaidStateMachineGraphExporter.Export(graph);
```

---
