using System;
using System.Collections.Generic;
using NUnit.Framework;
using OneLastClick.StateMachine;

namespace OneLastClick.StateMachine.Tests
{
    public class StateMachineArityTests
    {
        private struct Counter
        {
            public int Value;
        }

        private class RefContext
        {
            public int Seen;
        }

        private class SharedConfig
        {
            public int Increment;
        }

        private class DataStateA : State<Counter>
        {
            public int EnterCount;

            protected override void OnEnterInternal(ref Counter data)
            {
                data.Value++;
                EnterCount++;
            }

            protected override void OnLogicInternal(ref Counter data) => data.Value++;
        }

        private class DataStateB : State<Counter>
        {
        }

        private class DataConfigStateA : StateWithConfig<Counter, SharedConfig>
        {
            public int SeenConfigIncrement;

            protected override void OnEnterInternal(ref Counter data, in SharedConfig config)
            {
                SeenConfigIncrement = config.Increment;
            }

            protected override void OnLogicInternal(ref Counter data, in SharedConfig config)
            {
                data.Value += config.Increment;
            }
        }

        private class FullStateA : State<Counter, RefContext, SharedConfig>
        {
            public bool SawContext;

            protected override void OnEnterInternal(ref Counter data, in RefContext context, in SharedConfig config)
            {
                context.Seen += config.Increment;
                SawContext = true;
            }

            protected override void OnLogicInternal(ref Counter data, in RefContext context, in SharedConfig config)
            {
                data.Value += config.Increment;
            }
        }

        [Test]
        public void Data_PassesAndMutatesData_AcrossTicks()
        {
            StateMachineBuilder<Counter> builder = new StateMachineBuilder<Counter>();
            builder.AddState<DataStateA>();
            builder.SetStartState<DataStateA>();

            StateMachineBlueprint<Counter> blueprint = builder.Build();
            StateMachine<Counter> instance = StateMachineFactory.Create(blueprint, new Counter());

            instance.OnLogic();
            Assert.AreEqual(2, instance.Data.Value);
            Assert.AreEqual(typeof(DataStateA), instance.CurrentStateType);

            instance.OnLogic();
            Assert.AreEqual(3, instance.Data.Value);
        }

        [Test]
        public void Data_TransitionsBetweenDataStates()
        {
            bool shouldTransition = false;

            StateMachineBuilder<Counter> builder = new StateMachineBuilder<Counter>();
            builder.AddState<DataStateA>();
            builder.AddState<DataStateB>();
            builder.SetStartState<DataStateA>();
            builder.AddTransition<DataStateA, DataStateB>((in Counter data, in NoContext context, in NoConfig config) => shouldTransition);

            StateMachineBlueprint<Counter> blueprint = builder.Build();
            StateMachine<Counter> instance = StateMachineFactory.Create(blueprint, new Counter());

            instance.OnLogic();
            Assert.AreEqual(typeof(DataStateA), instance.CurrentStateType);

            shouldTransition = true;
            instance.OnLogic();

            Assert.AreEqual(typeof(DataStateB), instance.CurrentStateType);
        }

        [Test]
        public void Data_EventFiresWithCorrectTypes()
        {
            bool shouldTransition = false;

            StateMachineBuilder<Counter> builder = new StateMachineBuilder<Counter>();
            builder.AddState<DataStateA>();
            builder.AddState<DataStateB>();
            builder.SetStartState<DataStateA>();
            builder.AddTransition<DataStateA, DataStateB>((in Counter data, in NoContext context, in NoConfig config) => shouldTransition);

            StateMachine<Counter> instance = StateMachineFactory.Create(builder.Build(), new Counter());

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

            Assert.AreEqual(typeof(DataStateA), fromState);
            Assert.AreEqual(typeof(DataStateB), toState);
        }

