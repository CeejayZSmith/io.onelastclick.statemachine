namespace OneLastClick.StateMachine.Metadata
{
    public readonly struct TransitionMetadata
    {
        public string Name { get; }
        public string Description { get; }

        internal TransitionMetadata(string name, string description)
        {
            Name = name;
            Description = description;
        }

        public override string ToString() => $"{Name} ({Description})";
    }
}
