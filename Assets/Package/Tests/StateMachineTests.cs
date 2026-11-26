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
            StateMachineBlueprintBuilder blueprintBuilder = new StateMachineBlueprintBuilder();

            blueprintBuilder.AddState<StateA>();
            blueprintBuilder.AddState<StateB>();
            blueprintBuilder.SetStartState<StateA>();

            StateMachineBlueprint blueprint = blueprintBuilder.Build();
            
            var instance = StateMachineFactory.CreateInstance(blueprint);

            Assert.AreEqual(typeof(StateA), instance.CurrentStateType);
        }

        [Test]
        public void OnLogic_EntersStartStateOnFirstTick()
        {
            StateMachineBlueprintBuilder blueprintBuilder = new StateMachineBlueprintBuilder();

            StateA stateA = new StateA();
            blueprintBuilder.AddState(stateA);
            blueprintBuilder.SetStartState<StateA>();

            StateMachineBlueprint blueprint = blueprintBuilder.Build();
            
            var instance = StateMachineFactory.CreateInstance(blueprint);

            Assert.AreEqual(0, stateA.EnterCount);

            instance.OnLogic();

            Assert.AreEqual(1, stateA.EnterCount);
            Assert.AreEqual(1, stateA.LogicCount);
        }

        [Test]
        public void OnLogic_DoesNotEnterStartStateTwice()
        {
            StateMachineBlueprintBuilder blueprintBuilder = new StateMachineBlueprintBuilder();

            StateA stateA = new StateA();
            blueprintBuilder.AddState(stateA);
            blueprintBuilder.SetStartState<StateA>();

            StateMachineBlueprint blueprint = blueprintBuilder.Build();
            
            var instance = StateMachineFactory.CreateInstance(blueprint);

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
            
            StateMachineBlueprintBuilder blueprintBuilder = new StateMachineBlueprintBuilder();

            blueprintBuilder.AddState(stateA);
            blueprintBuilder.AddState(stateB);
            blueprintBuilder.SetStartState<StateA>();
            blueprintBuilder.AddTransition<StateA, StateB>(() => shouldTransition);

            StateMachineBlueprint blueprint = blueprintBuilder.Build();
            
            var instance = StateMachineFactory.CreateInstance(blueprint);


            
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
            
            StateMachineBlueprintBuilder blueprintBuilder = new StateMachineBlueprintBuilder();

            blueprintBuilder.AddState(stateA);
            blueprintBuilder.AddState(stateB);
            blueprintBuilder.SetStartState<StateA>();
            blueprintBuilder.AddTransition<StateA, StateB>(() => shouldTransition);

            StateMachineBlueprint blueprint = blueprintBuilder.Build();
            
            var instance = StateMachineFactory.CreateInstance(blueprint);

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

            StateMachineBlueprintBuilder blueprintBuilder = new StateMachineBlueprintBuilder();

            blueprintBuilder.AddState<StateA>();
            blueprintBuilder.AddState<StateB>();
            blueprintBuilder.SetStartState<StateA>();
            blueprintBuilder.AddTransition<StateA, StateB>(() => shouldTransition);

            StateMachineBlueprint blueprint = blueprintBuilder.Build();
            
            var instance = StateMachineFactory.CreateInstance(blueprint);
            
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
            
            StateMachineBlueprintBuilder blueprintBuilder = new StateMachineBlueprintBuilder();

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
            StateMachineBlueprintBuilder blueprintBuilder = new StateMachineBlueprintBuilder();

            blueprintBuilder.AddState<StateA>();
            blueprintBuilder.AddState<StateB>();
            blueprintBuilder.SetStartState<StateA>();
            blueprintBuilder.AddInstantTransition<StateA, StateB>(() => true);
            blueprintBuilder.AddInstantTransition<StateB, StateA>(() => true);

            StateMachineBlueprint blueprint = blueprintBuilder.Build();

            var instance = StateMachineFactory.CreateInstance(blueprint);

            Assert.DoesNotThrow(() => instance.OnLogic());
            Assert.IsTrue(instance.ExceededMaxInstantTransitions);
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
