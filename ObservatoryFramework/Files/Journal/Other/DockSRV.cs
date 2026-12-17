namespace Observatory.Framework.Files.Journal
{
    public class DockSRV : JournalBase
    {
        public ulong ID { get; init; }
        public string SRVType { get; init; }
        public string SRVType_Localised { get; init; }
    }
}
