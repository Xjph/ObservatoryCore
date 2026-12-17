using System.Collections.Immutable;
using Observatory.Framework.Files.ParameterTypes;

namespace Observatory.Framework.Files.Journal
{
    public class EngineerLegacyConvert : JournalBase
    {
        public string Engineer { get; init; }
        public ulong EngineerID { get; init; }
        public string Slot { get; init; }
        public string Module { get; init; }
        public ulong BlueprintID { get; init; }
        public string BlueprintName { get; init; }
        public int Level { get; init; }
        public float Quality { get; init; }
        public ImmutableList<Modifier> Modifiers { get; init; }
        public bool IsPreview { get; init; }
    }
}
