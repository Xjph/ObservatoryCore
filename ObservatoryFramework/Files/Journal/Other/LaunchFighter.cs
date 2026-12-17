using System.Text.Json.Serialization;

namespace Observatory.Framework.Files.Journal
{
    public class LaunchFighter : JournalBase
    {
        public string Loadout { get; init; }
        public ulong ID { get; init; }
        public bool PlayerControlled { get; init; }

        [JsonPropertyName("")]
        public string FighterType { get; init; }

        [JsonPropertyName("_Localised")]
        public string FighterType_Localised { get; init; }
    }
}
