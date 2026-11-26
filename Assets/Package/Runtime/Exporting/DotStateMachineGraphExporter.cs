using System;
using System.Collections.Generic;
using System.Text;

namespace OneLastClick.StateMachine.Exporting
{
    public static class DotStateMachineGraphExporter
    {
        public static string Export(StateMachineGraph graph)
        {
            if (graph == null)
            {
                throw new ArgumentNullException(nameof(graph));
            }

            var sb = new StringBuilder();
            sb.AppendLine("digraph StateMachine {");
            sb.AppendLine("    rankdir=LR;");
            sb.AppendLine("    node [shape=box, style=rounded, fontname=\"Helvetica\"];");
            sb.AppendLine("    edge [fontname=\"Helvetica\", fontsize=10];");
            sb.AppendLine();

            Dictionary<Type, string> ids = StateMachineGraphNodeIdMap.Create(graph);
            Type startState = graph.StartStateType;

            foreach (StateMachineGraphNode node in graph.Nodes)
            {
                string id = ids[node.StateType];
                string label = Escape(node.DisplayName);
                bool isStart = node.StateType == startState;

                sb.Append("    ").Append(id)
                    .Append(" [label=\"").Append(label).Append('"');
                if (isStart)
                {
                    sb.Append(", style=\"rounded,filled\", fillcolor=\"#d4f4d4\"");
                }

                if (string.IsNullOrEmpty(node.Description) == false)
                {
                    sb.Append(", tooltip=\"").Append(Escape(node.Description)).Append('"');
                }

                sb.AppendLine("];");
            }

            sb.AppendLine();

            foreach (StateMachineGraphEdge edge in graph.Edges)
            {
                if (ids.ContainsKey(edge.InState) == false || ids.ContainsKey(edge.OutState) == false)
                {
                    continue;
                }

                sb.Append("    ").Append(ids[edge.InState]).Append(" -> ").Append(ids[edge.OutState]).Append(" [");

                var attrs = new List<string>();
                if (string.IsNullOrEmpty(edge.Name) == false)
                {
                    attrs.Add("label=\"" + Escape(edge.Name) + "\"");
                }

                if (edge.IsInstant)
                {
                    attrs.Add("style=dashed");
                }

                if (string.IsNullOrEmpty(edge.Description) == false)
                {
                    attrs.Add("tooltip=\"" + Escape(edge.Description) + "\"");
                }

                sb.Append(string.Join(", ", attrs));
                sb.AppendLine("];");
            }

            sb.AppendLine("}");
            return sb.ToString();
        }

        private static string Escape(string value)
        {
            if (string.IsNullOrEmpty(value))
            {
                return string.Empty;
            }

            return value
                .Replace("\\", "\\\\")
                .Replace("\"", "\\\"")
                .Replace("\r\n", "\\n")
                .Replace("\n", "\\n")
                .Replace("\r", "\\n");
        }
    }
}
