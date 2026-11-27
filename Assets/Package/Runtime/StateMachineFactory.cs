namespace OneLastClick.StateMachine
{
    public static class StateMachineFactory
    {
        public static StateMachine Create(StateMachineBlueprint stateMachine)
        {
            return new StateMachine(stateMachine);
        }

        public static StateMachine<TData> Create<TData>(StateMachineBlueprint<TData> stateMachine, TData data) where TData : struct
        {
            return new StateMachine<TData>(stateMachine, data);
        }

        public static StateMachineWithConfig<TData, TConfig> Create<TData, TConfig>(StateMachineBlueprintWithConfig<TData, TConfig> stateMachine, TData data, TConfig config) where TData : struct
        {
            return new StateMachineWithConfig<TData, TConfig>(stateMachine, data, config);
        }

        public static StateMachine<TData, TContext, TConfig> Create<TData, TContext, TConfig>(StateMachineBlueprint<TData, TContext, TConfig> stateMachine, TData data, TContext context, TConfig config) where TData : struct
        {
            return new StateMachine<TData, TContext, TConfig>(stateMachine, data, context, config);
        }
    }
}
