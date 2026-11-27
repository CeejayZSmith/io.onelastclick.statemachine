using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace OneLastClick.StateMachine
{
    public class StateMachine : StateMachine<NoData, NoContext, NoConfig>
    {
        public StateMachine(StateMachineBlueprint stateMachine) : base(stateMachine, default, default, default)
        {
        }
    }

    public class StateMachine<TData> : StateMachine<TData, NoContext, NoConfig> where TData : struct
    {
        public StateMachine(StateMachineBlueprint<TData> stateMachine, TData data) : base(stateMachine, data, default, default)
        {
        }
    }

    public class StateMachineWithConfig<TData, TConfig> : StateMachine<TData, NoContext, TConfig> where TData : struct
    {
        public StateMachineWithConfig(StateMachineBlueprintWithConfig<TData, TConfig> stateMachine, TData data, TConfig config) : base(stateMachine, data, default, config)
        {
        }
    }

    public class StateMachine<TData, TContext, TConfig> where TData : struct
    {
        public delegate void StateChangedEventHandler(Type fromState, Type toState);
        
        public event StateChangedEventHandler StateChanged;
        public Type CurrentStateType => _currentStateType;

        public bool ExceededMaxInstantTransitions { get; private set; }
        public int LastInstantTransitionFrame { get; private set; } = -1;
        public int LastInstantTransitionCount { get; private set; }
        public IReadOnlyList<Type> LastInstantTransitionPath => _lastInstantTransitionPath;
        
        public ref TData Data => ref _data;
        public TContext Context => _context;
        public TConfig Config => _config;
        
        private TData _data;
        private readonly TContext _context;
        private readonly TConfig _config;
        
        private readonly StateMachineBlueprint<TData, TContext, TConfig> _stateMachine;
        private Type _currentStateType;
        private bool _ranInitialEnter;
        private readonly List<Type> _lastInstantTransitionPath = new List<Type>();

        public StateMachine(StateMachineBlueprint<TData, TContext, TConfig> stateMachine, TData data, TContext context, TConfig config)
        {
            _stateMachine = stateMachine;
            _data = data;
            _context = context;
            _config = config;
            _currentStateType = _stateMachine.StartStateType;
        }

        public void OnLogic()
        {
            ref TData data = ref _data;
            TContext context = _context;
            TConfig config = _config;

            ExceededMaxInstantTransitions = false;

            BaseState<TData, TContext, TConfig> currentState = _stateMachine.GetState(_currentStateType);
            
            if (_ranInitialEnter == false)
            {
                _ranInitialEnter = true;
                currentState.OnEnter(ref data, in context, in config);
            }
            
            int maxInstantTransitions = _stateMachine.MaxInstantIterationsPerTick;
            int transitions = 0;

            _lastInstantTransitionPath.Clear();
            _lastInstantTransitionPath.Add(_currentStateType);

            do
            {
                currentState.OnLogic(ref data, in context, in config);

                if (_stateMachine.TryAnyTransitions(_currentStateType, in data, in context, in config, out var transition) == false)
                {
                    break;
                }

                MoveToNewState(transition.OutState, ref data, in context, in config);
                if (transition.IsInstantTransition == false)
                {
                    break;
                }

                transitions++;
                _lastInstantTransitionPath.Add(_currentStateType);

                if (transitions >= maxInstantTransitions)
                {
                    ExceededMaxInstantTransitions = true;
                    LastInstantTransitionFrame = Time.frameCount;
                    LogExceededInstantTransitions(maxInstantTransitions);
                    break;
                }

                currentState = _stateMachine.GetState(_currentStateType);
            } while (true);

            LastInstantTransitionCount = transitions;
        }

        private void LogExceededInstantTransitions(int maxInstantTransitions)
        {
            StringBuilder pathBuilder = new StringBuilder();
            for (int i = 0; i < _lastInstantTransitionPath.Count; i++)
            {
                if (i > 0)
                {
                    pathBuilder.Append(" -> ");
                }

                pathBuilder.Append(_lastInstantTransitionPath[i]?.Name ?? "null");
            }

            Debug.LogError(
                $"[{nameof(StateMachine<TData, TContext, TConfig>)}] Exceeded max instant transitions ({maxInstantTransitions}) on frame {LastInstantTransitionFrame}. " +
                $"This likely indicates an infinite loop of instant transitions. " +
                $"Start state: {_stateMachine.StartStateType?.Name}, " +
                $"path: {pathBuilder}.");
        }

        private void MoveToNewState(Type newStateType, ref TData data, in TContext context, in TConfig config)
        {
            Type fromStateType = _currentStateType;
            BaseState<TData, TContext, TConfig> fromState = _stateMachine.GetState(fromStateType);
            BaseState<TData, TContext, TConfig> newState = _stateMachine.GetState(newStateType);

            fromState.OnExit(ref data, in context, in config);
            _currentStateType = newStateType;
            newState.OnEnter(ref data, in context, in config);

            StateChanged?.Invoke(fromStateType, newStateType);
        }
    }
}
