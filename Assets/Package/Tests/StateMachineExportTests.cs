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
    }
}
