using System;
using System.Text.RegularExpressions;
using NUnit.Framework;
using OneLastClick.StateMachine;
using UnityEngine;
using UnityEngine.TestTools;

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

        [Test]
        public void Create_StartsInConfiguredStartState()
        {
            StateMachineBuilder blueprintBuilder = new StateMachineBuilder();

            blueprintBuilder.AddState<StateA>();
            blueprintBuilder.AddState<StateB>();
            blueprintBuilder.SetStartState<StateA>();

            StateMachineBlueprint blueprint = blueprintBuilder.Build();

            var instance = StateMachineFactory.Create(blueprint);

            Assert.AreEqual(typeof(StateA), instance.CurrentStateType);
        }

        [Test]
        public void OnLogic_EntersStartStateOnFirstTick()
        {
            StateMachineBuilder blueprintBuilder = new StateMachineBuilder();

            StateA stateA = new StateA();
            blueprintBuilder.AddState(stateA);
            blueprintBuilder.SetStartState<StateA>();

            StateMachineBlueprint blueprint = blueprintBuilder.Build();

            var instance = StateMachineFactory.Create(blueprint);

            Assert.AreEqual(0, stateA.EnterCount);

            instance.OnLogic();

            Assert.AreEqual(1, stateA.EnterCount);
            Assert.AreEqual(1, stateA.LogicCount);
        }

        [Test]
        public void OnLogic_DoesNotEnterStartStateTwice()
        {
            StateMachineBuilder blueprintBuilder = new StateMachineBuilder();

            StateA stateA = new StateA();
            blueprintBuilder.AddState(stateA);
            blueprintBuilder.SetStartState<StateA>();

            StateMachineBlueprint blueprint = blueprintBuilder.Build();

            var instance = StateMachineFactory.Create(blueprint);

            instance.OnLogic();
            instance.OnLogic();

            Assert.AreEqual(1, stateA.EnterCount);
            Assert.AreEqual(2, stateA.LogicCount);
        }

        [Test]
        public void OnLogic_TransitionsWhenConditionIsMet()
        {
            bool shouldTransition = false;

            StateMachineBuilder blueprintBuilder = new StateMachineBuilder();

            blueprintBuilder.AddState<StateA>();
            blueprintBuilder.AddState<StateB>();
            blueprintBuilder.SetStartState<StateA>();
            blueprintBuilder.AddTransition<StateA, StateB>(() => shouldTransition);

            StateMachineBlueprint blueprint = blueprintBuilder.Build();

            var instance = StateMachineFactory.Create(blueprint);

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

            StateMachineBuilder blueprintBuilder = new StateMachineBuilder();

            blueprintBuilder.AddState(stateA);
            blueprintBuilder.AddState(stateB);
            blueprintBuilder.SetStartState<StateA>();
            blueprintBuilder.AddTransition<StateA, StateB>(() => shouldTransition);

            StateMachineBlueprint blueprint = blueprintBuilder.Build();

            var instance = StateMachineFactory.Create(blueprint);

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

            StateMachineBuilder blueprintBuilder = new StateMachineBuilder();

            blueprintBuilder.AddState<StateA>();
            blueprintBuilder.AddState<StateB>();
            blueprintBuilder.SetStartState<StateA>();
            blueprintBuilder.AddTransition<StateA, StateB>(() => shouldTransition);

            StateMachineBlueprint blueprint = blueprintBuilder.Build();

            var instance = StateMachineFactory.Create(blueprint);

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
            StateA stateA = new StateA();
            StateB stateB = new StateB();

            StateMachineBuilder blueprintBuilder = new StateMachineBuilder();

            blueprintBuilder.AddState(stateA);
            blueprintBuilder.AddState(stateB);
            blueprintBuilder.SetStartState<StateA>();
            blueprintBuilder.AddTransition<StateA, StateB>(() => true);

            StateMachineBlueprint blueprint = blueprintBuilder.Build();

            Assert.AreEqual(2, blueprint.States.Count);
            CollectionAssert.AreEquivalent(new[] { typeof(StateA), typeof(StateB) }, blueprint.States.Keys);
            Assert.AreEqual(1, System.Linq.Enumerable.Count(blueprint.Transitions));
        }

        [Test]
        public void InstantTransition_CreateInfiniteLoop_ErrorsExceedsMaxInstantTransitions()
        {
            StateMachineBuilder blueprintBuilder = new StateMachineBuilder();

            blueprintBuilder.AddState<StateA>();
            blueprintBuilder.AddState<StateB>();
            blueprintBuilder.SetStartState<StateA>();
            blueprintBuilder.AddInstantTransition<StateA, StateB>(() => true);
            blueprintBuilder.AddInstantTransition<StateB, StateA>(() => true);

            StateMachineBlueprint blueprint = blueprintBuilder.Build();

            var instance = StateMachineFactory.Create(blueprint);

            LogAssert.Expect(LogType.Error, new Regex(@"Exceeded max instant transitions \(10\)"));

            Assert.DoesNotThrow(() => instance.OnLogic());
            Assert.IsTrue(instance.ExceededMaxInstantTransitions);
        }
    }
}
