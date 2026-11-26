using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace OneLastClick.StateMachine.Exporting
{
    public static class MermaidStateMachineGraphExporter
    {
        public static string Export(StateMachineGraph graph)
        {
            if (graph == null)
            {
                throw new ArgumentNullException(nameof(graph));
            }

            var sb = new StringBuilder();
            sb.AppendLine("stateDiagram-v2");

            Dictionary<Type, string> ids = StateMachineGraphNodeIdMap.Create(graph);

            if (graph.StartStateType != null && ids.ContainsKey(graph.StartStateType))
            {
                sb.Append("    [*] --> ").AppendLine(ids[graph.StartStateType]);
            }

            foreach (StateMachineGraphNode node in graph.Nodes)
            {
                string id = ids[node.StateType];
                string label = string.IsNullOrEmpty(node.Description)
                    ? node.DisplayName
                    : node.DisplayName + " - " + node.Description;

                if (label != id)
                {
                    sb.Append("    ").Append(id).Append(" : ").AppendLine(Sanitize(label));
                }
            }

            foreach (StateMachineGraphEdge edge in graph.Edges)
            {
                if (ids.ContainsKey(edge.InState) == false || ids.ContainsKey(edge.OutState) == false)
                {
                    continue;
                }

                sb.Append("    ").Append(ids[edge.InState]).Append(" --> ").Append(ids[edge.OutState]);

                var labelParts = new List<string>();
                if (string.IsNullOrEmpty(edge.Name) == false)
                {
                    labelParts.Add(edge.Name);
                }

                if (string.IsNullOrEmpty(edge.Description) == false)
                {
                    labelParts.Add(edge.Description);
                }

                if (labelParts.Count > 0)
                {
                    sb.Append(" : ").Append(Sanitize(string.Join(" - ", labelParts)));
                }

                sb.AppendLine();
            }

            return sb.ToString();
        }

        private static string Sanitize(string value)
        {
            if (string.IsNullOrEmpty(value))
            {
                return string.Empty;
            }

            return value.Replace("\r\n", " ").Replace("\n", " ").Replace("\r", " ");
        }
    }
}
