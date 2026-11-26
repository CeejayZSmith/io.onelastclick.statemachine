using System;

namespace OneLastClick.StateMachine.Exporting
{
    public sealed class StateMachineGraphNode
    {
        public Type StateType { get; }
        public string Name { get; }
        public string Description { get; }

        public StateMachineGraphNode(Type stateType, string name, string description)
        {
            StateType = stateType;
            Name = name;
            Description = description;
        }

        public string DisplayName => string.IsNullOrEmpty(Name) ? StateType?.Name : Name;
    }
}