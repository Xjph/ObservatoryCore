namespace Observatory.Framework.Files.Journal
{
    public class Interdiction : JournalBase
    {
        public bool Success { get; init; }
        public string Interdicted { get; init; }
        public string Interdicted_Localised { get; init; }
        public bool IsPlayer { get; init; }
        public int CombatRank { get; init; }
        public string Faction { get; init; }
        public string Power { get; init; }
    }
}
