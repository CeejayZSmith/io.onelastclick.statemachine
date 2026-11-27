using System;
using System.Collections.Generic;
using OneLastClick.StateMachine.Metadata;

namespace OneLastClick.StateMachine
{
    public class StateMachineBuilder : StateMachineBuilder<NoData, NoContext, NoConfig>
    {
        public new StateMachineBlueprint Build()
        {
            EnsureStartStateSet();
            return new StateMachineBlueprint(_startStateType, _states, _transitions, _metadata);
        }
    }

    public class StateMachineBuilder<TData> : StateMachineBuilder<TData, NoContext, NoConfig> where TData : struct
    {
        public new StateMachineBlueprint<TData> Build()
        {
            EnsureStartStateSet();
            return new StateMachineBlueprint<TData>(_startStateType, _states, _transitions, _metadata);
        }
    }

    public class StateMachineWithConfigBuilder<TData, TConfig> : StateMachineBuilder<TData, NoContext, TConfig> where TData : struct
    {
        public new StateMachineBlueprintWithConfig<TData, TConfig> Build()
        {
            EnsureStartStateSet();
            return new StateMachineBlueprintWithConfig<TData, TConfig>(_startStateType, _states, _transitions, _metadata);
        }
    }

    public class StateMachineBuilder<TData, TContext, TConfig> where TData : struct
    {
        protected readonly Dictionary<Type, BaseState<TData, TContext, TConfig>> _states = new();
        protected readonly Dictionary<Type, List<BaseStateTransition<TData, TContext, TConfig>>> _transitions = new();
        protected readonly StateMachineMetadata _metadata = new();

        protected Type _startStateType = null;

        public StateMachineBlueprint<TData, TContext, TConfig> Build()
        {
            EnsureStartStateSet();
            return new StateMachineBlueprint<TData, TContext, TConfig>(_startStateType, _states, _transitions, _metadata);
        }

        protected void EnsureStartStateSet()
        {
            if (_startStateType == null)
            {
                throw new InvalidOperationException("No start state has been set. Call SetStartState before Build.");
            }
        }

        public StateMetadataBuilder AddState<T>() where T : BaseState<TData, TContext, TConfig>, new()
        {
            return AddState(new T());
        }
        
        public StateMetadataBuilder AddState(BaseState<TData, TContext, TConfig> state)
        {
            if (state == null)
            {
                throw new ArgumentNullException(nameof(state));
            }
            
            var type = state.GetType();

            if (_states.ContainsKey(type))
            {
                throw new InvalidOperationException(
                    $"State {type} has already been added to this state machine");
            }

            _states.Add(type, state);

            return new StateMetadataBuilder(_metadata, type);
        }

        public void SetStartState<T>() where T : BaseState<TData, TContext, TConfig>
        {
            SetStartState(typeof(T));
        }

        private void SetStartState(Type type)
        {
            if (_states.ContainsKey(type) == false)
            {
                throw new InvalidOperationException(
                    $"Start state {type} has not been added to this state machine. Add it with AddState before calling SetStartState.");
            }

            _startStateType = type;
        }
        
        public TransitionMetadataBuilder AddTransition<TIn, TOut>(StateTransitionNoParameters<TData, TContext, TConfig>.TransitionDelegate condition) 
        {
            return AddTransition(StateTransitionNoParameters<TData, TContext, TConfig>.Create<TIn, TOut>(condition));
        }
        
        public TransitionMetadataBuilder AddInstantTransition<TIn, TOut>(StateTransitionNoParameters<TData, TContext, TConfig>.TransitionDelegate condition)
        {
            return AddTransition(StateTransitionNoParameters<TData, TContext, TConfig>.CreateInstantTransition<TIn, TOut>(condition));
        }
        
        public TransitionMetadataBuilder AddTransition<TIn, TOut>(StateTransition<TData, TContext, TConfig>.TransitionDelegate condition)
        {
            return AddTransition(StateTransition<TData, TContext, TConfig>.Create<TIn, TOut>(condition));
        }
        
        public TransitionMetadataBuilder AddInstantTransition<TIn, TOut>(StateTransition<TData, TContext, TConfig>.TransitionDelegate condition)
        {
            return AddTransition(StateTransition<TData, TContext, TConfig>.CreateInstantTransition<TIn, TOut>(condition));
        }
        
        public TransitionMetadataBuilder AddTransition(BaseStateTransition<TData, TContext, TConfig> transition)
        {
            if (_states.ContainsKey(transition.InState) == false)
            {
                throw new InvalidOperationException(
                    $"In State {transition.InState} does not exist in this state machine");
            }
            
            if (_states.ContainsKey(transition.OutState) == false)
            {
                throw new InvalidOperationException(
                    $"In State {transition.OutState} does not exist in this state machine");
            }
            
            if (_transitions.TryGetValue(transition.InState, out List<BaseStateTransition<TData, TContext, TConfig>> transitions) == false)
            {
                transitions = new List<BaseStateTransition<TData, TContext, TConfig>>();
                _transitions.Add(transition.InState, transitions);
            }
            
            transitions.Add(transition);

            return new TransitionMetadataBuilder(_metadata, transition);
        }
    }
}
