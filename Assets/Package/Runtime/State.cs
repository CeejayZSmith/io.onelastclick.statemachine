namespace OneLastClick.StateMachine
{
    public struct NoConfig
    {
    }

    public struct NoContext
    {
    }

    public struct NoData
    {
    }

    public class State : BaseState<NoData, NoContext, NoConfig>
    {
        internal override void OnEnter(ref NoData data, in NoContext context, in NoConfig config)
        {
            OnEnterInternal();
        }

        internal override void OnExit(ref NoData data, in NoContext context, in NoConfig config)
        {
            OnExitInternal();
        }

        internal override void OnLogic(ref NoData data, in NoContext context, in NoConfig config)
        {
            OnLogicInternal();
        }

        protected virtual void OnEnterInternal()
        {
        }

        protected virtual void OnExitInternal()
        {
        }

        protected virtual void OnLogicInternal()
        {
        }
    }

    public class State<TData> : BaseState<TData, NoContext, NoConfig>
        where TData : struct
    {
        internal override void OnEnter(ref TData data, in NoContext context, in NoConfig config)
        {
            OnEnterInternal(ref data);
        }

        internal override void OnExit(ref TData data, in NoContext context, in NoConfig config)
        {
            OnExitInternal(ref data);
        }

        internal override void OnLogic(ref TData data, in NoContext context, in NoConfig config)
        {
            OnLogicInternal(ref data);
        }

        protected virtual void OnEnterInternal(ref TData data)
        {
        }

        protected virtual void OnExitInternal(ref TData data)
        {
        }

        protected virtual void OnLogicInternal(ref TData data)
        {
        }
    }

    public class StateWithConfig<TData, TConfig>
        : BaseState<TData, NoContext, TConfig>
        where TData : struct
    {
        internal override void OnEnter(ref TData data, in NoContext context, in TConfig config)
        {
            OnEnterInternal(ref data, in config);
        }

        internal override void OnExit(ref TData data, in NoContext context, in TConfig config)
        {
            OnExitInternal(ref data, in config);
        }

        internal override void OnLogic(ref TData data, in NoContext context, in TConfig config)
        {
            OnLogicInternal(ref data, in config);
        }

        protected virtual void OnEnterInternal(ref TData data, in TConfig config)
        {
        }

        protected virtual void OnExitInternal(ref TData data, in TConfig config)
        {
        }

        protected virtual void OnLogicInternal(ref TData data, in TConfig config)
        {
        }
    }

    public class State<TData, TContext, TConfig> : BaseState<TData, TContext, TConfig> where TData : struct
    {
        internal override void OnEnter(ref TData data, in TContext context, in TConfig config)
        {
            OnEnterInternal(ref data, in context, in config);
        }

        internal override void OnExit(ref TData data, in TContext context, in TConfig config)
        {
            OnExitInternal(ref data, in context, in config);
        }

        internal override void OnLogic(ref TData data, in TContext context, in TConfig config)
        {
            OnLogicInternal(ref data, in context, in config);
        }

        protected virtual void OnEnterInternal(ref TData data, in TContext context, in TConfig config)
        {
        }

        protected virtual void OnExitInternal(ref TData data, in TContext context, in TConfig config)
        {
        }

        protected virtual void OnLogicInternal(ref TData data, in TContext context, in TConfig config)
        {
        }
    }
}