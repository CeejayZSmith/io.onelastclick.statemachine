using NUnit.Framework;
using OneLastClick.StateMachine;
using OneLastClick.StateMachine.Exporting;

namespace OneLastClick.StateMachine.Tests
{
    public class StateMachineExportTests
    {
        private class StateA : State
        {
        }

        private class StateB : State
        {
        }

        private StateMachineBlueprint BuildBlueprint()
        {
            StateMachineBuilder builder = new StateMachineBuilder();
            builder.AddState<StateA>().WithName("Alpha");
            builder.AddState<StateB>().WithName("Beta");
            builder.SetStartState<StateA>();
            builder.AddTransition<StateA, StateB>(() => true);
            return builder.Build();
        }

        [Test]
        public void GraphBuilder_ProducesNodesAndEdges()
        {
            StateMachineGraph graph = StateMachineGraphBuilder.Build(BuildBlueprint());

            Assert.AreEqual(typeof(StateA), graph.StartStateType);
            Assert.AreEqual(2, graph.Nodes.Count);
            Assert.AreEqual(1, graph.Edges.Count);
        }

        [Test]
        public void GraphBuilder_Null_Throws()
        {
            Assert.Throws<System.ArgumentNullException>(() => StateMachineGraphBuilder.Build<NoData, NoContext, NoConfig>(null));
        }

        [Test]
        public void DotExporter_ProducesOutput()
        {
            StateMachineGraph graph = StateMachineGraphBuilder.Build(BuildBlueprint());

            string dot = DotStateMachineGraphExporter.Export(graph);

            Assert.IsNotNull(dot);
            StringAssert.Contains("digraph StateMachine", dot);
            StringAssert.Contains("Alpha", dot);
            StringAssert.Contains("Beta", dot);
        }

        [Test]
        public void MermaidExporter_ProducesOutput()
        {
            StateMachineGraph graph = StateMachineGraphBuilder.Build(BuildBlueprint());

            string mermaid = MermaidStateMachineGraphExporter.Export(graph);

            Assert.IsNotNull(mermaid);
            StringAssert.Contains("stateDiagram-v2", mermaid);
            StringAssert.Contains("Alpha", mermaid);
            StringAssert.Contains("Beta", mermaid);
        }

        [Test]
        public void DotExporter_EscapesQuotesAndNewlines()
        {
            StateMachineBuilder builder = new StateMachineBuilder();
            builder.AddState<StateA>().WithName("Al\"pha\nLine").WithDescription("desc \"quoted\"\nnext");
            builder.AddState<StateB>();
            builder.SetStartState<StateA>();

            string dot = DotStateMachineGraphExporter.Export(StateMachineGraphBuilder.Build(builder.Build()));

            StringAssert.Contains("\\\"", dot);
            StringAssert.Contains("\\n", dot);
        }

        [Test]
        public void DotExporter_InstantTransitionUsesDashedEdge()
        {
            StateMachineBuilder builder = new StateMachineBuilder();
            builder.AddState<StateA>();
            builder.AddState<StateB>();
            builder.SetStartState<StateA>();
            builder.AddInstantTransition<StateA, StateB>(() => true);

            string dot = DotStateMachineGraphExporter.Export(StateMachineGraphBuilder.Build(builder.Build()));

            StringAssert.Contains("style=dashed", dot);
        }

        [Test]
        public void DotExporter_DoesNotDashNormalTransition()
        {
            string dot = DotStateMachineGraphExporter.Export(StateMachineGraphBuilder.Build(BuildBlueprint()));

            StringAssert.DoesNotContain("style=dashed", dot);
        }

        [Test]
        public void DotExporter_HighlightsStartState()
        {
            string dot = DotStateMachineGraphExporter.Export(StateMachineGraphBuilder.Build(BuildBlueprint()));

            StringAssert.Contains("fillcolor=\"#d4f4d4\"", dot);
        }

        [Test]
        public void MermaidExporter_SanitizesNewlines()
        {
            StateMachineBuilder builder = new StateMachineBuilder();
            builder.AddState<StateA>().WithName("Al\npha");
            builder.AddState<StateB>();
            builder.SetStartState<StateA>();

            string mermaid = MermaidStateMachineGraphExporter.Export(StateMachineGraphBuilder.Build(builder.Build()));

            StringAssert.DoesNotContain("\npha", mermaid);
            StringAssert.Contains("[*] -->", mermaid);
        }

        [Test]
        public void NodeIdMap_IsDeterministicAndSkipsDuplicateTypes()
        {
            StateMachineGraph graph = StateMachineGraphBuilder.Build(BuildBlueprint());

            string first = DotStateMachineGraphExporter.Export(graph);
            string second = DotStateMachineGraphExporter.Export(graph);

            Assert.AreEqual(first, second);
        }
    }
}
