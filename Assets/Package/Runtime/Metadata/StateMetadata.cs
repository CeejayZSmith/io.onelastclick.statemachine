namespace OneLastClick.StateMachine.Metadata
{
    public readonly struct StateMetadata
    {
        public string Name { get; }
        public string Description { get; }

        internal StateMetadata(string name, string description)
        {
            Name = name;
            Description = description;
        }

        public override string ToString() => $"{Name} ({Description})";
    }
}
