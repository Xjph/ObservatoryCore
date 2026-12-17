namespace Observatory.Framework.Files.Journal
{
    public class ShipRedeemed : JournalBase
    {
        public string ShipType { get; init; }
        public string ShipType_Localised { get; init; }
        public ulong NewShipID { get; init; }
    }
}
