namespace Observatory.Framework.Files.Journal
{
    public class CrewHire : JournalBase
    {
        public string Name { get; init; }
        public ulong CrewID { get; init; }
        public string Faction { get; init; }
        public long Cost { get; init; }
        public int CombatRank { get; init; }
    }
}
