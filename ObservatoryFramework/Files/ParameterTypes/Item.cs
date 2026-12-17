namespace Observatory.Framework.Files.ParameterTypes
{
    public class Item
    {
        public string Slot { get; init; }
        public string Name { get; init; }

        [Obsolete(JournalUtilities.LawUpdate)]
        public bool? Hot { get; init; }
        public string EngineerModifications { get; init; }
        public int Level { get; init; }
        public float Quality { get; init; }
    }
}
