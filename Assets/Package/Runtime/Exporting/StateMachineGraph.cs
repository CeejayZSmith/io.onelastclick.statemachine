using System;
using System.Collections.Generic;

namespace OneLastClick.StateMachine.Exporting
{
    public sealed class StateMachineGraph
    {
        public Type StartStateType { get; }
        public IReadOnlyList<StateMachineGraphNode> Nodes { get; }
        public IReadOnlyList<StateMachineGraphEdge> Edges { get; }

        public StateMachineGraph(Type startStateType, IReadOnlyList<StateMachineGraphNode> nodes, IReadOnlyList<StateMachineGraphEdge> edges)
        {
            StartStateType = startStateType;
            Nodes = nodes ?? throw new ArgumentNullException(nameof(nodes));
            Edges = edges ?? throw new ArgumentNullException(nameof(edges));
        }
    }
}
