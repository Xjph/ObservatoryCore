namespace Observatory.Framework.Files.Journal
{
    public class SquadronPromotion : JournalBase
    {
        public ulong SquadronID { get; init; }
        public string SquadronName { get; init; }
        public int OldRank { get; init; }
        public int NewRank { get; init; }
        public string OldRankName { get; init; }
        public string OldRankName_Localised { get; init; }
        public string NewRankName { get; init; }
        public string NewRankName_Localised { get; init; }
    }
}
