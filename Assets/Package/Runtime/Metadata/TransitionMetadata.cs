namespace OneLastClick.StateMachine.Metadata
{
    public struct TransitionMetadata
    {
        public string Name;
        public string Description;
        public override string ToString() => $"{Name} ({Description})";
    }
}