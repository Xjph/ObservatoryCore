namespace Observatory.Framework.Files.Journal.Squadron
{
    public class CancelledSquadronApplication : JournalBase
    {
        public ulong SquadronID { get; init; }
        public string SquadronName { get; init; }
    }
}
