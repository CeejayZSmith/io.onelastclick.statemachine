using System;
using UnityEngine;

namespace OneLastClick.StateMachine
{
    public abstract class StateMachineInstanceMonoBehaviour : BaseStateMachineInstanceMonoBehaviour<NoData, NoContext, NoConfig>
    {
        protected override NoContext CreateInitialContext() => default;
        protected override NoData CreateInitialData() => default;
        protected override NoConfig CreateInitialConfig() => default;
    }

    public abstract class BaseStateMachineInstanceMonoBehaviour : MonoBehaviour
    {
        public abstract Type CurrentStateType { get; }
    }

    public abstract class BaseStateMachineInstanceMonoBehaviour<TData, TContext, TConfig> : BaseStateMachineInstanceMonoBehaviour where TData : struct
    {
        public event StateMachine<TData, TContext, TConfig>.StateChangedEventHandler StateChanged;
        
        private StateMachine<TData, TContext, TConfig> _stateMachineInstance;
        protected abstract TContext CreateInitialContext();
        protected abstract TData CreateInitialData();
        protected abstract TConfig CreateInitialConfig();
        protected abstract StateMachineBlueprint<TData, TContext, TConfig> StateMachineBlueprint { get; }

        public TData DataReadOnly => Data;
        protected ref TData Data => ref _stateMachineInstance.Data;
        protected TContext Context => _stateMachineInstance.Context;
        protected TConfig Config => _stateMachineInstance.Config;
        
        public override Type CurrentStateType => _stateMachineInstance?.CurrentStateType;
        
        protected virtual void Awake()
        {
            _stateMachineInstance = CreateInternalStateMachineInstance();
            _stateMachineInstance.StateChanged += HandleStateChanged;
        }

        private void HandleStateChanged(Type fromState, Type toState)
        {
            StateChanged?.Invoke(fromState, toState);
        }

        private StateMachine<TData, TContext, TConfig> CreateInternalStateMachineInstance()
        {
            TContext initialContext = CreateInitialContext();
            TConfig initialConfig = CreateInitialConfig();
            TData initialData = CreateInitialData();

            return StateMachineFactory.Create(StateMachineBlueprint, initialData, initialContext, initialConfig);
        }

        protected virtual void FixedUpdate()
        {
            OnLogic();
        }

        protected virtual void OnLogic()
        {
            if (_stateMachineInstance == null)
            {
                return;
            }

            ref TData data = ref _stateMachineInstance.Data;
            TContext context = _stateMachineInstance.Context;
            TConfig config = _stateMachineInstance.Config;
            
            OnPreLogicInternal(ref data, in context, in config);
            _stateMachineInstance.OnLogic();
            OnPostLogicInternal(ref data, in context, in config);
        }

        protected virtual void OnPreLogicInternal(ref TData data, in TContext context, in TConfig config)
        {
        }

        protected virtual void OnPostLogicInternal(ref TData data, in TContext context, in TConfig config)
        {
        }

        protected virtual void OnDestroy()
        {
            if (_stateMachineInstance != null)
            {
                _stateMachineInstance.StateChanged -= HandleStateChanged;
                _stateMachineInstance = null;
            }
        }
    }
}