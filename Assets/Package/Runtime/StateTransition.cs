using System;

namespace OneLastClick.StateMachine
{
    public class StateTransitionNoParameters<TData, TContext, TConfig> : BaseStateTransition<TData, TContext, TConfig> where TData : struct
    {
        public delegate bool TransitionDelegate();
        private readonly TransitionDelegate _condition;

        public StateTransitionNoParameters(Type inState, Type outState, TransitionDelegate condition, bool instantTransition) : base(inState, outState, instantTransition)
        {
            if (condition == null)
            {
                throw new ArgumentNullException(nameof(condition));
            }

            _condition = condition;
        }

        public override bool CanTransition(in TData data, in TContext context, in TConfig config)
        {
            return _condition.Invoke();
        }

        public static BaseStateTransition<TData, TContext, TConfig> Create<TIn, TOut>(TransitionDelegate condition)
        {
            return new StateTransitionNoParameters<TData, TContext, TConfig>(typeof(TIn), typeof(TOut), condition, instantTransition: false);
        }

        public static BaseStateTransition<TData, TContext, TConfig> CreateInstantTransition<TIn, TOut>(TransitionDelegate condition)
        {
            return new StateTransitionNoParameters<TData, TContext, TConfig>(typeof(TIn), typeof(TOut), condition, instantTransition: true);
        }
    }

    public class StateTransition<TData, TContext, TConfig> : BaseStateTransition<TData, TContext, TConfig> where TData : struct
    {
        public delegate bool TransitionDelegate(in TData data, in TContext context, in TConfig config);
        private readonly TransitionDelegate _condition;

        public StateTransition(Type inState, Type outState, TransitionDelegate condition, bool instantTransition) : base(inState, outState, instantTransition)
        {
            if (condition == null)
            {
                throw new ArgumentNullException(nameof(condition));
            }

            _condition = condition;
        }

        public override bool CanTransition(in TData data, in TContext context, in TConfig config)
        {
            return _condition.Invoke(data, context, config);
        }

        public static BaseStateTransition<TData, TContext, TConfig> Create<TIn, TOut>(TransitionDelegate condition)
        {
            return new StateTransition<TData, TContext, TConfig>(typeof(TIn), typeof(TOut), condition, instantTransition: false);
        }

        public static BaseStateTransition<TData, TContext, TConfig> CreateInstantTransition<TIn, TOut>(TransitionDelegate condition)
        {
            return new StateTransition<TData, TContext, TConfig>(typeof(TIn), typeof(TOut), condition, instantTransition: true);
        }
    }
}