        [Test]
        public void Config_ReceivesConfig_AndMutatesData()
        {
            DataConfigStateA stateA = new DataConfigStateA();
            SharedConfig config = new SharedConfig { Increment = 5 };

            StateMachineWithConfigBuilder<Counter, SharedConfig> builder = new();
            builder.AddState(stateA);
            builder.SetStartState<DataConfigStateA>();

            StateMachineBlueprintWithConfig<Counter, SharedConfig> blueprint = builder.Build();
            StateMachineWithConfig<Counter, SharedConfig> instance = StateMachineFactory.Create(blueprint, new Counter(), config);

            instance.OnLogic();

            Assert.AreEqual(5, stateA.SeenConfigIncrement);
            Assert.AreEqual(5, instance.Data.Value);
            Assert.AreSame(config, instance.Config);
        }

        [Test]
        public void Config_SharedBetweenInstances_DataIsIndependent()
        {
            SharedConfig config = new SharedConfig { Increment = 2 };

            StateMachineWithConfigBuilder<Counter, SharedConfig> configBuilder = new();
            configBuilder.AddState<DataConfigStateA>();
            configBuilder.SetStartState<DataConfigStateA>();
            StateMachineBlueprintWithConfig<Counter, SharedConfig> blueprint = configBuilder.Build();

            StateMachineWithConfig<Counter, SharedConfig> first = StateMachineFactory.Create(blueprint, new Counter(), config);
            StateMachineWithConfig<Counter, SharedConfig> second = StateMachineFactory.Create(blueprint, new Counter(), config);

            first.OnLogic();
            first.OnLogic();
            second.OnLogic();

            Assert.AreEqual(4, first.Data.Value);
            Assert.AreEqual(2, second.Data.Value);
            Assert.AreSame(first.Config, second.Config);
        }

        [Test]
        public void Full_PassesDataContextAndConfig()
        {
            RefContext context = new RefContext();
            SharedConfig config = new SharedConfig { Increment = 3 };

            StateMachineBuilder<Counter, RefContext, SharedConfig> builder = new();
            builder.AddState<FullStateA>();
            builder.SetStartState<FullStateA>();

            StateMachineBlueprint<Counter, RefContext, SharedConfig> blueprint = builder.Build();
            StateMachine<Counter, RefContext, SharedConfig> instance =
                StateMachineFactory.Create(blueprint, new Counter(), context, config);

            instance.OnLogic();

            Assert.AreEqual(3, instance.Data.Value);
            Assert.AreEqual(3, instance.Context.Seen);
            Assert.AreSame(context, instance.Context);
            Assert.AreSame(config, instance.Config);
            Assert.AreEqual(typeof(FullStateA), instance.CurrentStateType);
        }

        [Test]
        public void Blueprint_RespectsCustomMaxInstantIterationsPerTick()
        {
            var states = new Dictionary<Type, BaseState<Counter, RefContext, SharedConfig>>
            {
                { typeof(FullStateA), new FullStateA() }
            };
            var transitions = new Dictionary<Type, List<BaseStateTransition<Counter, RefContext, SharedConfig>>>();

            var blueprint = new StateMachineBlueprint<Counter, RefContext, SharedConfig>(
                typeof(FullStateA), states, transitions, maxInstantIterationsPerTick: 4);

            Assert.AreEqual(4, blueprint.MaxInstantIterationsPerTick);
        }

        [Test]
        public void Blueprint_RejectsNonPositiveMaxInstantIterationsPerTick()
        {
            var states = new Dictionary<Type, BaseState<Counter, RefContext, SharedConfig>>
            {
                { typeof(FullStateA), new FullStateA() }
            };
            var transitions = new Dictionary<Type, List<BaseStateTransition<Counter, RefContext, SharedConfig>>>();

            Assert.Throws<ArgumentException>(() =>
                _ = new StateMachineBlueprint<Counter, RefContext, SharedConfig>(
                    typeof(FullStateA), states, transitions, maxInstantIterationsPerTick: 0));
        }
    }
}
