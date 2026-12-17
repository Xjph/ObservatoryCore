namespace Observatory.Framework.Files.Journal
{
    public class SquadronStartup : JournalBase
    {
        public ulong SquadronID { get; init; }
        public string SquadronName { get; init; }
        public int CurrentRank { get; init; }
        public string CurrentRankName { get; init; }
        public string CurrentRankName_Localised { get; init; }
    }
}
