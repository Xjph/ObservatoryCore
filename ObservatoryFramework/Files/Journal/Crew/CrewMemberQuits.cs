namespace Observatory.Framework.Files.Journal
{
    public class CrewMemberQuits : JournalBase
    {
        public string Crew { get; init; }
        public bool Telepresence { get; init; }
    }
}
