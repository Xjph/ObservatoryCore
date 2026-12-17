namespace Observatory.Framework.Files.Journal
{
    public class ShipyardBankDeposit : JournalBase
    {
        public ulong MarketID { get; init; }
        public string ShipType { get; init; }
        public string ShipType_Localised { get; init; }
    }
}
