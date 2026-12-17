namespace Observatory.Framework.Files.Journal
{
    public class CrewMemberRoleChange : JournalBase
    {
        public string Crew { get; init; }
        public bool Telepresence { get; init; }
        public string Role { get; init; }
    }
}
