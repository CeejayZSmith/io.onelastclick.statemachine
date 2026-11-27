using System;
using System.Collections.Generic;
using OneLastClick.StateMachine.Metadata;

namespace OneLastClick.StateMachine
{
    public class StateMachineBlueprint : StateMachineBlueprint<NoData, NoContext, NoConfig>
    {
        public StateMachineBlueprint(Type startStateType, Dictionary<Type, BaseState<NoData, NoContext, NoConfig>> states, Dictionary<Type, List<BaseStateTransition<NoData, NoContext, NoConfig>>> transitions) : base(startStateType, states, transitions)
        {
        }
        
        public StateMachineBlueprint(Type startStateType, Dictionary<Type, BaseState<NoData, NoContext, NoConfig>> states, Dictionary<Type, List<BaseStateTransition<NoData, NoContext, NoConfig>>> transitions, StateMachineMetadata metadata) : base(startStateType, states, transitions, metadata)
        {
        }
    }

    public class StateMachineBlueprint<TData> : StateMachineBlueprint<TData, NoContext, NoConfig> where TData : struct
    {
        public StateMachineBlueprint(Type startStateType, Dictionary<Type, BaseState<TData, NoContext, NoConfig>> states, Dictionary<Type, List<BaseStateTransition<TData, NoContext, NoConfig>>> transitions) : base(startStateType, states, transitions)
        {
        }

        public StateMachineBlueprint(Type startStateType, Dictionary<Type, BaseState<TData, NoContext, NoConfig>> states, Dictionary<Type, List<BaseStateTransition<TData, NoContext, NoConfig>>> transitions, StateMachineMetadata metadata) : base(startStateType, states, transitions, metadata)
        {
        }
    }

    public class StateMachineBlueprintWithConfig<TData, TConfig> : StateMachineBlueprint<TData, NoContext, TConfig> where TData : struct
    {
        public StateMachineBlueprintWithConfig(Type startStateType, Dictionary<Type, BaseState<TData, NoContext, TConfig>> states, Dictionary<Type, List<BaseStateTransition<TData, NoContext, TConfig>>> transitions) : base(startStateType, states, transitions)
        {
        }

        public StateMachineBlueprintWithConfig(Type startStateType, Dictionary<Type, BaseState<TData, NoContext, TConfig>> states, Dictionary<Type, List<BaseStateTransition<TData, NoContext, TConfig>>> transitions, StateMachineMetadata metadata) : base(startStateType, states, transitions, metadata)
        {
        }
    }
    
    public class StateMachineBlueprint<TData, TContext, TConfig> where TData : struct
    {
        public const int DefaultMaxInstantIterationsPerTick = 10;
        
        private readonly Dictionary<Type, BaseState<TData, TContext, TConfig>> _states;
        private readonly Dictionary<Type, List<BaseStateTransition<TData, TContext, TConfig>>> _transitions;
        private readonly List<BaseStateTransition<TData, TContext, TConfig>> _allTransitions;
        private readonly Type _startStateType = null;

        public StateMachineMetadata Metadata { get; }
        public int MaxInstantIterationsPerTick { get; }
        public Type StartStateType => _startStateType;
        public IReadOnlyDictionary<Type, BaseState<TData, TContext, TConfig>> States => _states;
        public IReadOnlyList<BaseStateTransition<TData, TContext, TConfig>> Transitions => _allTransitions;

        public StateMachineBlueprint(Type startStateType, Dictionary<Type, BaseState<TData, TContext, TConfig>> states, Dictionary<Type, List<BaseStateTransition<TData, TContext, TConfig>>> transitions, int maxInstantIterationsPerTick = DefaultMaxInstantIterationsPerTick)
            : this(startStateType, states, transitions, null, maxInstantIterationsPerTick)
        {
        }

        public StateMachineBlueprint(Type startStateType, Dictionary<Type, BaseState<TData, TContext, TConfig>> states, Dictionary<Type, List<BaseStateTransition<TData, TContext, TConfig>>> transitions, StateMachineMetadata metadata, int maxInstantIterationsPerTick = DefaultMaxInstantIterationsPerTick)
        {
            if (startStateType == null)
            {
                throw new ArgumentNullException(nameof(startStateType));
            }

            if (states == null)
            {
                throw new ArgumentNullException(nameof(states));
            }

            if (transitions == null)
            {
                throw new ArgumentNullException(nameof(transitions));
            }

            if (states.ContainsKey(startStateType) == false)
            {
                throw new InvalidOperationException($"Start state {startStateType} does not exist in the provided states.");
            }

            if (maxInstantIterationsPerTick <= 0)
            {
                throw new ArgumentException($"Max Instant Iterations Per Tick should not be lower than 1");
            }

            _startStateType = startStateType;
            _states = new Dictionary<Type, BaseState<TData, TContext, TConfig>>(states);
            _transitions = new Dictionary<Type, List<BaseStateTransition<TData, TContext, TConfig>>>(transitions.Count);
            _allTransitions = new List<BaseStateTransition<TData, TContext, TConfig>>();
            foreach (KeyValuePair<Type, List<BaseStateTransition<TData, TContext, TConfig>>> pair in transitions)
            {
                _transitions.Add(pair.Key, new List<BaseStateTransition<TData, TContext, TConfig>>(pair.Value));
                _allTransitions.AddRange(pair.Value);
            }

            Metadata = metadata ?? new StateMachineMetadata();
            MaxInstantIterationsPerTick = maxInstantIterationsPerTick;
        }

        public IReadOnlyList<BaseStateTransition<TData, TContext, TConfig>> GetTransitionsFrom(Type stateType)
        {
            if (stateType != null && _transitions.TryGetValue(stateType, out List<BaseStateTransition<TData, TContext, TConfig>> transitions))
            {
                return transitions;
            }

            return Array.Empty<BaseStateTransition<TData, TContext, TConfig>>();
        }

        public BaseState<TData, TContext, TConfig> GetState(Type type)
        {
            return _states[type];
        }

        public bool TryAnyTransitions(Type currentState, in TData data, in TContext context, in TConfig config, out BaseStateTransition<TData, TContext, TConfig> outTransition)
        {
            if (_transitions.TryGetValue(currentState, out List<BaseStateTransition<TData, TContext, TConfig>> transitions) == false)
            {
                outTransition = default;
                return false;
            }
            
            foreach (var transition in transitions)
            {
                if (transition.CanTransition(in data, in context, in config) == true)
                {
                    outTransition = transition;
                    return true;
                }
            }

            outTransition = default;
            return false;
        }
    }
}
