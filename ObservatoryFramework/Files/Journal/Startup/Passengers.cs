using System.Collections.Immutable;
using System.Text.Json.Serialization;
using Observatory.Framework.Files.ParameterTypes;

namespace Observatory.Framework.Files.Journal
{
    public class Passengers : JournalBase
    {
        public ImmutableList<Passenger> Manifest { get; init; }
    }
}
