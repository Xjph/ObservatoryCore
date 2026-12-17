using System.Collections.Immutable;
using Observatory.Framework.Files.ParameterTypes;

namespace Observatory.Framework.Files
{
    public class ShipLockerFile : Journal.JournalBase
    {
        public ImmutableList<BackpackItem> Items { get; init; }
        public ImmutableList<BackpackItem> Components { get; init; }
        public ImmutableList<BackpackItem> Consumables { get; init; }
        public ImmutableList<BackpackItem> Data { get; init; }
    }
}
