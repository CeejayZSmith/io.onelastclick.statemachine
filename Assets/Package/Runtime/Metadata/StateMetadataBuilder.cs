using System;

namespace OneLastClick.StateMachine.Metadata
{
    public readonly struct StateMetadataBuilder
    {
        private readonly StateMachineMetadata _metadata;
        private readonly Type _stateType;

        internal StateMetadataBuilder(StateMachineMetadata metadata, Type stateType)
        {
            _metadata = metadata;
            _stateType = stateType;
        }

        public StateMetadataBuilder WithName(string name)
        {
            _metadata.SetName(_stateType, name);
            return this;
        }

        public StateMetadataBuilder WithDescription(string description)
        {
            _metadata.SetDescription(_stateType, description);
            return this;
        }
    }
}