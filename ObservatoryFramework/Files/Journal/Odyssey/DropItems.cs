namespace Observatory.Framework.Files.Journal
{
    public class DropItems : JournalBase
    {
        public string Name { get; init; }
        public string Name_Localised { get; init; }
        public string Type { get; init; }
        public ulong OwnerID { get; init; }
        public int Count { get; init; }
    }
}
