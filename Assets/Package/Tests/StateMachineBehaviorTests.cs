using System.Collections.Generic;
using System.Text.RegularExpressions;
using NUnit.Framework;
using OneLastClick.StateMachine;
using UnityEngine;
using UnityEngine.TestTools;

namespace OneLastClick.StateMachine.Tests
{
    public class StateMachineBehaviorTests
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
            public int EnterCount;
            public int LogicCount;
            public int ExitCount;

            protected override void OnEnterInternal() => EnterCount++;
            protected override void OnLogicInternal() => LogicCount++;
            protected override void OnExitInternal() => ExitCount++;
        }

        [Test]
        public void InstantTransition_ChainsThroughMultipleStates()
        {
            StateMachineBuilder builder = new StateMachineBuilder();
            builder.AddState<StateA>();
            builder.AddState<StateB>();
            builder.AddState<StateC>();
            builder.SetStartState<StateA>();
            builder.AddInstantTransition<StateA, StateB>(() => true);
            builder.AddInstantTransition<StateB, StateC>(() => true);

            StateMachine instance = StateMachineFactory.Create(builder.Build());

            instance.OnLogic();

            Assert.That(instance.CurrentStateType, Is.EqualTo(typeof(StateC)));
            Assert.That(instance.LastInstantTransitionPath, Is.EqualTo(new[] { typeof(StateA), typeof(StateB), typeof(StateC) }));
            Assert.That(instance.LastInstantTransitionCount, Is.EqualTo(2));
            Assert.That(instance.ExceededMaxInstantTransitions, Is.False);
        }

        [Test]
        public void InstantTransition_ConditionFalseDoesNotFire()
        {
            bool shouldTransition = false;

            StateMachineBuilder builder = new StateMachineBuilder();
            builder.AddState<StateA>();
            builder.AddState<StateB>();
            builder.SetStartState<StateA>();
            builder.AddInstantTransition<StateA, StateB>(() => shouldTransition);

            StateMachine instance = StateMachineFactory.Create(builder.Build());

            instance.OnLogic();
            Assert.That(instance.CurrentStateType, Is.EqualTo(typeof(StateA)));

            shouldTransition = true;
            instance.OnLogic();
            Assert.That(instance.CurrentStateType, Is.EqualTo(typeof(StateB)));
        }

        [Test]
        public void InstantTransition_StopsAtCapBeforeRunningCappedStateLogic()
        {
            StateA stateA = new StateA();
            StateB stateB = new StateB();
            StateC stateC = new StateC();

            var blueprint = new StateMachineBlueprint<NoData, NoContext, NoConfig>(
                typeof(StateA),
                new Dictionary<System.Type, BaseState<NoData, NoContext, NoConfig>>
                {
                    { typeof(StateA), stateA },
                    { typeof(StateB), stateB },
                    { typeof(StateC), stateC }
                },
                new Dictionary<System.Type, List<BaseStateTransition<NoData, NoContext, NoConfig>>>
                {
                    {
                        typeof(StateA),
                        new List<BaseStateTransition<NoData, NoContext, NoConfig>>
                        {
                            StateTransitionNoParameters<NoData, NoContext, NoConfig>.CreateInstantTransition<StateA, StateB>(() => true)
                        }
                    },
                    {
                        typeof(StateB),
                        new List<BaseStateTransition<NoData, NoContext, NoConfig>>
                        {
                            StateTransitionNoParameters<NoData, NoContext, NoConfig>.CreateInstantTransition<StateB, StateC>(() => true)
                        }
                    }
                },
                maxInstantIterationsPerTick: 1);

            StateMachine<NoData, NoContext, NoConfig> instance =
                new StateMachine<NoData, NoContext, NoConfig>(blueprint, default, default, default);

            LogAssert.Expect(LogType.Error, new Regex(@"Exceeded max instant transitions"));

            instance.OnLogic();

            Assert.That(instance.ExceededMaxInstantTransitions, Is.True);
            Assert.That(instance.LastInstantTransitionCount, Is.EqualTo(1));
            Assert.That(instance.CurrentStateType, Is.EqualTo(typeof(StateB)));
            Assert.That(stateA.LogicCount, Is.EqualTo(1));
            Assert.That(stateB.EnterCount, Is.EqualTo(1));
            Assert.That(stateB.LogicCount, Is.EqualTo(0));
            Assert.That(stateC.EnterCount, Is.EqualTo(0));
            Assert.That(stateC.LogicCount, Is.EqualTo(0));
        }

        [Test]
        public void ExceededMaxInstantTransitions_ResetsOnNextTick()
        {
            bool loop = true;

            StateMachineBuilder builder = new StateMachineBuilder();
            builder.AddState<StateA>();
            builder.AddState<StateB>();
            builder.SetStartState<StateA>();
            builder.AddInstantTransition<StateA, StateB>(() => loop);
            builder.AddInstantTransition<StateB, StateA>(() => loop);

            StateMachine instance = StateMachineFactory.Create(builder.Build());

            LogAssert.Expect(LogType.Error, new Regex(@"Exceeded max instant transitions"));
            instance.OnLogic();
            Assert.That(instance.ExceededMaxInstantTransitions, Is.True);

            loop = false;
            Assert.DoesNotThrow(() => instance.OnLogic());
            Assert.That(instance.ExceededMaxInstantTransitions, Is.False);
        }

        [Test]
        public void NormalTransition_FiresAtMostOncePerTick()
        {
            StateA stateA = new StateA();
            StateB stateB = new StateB();

            StateMachineBuilder builder = new StateMachineBuilder();
            builder.AddState(stateA);
            builder.AddState(stateB);
            builder.SetStartState<StateA>();
            builder.AddTransition<StateA, StateB>(() => true);

            StateMachine instance = StateMachineFactory.Create(builder.Build());

            instance.OnLogic();

            Assert.That(instance.CurrentStateType, Is.EqualTo(typeof(StateB)));
            Assert.That(stateA.LogicCount, Is.EqualTo(1));
            Assert.That(stateB.EnterCount, Is.EqualTo(1));
            Assert.That(stateB.LogicCount, Is.EqualTo(0));
        }

        [Test]
        public void TryAnyTransitions_FirstMatchWins()
        {
            StateMachineBuilder builder = new StateMachineBuilder();
            builder.AddState<StateA>();
            builder.AddState<StateB>();
            builder.AddState<StateC>();
            builder.SetStartState<StateA>();
            builder.AddTransition<StateA, StateB>(() => true);
            builder.AddTransition<StateA, StateC>(() => true);

            StateMachine instance = StateMachineFactory.Create(builder.Build());

            instance.OnLogic();

            Assert.That(instance.CurrentStateType, Is.EqualTo(typeof(StateB)));
        }

        [Test]
        public void OnLogic_RunsCurrentStateLogicBeforeExitAndEnter()
        {
            StateA stateA = new StateA();
            StateB stateB = new StateB();

            StateMachineBuilder builder = new StateMachineBuilder();
            builder.AddState(stateA);
            builder.AddState(stateB);
            builder.SetStartState<StateA>();
            builder.AddTransition<StateA, StateB>(() => stateA.LogicCount >= 2);

            StateMachine instance = StateMachineFactory.Create(builder.Build());

            instance.OnLogic();
            Assert.That(instance.CurrentStateType, Is.EqualTo(typeof(StateA)));

            instance.OnLogic();

            Assert.That(instance.CurrentStateType, Is.EqualTo(typeof(StateB)));
            Assert.That(stateA.LogicCount, Is.EqualTo(2));
            Assert.That(stateA.ExitCount, Is.EqualTo(1));
            Assert.That(stateB.EnterCount, Is.EqualTo(1));
        }

        [Test]
        public void Blueprint_GetTransitionsFrom_UnknownOrNull_ReturnsEmpty()
        {
            StateMachineBuilder builder = new StateMachineBuilder();
            builder.AddState<StateA>();
            builder.SetStartState<StateA>();

            StateMachineBlueprint blueprint = builder.Build();

            Assert.That(blueprint.GetTransitionsFrom(typeof(StateB)), Is.Empty);
            Assert.That(blueprint.GetTransitionsFrom(null), Is.Empty);
        }

        [Test]
        public void Blueprint_NullTransitions_Throws()
        {
            var states = new Dictionary<System.Type, BaseState<NoData, NoContext, NoConfig>>
            {
                { typeof(StateA), new StateA() }
            };

            Assert.Throws<System.ArgumentNullException>(() =>
                _ = new StateMachineBlueprint(typeof(StateA), states, null));
        }
    }
}
