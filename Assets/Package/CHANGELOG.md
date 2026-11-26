# Changelog

## [1.0.0] - 2026-11-26

### Added

- Extracted the state machine from `Assets/OneLastClick.StateMachine` into a standalone package.
- `StateMachineBlueprint`, `StateMachineBuilder`, `StateMachineFactory`, and `StateMachineInstance` for building and running typed finite state machines.
- `BaseStateMachineInstanceMonoBehaviour` and `StateMachineInstanceMonoBehaviour` for MonoBehaviour-driven state machines.
- `OneLastClick.StateMachine.Exporting` assembly with DOT and Mermaid graph exporters.
- Metadata builders for documenting states and transitions.
