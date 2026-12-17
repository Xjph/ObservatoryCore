using System.Collections.Immutable;

namespace Observatory.Framework.Files.Journal
{
    public class PowerplayVoucher : JournalBase
    {
        public string Power { get; init; }
        public ImmutableList<string> Systems { get; init; }
    }
}
