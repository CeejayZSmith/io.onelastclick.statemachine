# State Machine - [Full Documentation Here](https://docs.onelastclick.io/packages/state-machine/start-here/getting-started/)

A small, lightweight **finite state machine** framework for Unity.  
Define states and transitions once as a reusable blueprint, then run cheap per-instance logic with support for data, shared context, and configuration.

## Overview

`OneLastClick.StateMachine` lets you describe a state machine as an immutable `StateMachineBlueprint` and drive it either from a `MonoBehaviour` (`BaseStateMachineInstanceMonoBehaviour`) or manually with `StateMachineFactory` and `StateMachineInstance`. States receive a mutable `struct` of data by `ref`, reducing allocations.

## Features

- 🧱 **Blueprint based** state machines that can be built once and shared across many instances.
- 📦 **Typed data, context, and config** (`TData`, `TContext`, `TConfig`) with sensible defaults (`NoData`, `NoContext`, `NoConfig`).
- 🔁 **Instant transitions** with a configurable per-tick iteration cap to guard against infinite loops.
- 🎮 **MonoBehaviour integration** via `BaseStateMachineInstanceMonoBehaviour<TData, TContext, TConfig>`.
- 📤 **Graph exporting** to **DOT** and **Mermaid** for visualising your state machine.

### Example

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
StateMachineBlueprint blueprint = new StateMachineBuilder()
    .AddState<IdleState>()
    .AddState<RunState>()
    .SetStartState<IdleState>()
    .AddTransition<IdleState, RunState>(() => Input.GetKey(KeyCode.W))
    .Build();
```

Run it:

```csharp
StateMachineInstance<NoData, NoContext, NoConfig> instance =
    StateMachineFactory.CreateInstance(blueprint, default, default, default);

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
