namespace Observatory.Framework.Files.Journal
{
    public class CrewLaunchFighter : JournalBase
    {
        public string Crew { get; init; }
        public bool Telepresence { get; init; }
        public ulong ID { get; init; }
    }
}
