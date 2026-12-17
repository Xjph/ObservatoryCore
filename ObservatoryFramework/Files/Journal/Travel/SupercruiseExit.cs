namespace Observatory.Framework.Files.Journal
{
    public class SupercruiseExit : JournalBase
    {
        public string StarSystem { get; init; }
        public ulong SystemAddress { get; init; }
        public bool Taxi { get; init; }
        public bool Multicrew { get; init; }
        public string Body { get; init; }
        public int BodyID { get; init; }
        public string BodyType { get; init; }
    }
}
