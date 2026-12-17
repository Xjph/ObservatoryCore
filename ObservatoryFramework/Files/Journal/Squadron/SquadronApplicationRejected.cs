namespace Observatory.Framework.Files.Journal.Squadron
{
    public class SquadronApplicationRejected : JournalBase
    {
        public ulong SquadronID { get; init; }
        public string SquadronName { get; init; }
    }
}
