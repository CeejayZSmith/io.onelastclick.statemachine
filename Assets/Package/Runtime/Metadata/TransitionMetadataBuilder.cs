namespace OneLastClick.StateMachine.Metadata
{
    public readonly struct TransitionMetadataBuilder
    {
        private readonly StateMachineMetadata _metadata;
        private readonly BaseStateTransition _transition;

        internal TransitionMetadataBuilder(StateMachineMetadata metadata, BaseStateTransition transition)
        {
            _metadata = metadata;
            _transition = transition;
        }

        public TransitionMetadataBuilder WithName(string name)
        {
            _metadata.SetName(_transition, null);
            return this;
        }

        public TransitionMetadataBuilder WithDescription(string description)
        {
            _metadata.SetDescription(_transition, description);
            return this;
        }
    }
}