using System;

namespace OneLastClick.StateMachine
{
    public abstract class BaseStateTransition
    {
        public abstract Type InState { get; }
        public abstract Type OutState { get; }

        public abstract bool IsInstantTransition { get; }
    }
    
    public abstract class BaseStateTransition<TData, TContext, TConfig> : BaseStateTransition
        where TData : struct
    {
        public override Type InState { get; }
        public override Type OutState { get; }

        public override bool IsInstantTransition { get; }

        public abstract bool CanTransition(in TData data, in TContext context, in TConfig config);

        protected BaseStateTransition(Type inState, Type outState, bool instantTransition)
        {
            InState = inState;
            OutState = outState;
            IsInstantTransition = instantTransition;
        }
    }
}