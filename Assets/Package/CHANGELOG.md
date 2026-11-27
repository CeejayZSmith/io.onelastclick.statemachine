# Changelog

## [1.0.0]

### Added

- `StateMachineBlueprint`, `StateMachineBuilder`, `StateMachineFactory`, and `StateMachine` for building and running typed finite state machines.
- Ergonomic shape variants for the common combinations of `TData`, `TContext`, and `TConfig`:
  - `StateMachine` / `StateMachineBlueprint` / `StateMachineBuilder` (no inputs).
  - `StateMachine<TData>` / `StateMachineBlueprint<TData>` / `StateMachineBuilder<TData>` (data).
  - `StateMachineWithConfig<TData, TConfig>` / `StateMachineBlueprintWithConfig<TData, TConfig>` / `StateMachineWithConfigBuilder<TData, TConfig>` (data + config).
  - `StateMachine<TData, TContext, TConfig>` / `StateMachineBlueprint<TData, TContext, TConfig>` / `StateMachineBuilder<TData, TContext, TConfig>` (full).
- `BaseStateMachineInstanceMonoBehaviour` and `StateMachineInstanceMonoBehaviour` for MonoBehaviour-driven state machines.
- `OneLastClick.StateMachine.Exporting` assembly with DOT and Mermaid graph exporters.
- Metadata builders for documenting states and transitions.
