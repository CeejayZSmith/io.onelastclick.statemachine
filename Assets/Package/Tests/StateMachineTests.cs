using System;
using NUnit.Framework;
using OneLastClick.StateMachine;

namespace OneLastClick.StateMachine.Tests
{
    public class StateMachineTests
    {
        private class StateA : State
        {
            public int EnterCount;
            public int LogicCount;
            public int ExitCount;

            protected override void OnEnterInternal() => EnterCount++;
            protected override void OnLogicInternal() => LogicCount++;
            protected override void OnExitInternal() => ExitCount++;
        }

        private class StateB : State
        {
            public int EnterCount;
            public int LogicCount;
            public int ExitCount;

            protected override void OnEnterInternal() => EnterCount++;
            protected override void OnLogicInternal() => LogicCount++;
            protected override void OnExitInternal() => ExitCount++;
        }

        private class StateC : State
        {
        }

        [Test]
        public void CreateInstance_StartsInConfiguredStartState()
        {
            StateMachineBlueprint blueprint = new StateMachineBuilder()
                .AddState<StateA>()
                .AddState<StateB>()
                .SetStartState<StateA>()
                .Build();

            var instance = StateMachineFactory.CreateInstance(blueprint, default(NoData), default(NoContext), default(NoConfig));

            Assert.AreEqual(typeof(StateA), instance.CurrentStateType);
        }

        [Test]
        public void OnLogic_EntersStartStateOnFirstTick()
        {
            StateA stateA = new StateA();
            StateMachineBlueprint blueprint = new StateMachineBuilder()
                .AddState(stateA)
                .SetStartState<StateA>()
                .Build();

            var instance = StateMachineFactory.CreateInstance(blueprint, default(NoData), default(NoContext), default(NoConfig));

            Assert.AreEqual(0, stateA.EnterCount);

            instance.OnLogic();

            Assert.AreEqual(1, stateA.EnterCount);
            Assert.AreEqual(1, stateA.LogicCount);
        }

        [Test]
        public void OnLogic_DoesNotEnterStartStateTwice()
        {
            StateA stateA = new StateA();
            StateMachineBlueprint blueprint = new StateMachineBuilder()
                .AddState(stateA)
                .SetStartState<StateA>()
                .Build();

            var instance = StateMachineFactory.CreateInstance(blueprint, default(NoData), default(NoContext), default(NoConfig));

            instance.OnLogic();
            instance.OnLogic();

            Assert.AreEqual(1, stateA.EnterCount);
            Assert.AreEqual(2, stateA.LogicCount);
        }

        [Test]
        public void OnLogic_TransitionsWhenConditionIsMet()
        {
            bool shouldTransition = false;

            StateA stateA = new StateA();
            StateB stateB = new StateB();

            StateMachineBlueprint blueprint = new StateMachineBuilder()
                .AddState(stateA)
                .AddState(stateB)
                .SetStartState<StateA>()
                .AddTransition<StateA, StateB>(() => shouldTransition)
                .Build();

            var instance = StateMachineFactory.CreateInstance(blueprint, default(NoData), default(NoContext), default(NoConfig));

            instance.OnLogic();
            Assert.AreEqual(typeof(StateA), instance.CurrentStateType);

            shouldTransition = true;
            instance.OnLogic();

            Assert.AreEqual(typeof(StateB), instance.CurrentStateType);
        }

        [Test]
        public void OnLogic_TransitionExitsPreviousStateAndEntersNewState()
        {
            bool shouldTransition = false;

            StateA stateA = new StateA();
            StateB stateB = new StateB();

            StateMachineBlueprint blueprint = new StateMachineBuilder()
                .AddState(stateA)
                .AddState(stateB)
                .SetStartState<StateA>()
                .AddTransition<StateA, StateB>(() => shouldTransition)
                .Build();

            var instance = StateMachineFactory.CreateInstance(blueprint, default(NoData), default(NoContext), default(NoConfig));

            instance.OnLogic();
            shouldTransition = true;
            instance.OnLogic();

            Assert.AreEqual(1, stateA.ExitCount);
            Assert.AreEqual(1, stateB.EnterCount);
        }

        [Test]
        public void OnLogic_RaisesStateChangedEvent()
        {
            bool shouldTransition = false;

            StateMachineBlueprint blueprint = new StateMachineBuilder()
                .AddState<StateA>()
                .AddState<StateB>()
                .SetStartState<StateA>()
                .AddTransition<StateA, StateB>(() => shouldTransition)
                .Build();

            var instance = StateMachineFactory.CreateInstance(blueprint, default(NoData), default(NoContext), default(NoConfig));

            Type fromState = null;
            Type toState = null;
            instance.OnChangedStateEvent += (from, to) =>
            {
                fromState = from;
                toState = to;
            };

            instance.OnLogic();
            shouldTransition = true;
            instance.OnLogic();

            Assert.AreEqual(typeof(StateA), fromState);
            Assert.AreEqual(typeof(StateB), toState);
        }

        [Test]
        public void Blueprint_ExposesConfiguredStatesAndTransitions()
        {
            StateMachineBlueprint blueprint = new StateMachineBuilder()
                .AddState<StateA>()
                .AddState<StateB>()
                .SetStartState<StateA>()
                .AddTransition<StateA, StateB>(() => true)
                .Build();

            Assert.AreEqual(2, blueprint.States.Count);
            CollectionAssert.AreEquivalent(new[] { typeof(StateA), typeof(StateB) }, blueprint.States.Keys);
            Assert.AreEqual(1, System.Linq.Enumerable.Count(blueprint.Transitions));
        }

        [Test]
        public void InstantTransition_WithFalseCondition_DoesNotExceedMaxInstantTransitions()
        {
            StateMachineBlueprint blueprint = new StateMachineBuilder()
                .AddState<StateA>()
                .SetStartState<StateA>()
                .AddInstantTransition<StateA, StateA>(() => false)
                .Build();

            var instance = StateMachineFactory.CreateInstance(blueprint, default(NoData), default(NoContext), default(NoConfig));

            Assert.DoesNotThrow(() => instance.OnLogic());
            Assert.IsFalse(instance.ExceededMaxInstantTransitions);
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
    }
}
