namespace OneLastClick.StateMachine
{
    public abstract class BaseState<TData, TContext, TConfig> where TData : struct
    {
        internal abstract void OnEnter(ref TData data, in TContext context, in TConfig config);
        internal abstract void OnLogic(ref TData data, in TContext context, in TConfig config);
        internal abstract void OnExit(ref TData data, in TContext context, in TConfig config);
    }
}