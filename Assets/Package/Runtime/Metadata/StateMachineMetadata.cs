using System;
using System.Collections.Generic;

namespace OneLastClick.StateMachine.Metadata
{
    public sealed class StateMachineMetadata
    {
        private readonly Dictionary<Type, StateMetadata> _states = new();
        private readonly Dictionary<BaseStateTransition, TransitionMetadata> _transitions = new();

        public void SetDescription(Type stateType, string description)
        {
            if (stateType == null)
            {
                throw new ArgumentNullException(nameof(stateType));
            }

            _states.TryGetValue(stateType, out StateMetadata metadata);
            _states[stateType] = new StateMetadata(metadata.Name, description);
        }

        public void SetName(Type stateType, string name)
        {
            if (stateType == null)
            {
                throw new ArgumentNullException(nameof(stateType));
            }

            _states.TryGetValue(stateType, out StateMetadata metadata);
            _states[stateType] = new StateMetadata(name, metadata.Description);
        }
        
        public void SetDescription(BaseStateTransition transition, string description)
        {
            if (transition == null)
            {
                throw new ArgumentNullException(nameof(transition));
            }

            _transitions.TryGetValue(transition, out TransitionMetadata metadata);
            _transitions[transition] = new TransitionMetadata(metadata.Name, description);
        }

        public void SetName(BaseStateTransition transition, string name)
        {
            if (transition == null)
            {
                throw new ArgumentNullException(nameof(transition));
            }

            _transitions.TryGetValue(transition, out TransitionMetadata metadata);
            _transitions[transition] = new TransitionMetadata(name, metadata.Description);
        }

        public bool TryGetState(Type stateType, out StateMetadata metadata)
        {
            if (stateType != null && _states.TryGetValue(stateType, out metadata))
            {
                return true;
            }

            metadata = default;
            return false;
        }

        public bool TryGetTransition(BaseStateTransition transition, out TransitionMetadata metadata)
        {
            if (transition != null && _transitions.TryGetValue(transition, out metadata))
            {
                return true;
            }

            metadata = default;
            return false;
        }
    }
}
