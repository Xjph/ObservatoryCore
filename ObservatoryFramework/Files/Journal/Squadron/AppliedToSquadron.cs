namespace Observatory.Framework.Files.Journal
{
    public class AppliedToSquadron : JournalBase
    {
        public ulong SquadronID { get; init; }
        public string SquadronName { get; init; }
    }
}
