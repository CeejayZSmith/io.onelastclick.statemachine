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

            if(_states.TryGetValue(stateType, out StateMetadata metadata) == false)
            {
                metadata = new StateMetadata();
            }

            metadata.Description = description;
            _states[stateType] = metadata;
        }

        public void SetName(Type stateType, string name)
        {
            if (stateType == null)
            {
                throw new ArgumentNullException(nameof(stateType));
            }

            if(_states.TryGetValue(stateType, out StateMetadata metadata) == false)
            {
                metadata = new StateMetadata();
            }

            metadata.Name = name;
            _states[stateType] = metadata;
        }
        
        public void SetDescription(BaseStateTransition transition, string description)
        {
            if (transition == null)
            {
                throw new ArgumentNullException(nameof(transition));
            }

            if(_transitions.TryGetValue(transition, out TransitionMetadata metadata) == false)
            {
                metadata = new TransitionMetadata();
            }

            metadata.Description = description;
            _transitions[transition] = metadata;
        }

        public void SetName(BaseStateTransition transition, string name)
        {
            if (transition == null)
            {
                throw new ArgumentNullException(nameof(transition));
            }

            if(_transitions.TryGetValue(transition, out TransitionMetadata metadata) == false)
            {
                metadata = new TransitionMetadata();
            }

            metadata.Name = name;
            _transitions[transition] = metadata;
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
