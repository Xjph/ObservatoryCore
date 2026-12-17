using System.Collections.Immutable;
using Observatory.Framework.Files.ParameterTypes;

namespace Observatory.Framework.Files.Journal
{
    public class RequestPowerMicroResources : JournalBase
    {
        public int TotalCount { get; init; }
        public ImmutableList<MicroResource> MicroResources { get; init; }
        public ulong MarketID { get; init; }
    }
}
