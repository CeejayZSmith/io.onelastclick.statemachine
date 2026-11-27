using System;
using NUnit.Framework;
using OneLastClick.StateMachine;

namespace OneLastClick.StateMachine.Tests
{
    public class StateMachineBuilderTests
    {
        private class StateA : State
        {
        }

        private class StateB : State
        {
        }

        private class StateC : State
        {
        }

        private class DataStateA : State<Counter>
        {
        }

        private class ConfigStateA : StateWithConfig<Counter, string>
        {
        }

        [Test]
        public void Build_ReturnsTypedBlueprint_NoInputs()
        {
            StateMachineBuilder builder = new StateMachineBuilder();
            builder.AddState<StateA>();
            builder.SetStartState<StateA>();

            StateMachineBlueprint blueprint = builder.Build();

            Assert.IsInstanceOf<StateMachineBlueprint>(blueprint);
        }

        [Test]
        public void Build_ReturnsTypedBlueprint_Data()
        {
            StateMachineBuilder<Counter> builder = new StateMachineBuilder<Counter>();
            builder.AddState<DataStateA>();
            builder.SetStartState<DataStateA>();

            StateMachineBlueprint<Counter> blueprint = builder.Build();

            Assert.IsInstanceOf<StateMachineBlueprint<Counter>>(blueprint);
        }

        [Test]
        public void Build_ReturnsTypedBlueprint_WithConfig()
        {
            StateMachineWithConfigBuilder<Counter, string> builder = new();
            builder.AddState<ConfigStateA>();
            builder.SetStartState<ConfigStateA>();

            StateMachineBlueprintWithConfig<Counter, string> blueprint = builder.Build();

            Assert.IsInstanceOf<StateMachineBlueprintWithConfig<Counter, string>>(blueprint);
        }

        [Test]
        public void Build_ReturnsTypedBlueprint_Full()
        {
            StateMachineBuilder<Counter, NoContext, NoConfig> builder = new();
            builder.AddState<DataStateA>();
            builder.SetStartState<DataStateA>();

            StateMachineBlueprint<Counter, NoContext, NoConfig> blueprint = builder.Build();

            Assert.IsInstanceOf<StateMachineBlueprint<Counter, NoContext, NoConfig>>(blueprint);
        }

        [Test]
        public void AddState_Null_Throws()
        {
            StateMachineBuilder builder = new StateMachineBuilder();

            Assert.Throws<ArgumentNullException>(() => builder.AddState(null));
        }

        [Test]
        public void AddState_Duplicate_ThrowsInvalidOperation()
        {
            StateMachineBuilder builder = new StateMachineBuilder();
            builder.AddState<StateA>();

            Assert.Throws<InvalidOperationException>(() => builder.AddState<StateA>());
        }

        [Test]
        public void AddTransition_UnknownInState_Throws()
        {
            StateMachineBuilder builder = new StateMachineBuilder();
            builder.AddState<StateA>();

            Assert.Throws<InvalidOperationException>(() =>
                builder.AddTransition<StateB, StateA>(() => true));
        }

        [Test]
        public void AddTransition_UnknownOutState_Throws()
        {
            StateMachineBuilder builder = new StateMachineBuilder();
            builder.AddState<StateA>();

            Assert.Throws<InvalidOperationException>(() =>
                builder.AddTransition<StateA, StateB>(() => true));
        }

        [Test]
        public void AddInstantTransition_FlagsTransitionAsInstant()
        {
            StateMachineBuilder builder = new StateMachineBuilder();
            builder.AddState<StateA>();
            builder.AddState<StateB>();
            builder.SetStartState<StateA>();
            builder.AddInstantTransition<StateA, StateB>(() => true);

            StateMachineBlueprint blueprint = builder.Build();

            BaseStateTransition transition = blueprint.Transitions[0];
            Assert.IsTrue(transition.IsInstantTransition);
            Assert.AreEqual(typeof(StateA), transition.InState);
            Assert.AreEqual(typeof(StateB), transition.OutState);
        }

