using Observatory.Framework.Files.ParameterTypes;

namespace Observatory.Framework.Files.Journal
{
    public class CarrierModulePack : JournalBase
    {
        public ulong CarrierID { get; init; }
        public CarrierType CarrierType { get; init; }
        public CarrierOperation Operation { get; init; }
        public string PackTheme { get; init; }
        public int PackTier { get; init; }
        public int Cost { get; init; }
        public int Refund { get; init; }
    }
}
