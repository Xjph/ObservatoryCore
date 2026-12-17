using System.Text.Json.Serialization;

namespace Observatory.Framework.Files.Journal
{
    public class PowerplayVote : JournalBase
    {
        public string Power { get; init; }
        public int Votes { get; init; }

        [JsonPropertyName("")]
        public int UnnamedValue { get; init; }
        public string System { get; init; }
    }
}