        [Test]
        public void AddTransition_NotInstant_UnlessSpecified()
        {
            StateMachineBuilder builder = new StateMachineBuilder();
            builder.AddState<StateA>();
            builder.AddState<StateB>();
            builder.SetStartState<StateA>();
            builder.AddTransition<StateA, StateB>(() => true);

            StateMachineBlueprint blueprint = builder.Build();

            BaseStateTransition transition = blueprint.Transitions[0];
            Assert.IsFalse(transition.IsInstantTransition);
        }

        [Test]
        public void Metadata_StateNameIsRecorded()
        {
            StateMachineBuilder builder = new StateMachineBuilder();
            builder.AddState<StateA>().WithName("Alpha");
            builder.SetStartState<StateA>();

            StateMachineBlueprint blueprint = builder.Build();

            Assert.IsTrue(blueprint.Metadata.TryGetState(typeof(StateA), out var metadata));
            Assert.AreEqual("Alpha", metadata.Name);
        }

        [Test]
        public void Blueprint_NullStartState_Throws()
        {
            Assert.Throws<ArgumentNullException>(() =>
                _ = new StateMachineBlueprint(
                    null,
                    new System.Collections.Generic.Dictionary<Type, BaseState<NoData, NoContext, NoConfig>>(),
                    new System.Collections.Generic.Dictionary<Type, System.Collections.Generic.List<BaseStateTransition<NoData, NoContext, NoConfig>>>()));
        }

        [Test]
        public void Blueprint_NullStates_Throws()
        {
            Assert.Throws<ArgumentNullException>(() =>
                _ = new StateMachineBlueprint(
                    typeof(StateA),
                    null,
                    new System.Collections.Generic.Dictionary<Type, System.Collections.Generic.List<BaseStateTransition<NoData, NoContext, NoConfig>>>()));
        }

        [Test]
        public void Blueprint_StartStateNotInStates_Throws()
        {
            var states = new System.Collections.Generic.Dictionary<Type, BaseState<NoData, NoContext, NoConfig>>
            {
                { typeof(StateA), new StateA() }
            };

            Assert.Throws<InvalidOperationException>(() =>
                _ = new StateMachineBlueprint(
                    typeof(StateC),
                    states,
                    new System.Collections.Generic.Dictionary<Type, System.Collections.Generic.List<BaseStateTransition<NoData, NoContext, NoConfig>>>()));
        }

        [Test]
        public void SetStartState_UnknownType_Throws()
        {
            StateMachineBuilder builder = new StateMachineBuilder();
            builder.AddState<StateA>();

            Assert.Throws<InvalidOperationException>(() => builder.SetStartState<StateB>());
        }

        [Test]
        public void AddTransition_NullCondition_Throws()
        {
            StateMachineBuilder builder = new StateMachineBuilder();
            builder.AddState<StateA>();
            builder.AddState<StateB>();

            Assert.Throws<ArgumentNullException>(() =>
                builder.AddTransition<StateA, StateB>((StateTransitionNoParameters<NoData, NoContext, NoConfig>.TransitionDelegate)null));
            Assert.Throws<ArgumentNullException>(() =>
                builder.AddInstantTransition<StateA, StateB>((StateTransitionNoParameters<NoData, NoContext, NoConfig>.TransitionDelegate)null));
            Assert.Throws<ArgumentNullException>(() =>
                builder.AddTransition<StateA, StateB>((StateTransition<NoData, NoContext, NoConfig>.TransitionDelegate)null));
            Assert.Throws<ArgumentNullException>(() =>
                builder.AddInstantTransition<StateA, StateB>((StateTransition<NoData, NoContext, NoConfig>.TransitionDelegate)null));
        }

        [Test]
        public void Build_SnapshotsStates_AddingAfterBuildDoesNotChangeBlueprint()
        {
            StateMachineBuilder builder = new StateMachineBuilder();
            builder.AddState<StateA>();
            builder.SetStartState<StateA>();

            StateMachineBlueprint blueprint = builder.Build();
            int originalCount = blueprint.States.Count;

            builder.AddState<StateB>();

            Assert.That(blueprint.States.Count, Is.EqualTo(originalCount));
        }

        [Test]
        public void Build_WithoutStartState_ThrowsInvalidOperation()
        {
            StateMachineBuilder builder = new StateMachineBuilder();
            builder.AddState<StateA>();

            Assert.Throws<InvalidOperationException>(() => builder.Build());
        }
    }
}
