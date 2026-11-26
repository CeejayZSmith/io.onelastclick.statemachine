using System;
using System.Collections.Generic;

namespace OneLastClick.StateMachine.Exporting
{
    internal static class StateMachineGraphNodeIdMap
    {
        public static Dictionary<Type, string> Create(StateMachineGraph graph)
        {
            var ids = new Dictionary<Type, string>(graph.Nodes.Count);
            int index = 0;
            foreach (StateMachineGraphNode node in graph.Nodes)
            {
                if (node.StateType != null && ids.ContainsKey(node.StateType) == false)
                {
                    ids.Add(node.StateType, "n" + index);
                }

                index++;
            }

            return ids;
        }
    }
}