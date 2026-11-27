using System;
using NUnit.Framework;
using OneLastClick.StateMachine;
using OneLastClick.StateMachine.Metadata;

namespace OneLastClick.StateMachine.Tests
{
    public class StateMachineMetadataTests
    {
        private class StateA : State
        {
        }

        private class StateB : State
        {
        }

        private StateMachineBlueprint BuildBlueprintWithTransition()
        {
            StateMachineBuilder builder = new StateMachineBuilder();
            builder.AddState<StateA>();
            builder.AddState<StateB>();
            builder.SetStartState<StateA>();
            builder.AddTransition<StateA, StateB>(() => true);
            return builder.Build();
        }

        private static BaseStateTransition GetSingleTransition(StateMachineBlueprint blueprint)
        {
            return System.Linq.Enumerable.Single(blueprint.Transitions);
        }

        [Test]
        public void StateBuilder_WithName_IsRecorded()
        {
            StateMachineBuilder builder = new StateMachineBuilder();
            builder.AddState<StateA>().WithName("Alpha");
            builder.SetStartState<StateA>();

            StateMachineBlueprint blueprint = builder.Build();

            Assert.IsTrue(blueprint.Metadata.TryGetState(typeof(StateA), out StateMetadata metadata));
            Assert.AreEqual("Alpha", metadata.Name);
        }

        [Test]
        public void StateBuilder_WithDescription_IsRecorded()
        {
            StateMachineBuilder builder = new StateMachineBuilder();
            builder.AddState<StateA>().WithDescription("The idle state");
            builder.SetStartState<StateA>();

            StateMachineBlueprint blueprint = builder.Build();

            Assert.IsTrue(blueprint.Metadata.TryGetState(typeof(StateA), out StateMetadata metadata));
            Assert.AreEqual("The idle state", metadata.Description);
        }

        [Test]
        public void StateBuilder_WithNameAndDescription_BothRecorded()
        {
            StateMachineBuilder builder = new StateMachineBuilder();
            builder.AddState<StateA>()
                .WithName("Alpha")
                .WithDescription("The idle state");
            builder.SetStartState<StateA>();

            StateMachineBlueprint blueprint = builder.Build();

            Assert.IsTrue(blueprint.Metadata.TryGetState(typeof(StateA), out StateMetadata metadata));
            Assert.AreEqual("Alpha", metadata.Name);
            Assert.AreEqual("The idle state", metadata.Description);
        }

        [Test]
        public void StateMetadata_TryGetState_Missing_ReturnsFalse()
        {
            StateMachineBuilder builder = new StateMachineBuilder();
            builder.AddState<StateA>();
            builder.SetStartState<StateA>();

            StateMachineBlueprint blueprint = builder.Build();

            Assert.IsFalse(blueprint.Metadata.TryGetState(typeof(StateB), out _));
        }

        [Test]
        public void StateMetadata_SetName_NullType_Throws()
        {
            StateMachineMetadata metadata = new StateMachineMetadata();

            Assert.Throws<ArgumentNullException>(() => metadata.SetName((Type)null, "x"));
        }

        [Test]
        public void TransitionBuilder_WithDescription_IsRecorded()
        {
            StateMachineBuilder builder = new StateMachineBuilder();
            builder.AddState<StateA>();
            builder.AddState<StateB>();
            builder.SetStartState<StateA>();
            builder.AddTransition<StateA, StateB>(() => true).WithDescription("on hit");

            StateMachineBlueprint blueprint = builder.Build();
            BaseStateTransition transition = GetSingleTransition(blueprint);

            Assert.IsTrue(blueprint.Metadata.TryGetTransition(transition, out TransitionMetadata metadata));
            Assert.AreEqual("on hit", metadata.Description);
        }

        [Test]
        public void TransitionBuilder_WithName_IsRecorded()
        {
            StateMachineBuilder builder = new StateMachineBuilder();
            builder.AddState<StateA>();
            builder.AddState<StateB>();
            builder.SetStartState<StateA>();
            builder.AddTransition<StateA, StateB>(() => true).WithName("ToB");

            StateMachineBlueprint blueprint = builder.Build();
            BaseStateTransition transition = GetSingleTransition(blueprint);

            Assert.IsTrue(blueprint.Metadata.TryGetTransition(transition, out TransitionMetadata metadata));
            Assert.AreEqual("ToB", metadata.Name);
        }

        [Test]
        public void TransitionMetadata_TryGetTransition_Missing_ReturnsFalse()
        {
            StateMachineBlueprint blueprint = BuildBlueprintWithTransition();
            BaseStateTransition transition = GetSingleTransition(blueprint);

            Assert.IsFalse(blueprint.Metadata.TryGetTransition(transition, out _));
        }

        [Test]
        public void TransitionMetadata_SetName_NullTransition_Throws()
        {
            StateMachineMetadata metadata = new StateMachineMetadata();

            Assert.Throws<ArgumentNullException>(() => metadata.SetName((BaseStateTransition)null, "x"));
        }
    }
}
