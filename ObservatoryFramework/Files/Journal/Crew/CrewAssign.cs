namespace Observatory.Framework.Files.Journal
{
    public class CrewAssign : JournalBase
    {
        public string Name { get; init; }
        public ulong CrewID { get; init; }
        public string Role { get; init; }
    }
}
