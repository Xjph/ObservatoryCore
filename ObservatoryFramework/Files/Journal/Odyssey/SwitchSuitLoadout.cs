using System.Collections.Immutable;
using Observatory.Framework.Files.ParameterTypes;

namespace Observatory.Framework.Files.Journal
{
    public class SwitchSuitLoadout : JournalBase
    {
        public ulong SuitID { get; init; }
        public string SuitName { get; init; }
        public string SuitName_Localised { get; init; }
        public ulong LoadoutID { get; init; }
        public string LoadoutName { get; init; }
        public ImmutableList<SuitModule> Modules { get; init; }
        public ImmutableList<string> SuitMods { get; init; }
    }
}
