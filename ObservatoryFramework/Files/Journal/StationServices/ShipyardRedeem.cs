namespace Observatory.Framework.Files.Journal
{
    public class ShipyardRedeem : JournalBase
    {
        public ulong MarketID { get; init; }
        public ulong BundleID { get; init; }
        public string ShipType { get; init; }
        public string ShipType_Localised { get; init; }
    }
}
