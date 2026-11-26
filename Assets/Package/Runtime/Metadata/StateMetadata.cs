namespace OneLastClick.StateMachine.Metadata
{
    public struct StateMetadata
    {
        public string Name;
        public string Description;
        public override string ToString() => $"{Name} ({Description})";
    }
}