namespace OneLastClick.StateMachine
{
    public static class StateMachineFactory
    {
        public static StateMachineInstance<TData, TContext, TConfig> CreateInstance<TData, TContext, TConfig>(StateMachineBlueprint<TData, TContext, TConfig> stateMachine, TData data, TContext context, TConfig config) where TData : struct
        {
            return new StateMachineInstance<TData, TContext, TConfig>(stateMachine, data, context, config);
        }
        
        public static StateMachineInstance CreateInstance(StateMachineBlueprint stateMachine)
        {
            return new StateMachineInstance(stateMachine);
        }
    }
}