using System;
using System.Collections.Generic;
using OneLastClick.StateMachine.Metadata;

namespace OneLastClick.StateMachine.Exporting
{
    public static class StateMachineGraphBuilder
    {
        public static StateMachineGraph Build<TData, TContext, TConfig>(StateMachineBlueprint<TData, TContext, TConfig> definition)
            where TData : struct
        {
            if (definition == null)
            {
                throw new ArgumentNullException(nameof(definition));
            }

            var nodes = new List<StateMachineGraphNode>(definition.States.Count);
            foreach (KeyValuePair<Type, BaseState<TData, TContext, TConfig>> pair in definition.States)
            {
                definition.Metadata.TryGetState(pair.Key, out StateMetadata metadata);
                nodes.Add(new StateMachineGraphNode(pair.Key, metadata.Name, metadata.Description));
            }

            var edges = new List<StateMachineGraphEdge>();
            foreach (BaseStateTransition<TData, TContext, TConfig> transition in definition.Transitions)
            {
                definition.Metadata.TryGetTransition(transition, out TransitionMetadata metadata);
                edges.Add(new StateMachineGraphEdge(transition.InState, transition.OutState, transition.IsInstantTransition, metadata.Name, metadata.Description));
            }

            return new StateMachineGraph(definition.StartStateType, nodes, edges);
        }
    }
}
