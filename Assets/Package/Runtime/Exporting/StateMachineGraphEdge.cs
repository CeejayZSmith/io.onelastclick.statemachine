using System;

namespace OneLastClick.StateMachine.Exporting
{
    public sealed class StateMachineGraphEdge
    {
        public Type InState { get; }
        public Type OutState { get; }
        public bool IsInstant { get; }
        public string Name { get; }
        public string Description { get; }

        public StateMachineGraphEdge(Type inState, Type outState, bool isInstant, string name, string description)
        {
            InState = inState;
            OutState = outState;
            IsInstant = isInstant;
            Name = name;
            Description = description;
        }
    }
}